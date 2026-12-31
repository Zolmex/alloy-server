#region

using Common.Database.Models;
using Common.Utilities;
using GameServer.Game.Network.Messaging;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using System;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Threading;

#endregion

namespace GameServer.Game.Network;

public enum ConnectionState {
    Disconnected, // Client is waiting to be used
    Connected, // A connection received is using this instance of NetClient
    Reconnecting, // Client is moving from a world instance to another
    Ready, // Client is ready to handle in-game packets
    Failed // Client was sent a failure, it's only connected until it receives it
}

public enum DisconnectReason {
    Unknown,
    UserDisconnect,
    NetworkError,
    Failure,
    Death,
    IllegalAction
}

public class User : IIdentifiable {
    private static readonly Logger _log = new(typeof(User));
    private const int FAILURE_DISCONNECT_DELAY_MS = 1000;
    private static int _nextClientId;
    
    public int Id { get; set; }

    public readonly NetworkHandler Network;
    public readonly GameInfo GameInfo;

    public volatile ConnectionState State;
    public bool IsActive => State is not (ConnectionState.Disconnected or ConnectionState.Failed);
    public ClientRandom Random;
    public ClientRandom ServerRandom;

    public bool LoggingIn; // Waiting for the database. Only touched by the game thread
    public int ConnectionId => _connectionId;

    private volatile int _connectionId; // Users are recycled, this tells connections apart
    
    public User() {
        Id = Interlocked.Increment(ref _nextClientId);
        Network = new NetworkHandler(this);
        GameInfo = new GameInfo(this);
    }

    public void Reset() {
        Network.Reset();
        GameInfo.Reset();
        LoggingIn = false;
    }

    public void Setup(string ip, Socket socket) {
        _connectionId++;
        Network.Setup(ip, socket);
    }

    public void StartNetwork() {
        State = ConnectionState.Connected;
        Network.StartReceive();
    }
    
    public void SetGameInfo(Account acc, uint randomSeed, World world) {
        Random = new ClientRandom(randomSeed);
        ServerRandom = new ClientRandom((uint)System.Random.Shared.Next(1, int.MaxValue));

        GameInfo.SetWorld(acc, world);
    }
    
    public void Load(Character chr, World world) {
        GameLogic.Enqueue(() => {
            if (!IsActive) // Don't revive a dropped connection
                return;

            if (GameInfo.State != GameState.Loading) // Loaded already
                return;

            State = ConnectionState.Ready;
            
            GameInfo.Load(chr, world);

            SendPacket(new CreateSuccess(
                GameInfo.PlayerId,
                chr.CharId));
            SendPacket(new AccountList(
                AccountList.Locked,
                GameInfo.Account.LockedAccounts.ToArray()));
            SendPacket(new AccountList(
                AccountList.Ignored,
                GameInfo.Account.IgnoredAccounts.ToArray()));

            world.OnPlayerEntered(this);
        });
    }
    
    public void Unload(bool reconnect) {
        if (reconnect && GameInfo.State != GameState.Playing) // We can only unload when we've loaded in the first place
            return;

        GameInfo.Unload();
    }
    
    public void SendPacket<T>(in T packet) where T : IOutgoingPacket, allows ref struct {
        Network.WritePacket(in packet);
    }
    
    // The client disconnects by itself after handling the failure. It drops packets it hasn't handled yet when the
    // connection gets closed, so it has to be given some time to do that
    public void SendFailure(int errorId = Failure.DEFAULT, string message = Failure.DEFAULT_MESSAGE) {
        var state = State;
        if (!IsActive || Interlocked.CompareExchange(ref State, ConnectionState.Failed, state) != state)
            return;

        SendPacket(new Failure(errorId, message));
        _ = DisconnectAfterFailure(message, _connectionId);
    }

    // Disconnects the player and tells them why
    public void Kick(string message) {
        _log.Debug($"Kicking user {Id} ({message})");
        SendFailure(Failure.FORCE_CLOSE_GAME, message);
    }

    private async Task DisconnectAfterFailure(string message, int connectionId) {
        await Task.Delay(FAILURE_DISCONNECT_DELAY_MS);
        GameLogic.Enqueue(() => {
            if (_connectionId == connectionId)
                Disconnect(message, DisconnectReason.Failure);
        });
    }
    
    public void ReconnectTo(World world) {
        if (!IsActive || world == null || world.Deleted)
            return;

        State = ConnectionState.Reconnecting;

        Unload(true); // Begin reconnect process, player leaves world and set gamestate to idle

        SendPacket(new Reconnect(world.Id));
    }

    public void Disconnect(string message = null, DisconnectReason reason = DisconnectReason.Unknown) {
        // Atomic, so only one of the game and network threads gets to disconnect
        if (Interlocked.Exchange(ref State, ConnectionState.Disconnected) == ConnectionState.Disconnected)
            return;

        _log.Debug($"Disconnecting user {Id} ({message}) (Reason:{reason})");

        GameLogic.Enqueue(FinishDisconnect);
    }

    private void FinishDisconnect()
    {
        Unload(false);

        RealmManager.UserDisconnected(this);
        SocketServer.DisconnectUser(this);
    }
}