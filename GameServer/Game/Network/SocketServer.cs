#region

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Common.Resources.Config;
using Common.Utilities;

#endregion

namespace GameServer.Game.Network;

// TCP socket server
public static class SocketServer {
    
    private static readonly Logger _log = new(typeof(SocketServer));
    private static ConcurrentFactory<User> _userFactory;
    private static Dictionary<string, int> _ips;
    private static Socket _socket;

    // Start accepting connections
    public static void Start(int port, int maxConnections) {
        _ips = new Dictionary<string, int>(); // Used to keep track of how many clients per IP address
        _userFactory = new ConcurrentFactory<User>(maxConnections); // Used to prevent memory leaks

        _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        _socket.Bind(new IPEndPoint(IPAddress.Any, port));
        _socket.Listen(3000); // Backlog is the max number of pending connections

        StartAccept();
    }

    private static void StartAccept() {
        var args = new SocketAsyncEventArgs(); // Reused for every connection
        args.Completed += ProcessAccept;
        AcceptLoop(args);
    }

    private static void ProcessAccept(object sender, SocketAsyncEventArgs args) {
        HandleAccept(args);
        AcceptLoop(args);
    }

    private static void AcceptLoop(SocketAsyncEventArgs args) {
        try {
            while (true) {
                args.AcceptSocket = null;

                // Socket async methods return false when they complete synchronously, meaning that the Completed
                // event won't be invoked, so we have to handle the result ourselves
                if (_socket.AcceptAsync(args))
                    return;

                HandleAccept(args);
            }
        }
        catch (Exception ex) {
            _log.Error($"Stopped accepting connections: {ex}");
            args.Dispose();
        }
    }

    // Runs on a network thread, so it must not touch any server state
    private static void HandleAccept(SocketAsyncEventArgs args) {
        var skt = args.AcceptSocket;
        if (args.SocketError != SocketError.Success) {
            _log.Warn($"Failed to accept connection: {args.SocketError}");
            skt?.Dispose();
            return;
        }

        string ip = null;
        try {
            ip = (skt.RemoteEndPoint as IPEndPoint)?.Address.ToString();
            skt.NoDelay = true;
        }
        catch (SocketException ex) { // The client is already gone
            _log.Debug($"Dropped connection while accepting: {ex.SocketErrorCode}");
            ip = null;
        }

        if (ip == null) {
            skt.Dispose();
            return;
        }

        GameLogic.Enqueue(() => Register(skt, ip));
    }

    // Game thread only, as are _ips, _userFactory and RealmManager.Users
    private static void Register(Socket skt, string ip) {
        _ips.TryGetValue(ip, out var clientCount);
        if (clientCount >= GameServerConfig.Config.MaxClientsPerIP) {
            skt.Dispose();
            return;
        }

        var user = _userFactory.Pop(); // Give the connection a NetClient instance to communicate with
        if (user == null) { // Server is full
            skt.Dispose();
            return;
        }

        _ips[ip] = clientCount + 1;
        user.Setup(ip, skt);
        RealmManager.UserConnected(user);
    }

    public static void DisconnectUser(User user) {
        // RecycleUser is called once no I/O callback can touch this instance
        if (user.Network.Close() && --_ips[user.Network.IP] == 0)
            _ips.Remove(user.Network.IP);
    }

    public static void RecycleUser(User user) {
        user.Reset();

        _userFactory.Push(user);
    }
}