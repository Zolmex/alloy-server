using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Net.Sockets;
using System.Threading;
using Common.Network;
using Common.Utilities;
using GameServer.Game.Network.Messaging;
using GameServer.Utilities;


namespace GameServer.Game.Network;

// Handles all of the network socket communication
public class NetworkHandler {
    private static readonly Logger _log = new(typeof(NetworkHandler));

    public string IP { get; private set; }
    public User User { get; }
    public Socket Socket { get; private set; }

    // Shared by all connections: reflection scan and expression compilation only happen once
    private static readonly Dictionary<PacketId, Func<IIncomingPacket>> _packetFactory = CreatePacketFactory();

    private readonly ConcurrentQueue<IIncomingPacket> _pendingReceive = [];

    private readonly SocketAsyncEventArgs _receiveSAEA;
    private readonly SocketReceiveState _receiveState;
    private readonly SocketAsyncEventArgs _sendSAEA;
    private readonly SocketSendState _sendState;

    // One reference for the open socket, plus one per receive/send operation chain still running.
    // The User can only be reused once this reaches zero
    private int _ioRefs;
    private bool _closed; // Only touched by the game thread

    public NetworkHandler(User user) {
        User = user;

        _sendState = new SocketSendState();
        _receiveState = new SocketReceiveState(0x20000);

        _sendSAEA = new SocketAsyncEventArgs();
        _sendSAEA.Completed += ProcessSend;

        _receiveSAEA = new SocketAsyncEventArgs();
        _receiveSAEA.Completed += ProcessReceive;
    }

    private static Dictionary<PacketId, Func<IIncomingPacket>> CreatePacketFactory() {
        var ret = new Dictionary<PacketId, Func<IIncomingPacket>>();
        foreach (var (pktId, type) in PacketLib.LoadIncoming()) {
            if (type.GetConstructor(Type.EmptyTypes) == null) {
                _log.Error($"Packet {pktId} ({type.Name}) has no parameterless constructor, it will be ignored");
                continue;
            }

            ret[pktId] = Expression.Lambda<Func<IIncomingPacket>>(Expression.New(type)).Compile();
        }

        return ret;
    }

    // Reset this instance's values for a possible future connection
    public void Reset() {
        IP = null;

        _pendingReceive.Clear(); // Don't let a reused User handle the previous connection's packets
        _sendState.Reset();
        _receiveState.Reset();
    }

    public void Setup(string ip, Socket socket) {
        IP = ip;
        Socket = socket;

        _closed = false;
        _ioRefs = 1;
    }

    // Must be called from the game thread. Returns false if this connection was already closed
    public bool Close() {
        if (_closed)
            return false;

        _closed = true;

        try {
            Socket.Shutdown(SocketShutdown.Both);
        }
        catch (SocketException) { } // The other end may be gone already

        Socket.Close(); // Aborts pending operations, their callbacks release their references
        Release();
        return true;
    }

    private void Release() {
        if (Interlocked.Decrement(ref _ioRefs) == 0)
            GameLogic.Enqueue(() => SocketServer.RecycleUser(User));
    }

    public void WritePacket<T>(in T packet) where T : IOutgoingPacket, allows ref struct {
        // Console.WriteLine($"SENDING {packet.ID}");
        _sendState.WritePacket(packet, (byte)packet.ID);
    }

    public void SendSocketData() {
        if (User.State == ConnectionState.Disconnected || !Socket.Connected)
            return;

        if (!_sendState.TryBeginSend(_sendSAEA))
            return;

        Interlocked.Increment(ref _ioRefs); // Released by ProcessSend once everything is sent

        if (!Socket.SendAsync(_sendSAEA))
            ProcessSend(null, _sendSAEA);
    }

    private void ProcessSend(object sender, SocketAsyncEventArgs args) {
        while (true) {
            if (User.State == ConnectionState.Disconnected) {
                User.Disconnect(reason: DisconnectReason.Unknown);
                break;
            }

            if (args.SocketError != SocketError.Success) {
                User.Disconnect($"Send Error: {args.SocketError}", DisconnectReason.NetworkError);
                break;
            }

            if (!_sendState.OnDataSent(args))
                break;

            try {
                if (Socket.SendAsync(_sendSAEA))
                    return; // Still in flight
            }
            catch (ObjectDisposedException) { // Closed by the game thread
                break;
            }
        }

        Release();
    }

    public void StartReceive() {
        Interlocked.Increment(ref _ioRefs); // Released when the receive loop ends

        // Called from the game thread. Receives can complete synchronously for as long as the client keeps
        // sending, so the loop must run elsewhere
        ThreadPool.UnsafeQueueUserWorkItem(static handler => handler.ReceiveLoop(), this, false);
    }

    private void ReceiveLoop() {
        try {
            while (true) {
                _receiveState.PrepareSAEA(_receiveSAEA);

                if (Socket.ReceiveAsync(_receiveSAEA))
                    return; // Continues in ProcessReceive

                if (!HandleReceive(_receiveSAEA)) // Completed synchronously
                    break;
            }
        }
        catch (ObjectDisposedException) { } // Closed by the game thread

        Release();
    }

    private void ProcessReceive(object sender, SocketAsyncEventArgs args) {
        if (HandleReceive(args))
            ReceiveLoop();
        else
            Release();
    }

    private bool HandleReceive(SocketAsyncEventArgs args) {
        if (User.State == ConnectionState.Disconnected || args.BytesTransferred == 0) {
            User.Disconnect(reason: DisconnectReason.Unknown);
            return false;
        }

        var error = args.SocketError;

        // Check for any errors during the operation
        if (error != SocketError.Success && error != SocketError.IOPending) {
            string msg = null;
            if (error != SocketError.ConnectionReset)
                msg = $"Receive SocketError.{error}";
            User.Disconnect(msg, DisconnectReason.NetworkError);
            return false;
        }

        _receiveState.OnDataReceived(args.BytesTransferred);

        bool malformed;
        while (_receiveState.PacketReady(out malformed)) {
            var pktId = (PacketId)_receiveState.ReadPacket(out var rdr);
            try {
                // Console.WriteLine($"RECEIVING {pktId}");
                if (_packetFactory.TryGetValue(pktId, out var pktGen)) {
                    var pkt = pktGen();
                    pkt.Read(ref rdr);
                    _pendingReceive.Enqueue(pkt);
                }
            }
            catch (Exception ex) {
                _log.Error($"Error handling message {pktId}: {ex}");
            }
        }

        if (malformed) { // The stream can't be resynchronized after a bad length
            User.Disconnect("Invalid packet length", DisconnectReason.NetworkError);
            return false;
        }

        return true;
    }

    public void HandleIncomingPackets() {
        while (_pendingReceive.TryDequeue(out var pkt)) {
            if (!User.IsActive || !Socket.Connected)
                break;

            var start = TickProfiler.Begin();
            try {
                var task = pkt.Handle(User);
                if (!task.IsCompletedSuccessfully)
                    _ = ObserveAsync(pkt, task);
            }
            catch (Exception ex) {
                LogHandleError(pkt, ex);
            }
            TickProfiler.EndPacket(pkt, start);
        }
    }

    // Packets are handled without waiting for them, so this is the only place where their exceptions show up
    private static async Task ObserveAsync(IIncomingPacket pkt, Task task) {
        try {
            await task;
        }
        catch (Exception ex) {
            LogHandleError(pkt, ex);
        }
    }

    private static void LogHandleError(IIncomingPacket pkt, Exception ex) {
        _log.Error($"Error handling packet {pkt.GetType().Name}: {ex}");
    }
}