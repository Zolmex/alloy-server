using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Common;
using Common.Database;
using Common.Database.Models;
using Common.Network;
using Common.Resources.Config;
using Common.Utilities;
using GameServer.Game;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.HELLO)]
public record Hello : IIncomingPacket {
    private static readonly Logger _log = new(typeof(Hello));

    // The database only does one thing at a time, more logins would just keep the thread pool waiting
    private static readonly SemaphoreSlim _loginLock = new(1);

    public string BuildVersion;
    public int GameId;
    public string MapJSON;
    public int MapJSONLength;
    public string Password;
    public string Username;

    public void Read(ref SpanReader rdr) {
        BuildVersion = rdr.ReadUTF();
        GameId = rdr.ReadInt32();
        Username = rdr.ReadUTF();
        Password = rdr.ReadUTF();
        MapJSONLength = rdr.ReadInt32();
        MapJSON = Encoding.UTF8.GetString(rdr.ReadBytes(MapJSONLength));
    }

    public async Task Handle(User user) {
        if (user.State == ConnectionState.Ready) // Already playing
            return;

        if (!IsSameVersion(BuildVersion, Program.Version)) {
            user.SendFailure(Failure.INCORRECT_VERSION, Program.Version);
            return;
        }
        
        if (user.State == ConnectionState.Reconnecting) {
            EnterWorld(user, user.GameInfo.Account);
            return;
        }

        if (user.LoggingIn)
            return;

        user.LoggingIn = true;
        await LogInAsync(user, user.ConnectionId);
    }

    // Only MAJOR.MINOR, the client and the server each count their own patches
    private static bool IsSameVersion(string client, string server) {
        return Version.TryParse(client, out var clientVersion) &&
               Version.TryParse(server, out var serverVersion) &&
               clientVersion.Major == serverVersion.Major &&
               clientVersion.Minor == serverVersion.Minor;
    }

    // The database can take seconds to respond, so the game thread never waits for it
    private async Task LogInAsync(User user, int connectionId, int waitForAccId = 0) {
        Account acc = null;
        var status = VerifyStatus.InternalError;
        var banned = false;
        var start = 0L;

        await _loginLock.WaitAsync();
        try {
            if (waitForAccId != 0)
                await DbClient.WaitForSaveAsync(waitForAccId);

            await Task.Run(() => {
                if (user.ConnectionId != connectionId || !user.IsActive) // Left while waiting for its turn
                    return;

                start = Stopwatch.GetTimestamp();
                (acc, status) = DbClient.VerifyAccount(Username, Password, Program.Guid);
                banned = acc is { IsBanned: true } && DbClient.HasActiveBan(acc.Id) ||
                         acc is { IsAdmin: false } && DbClient.IsIpBanned(user.Network.IP);
            });
        }
        catch (Exception ex) {
            _log.Error($"Failed to log in: {ex}");
            acc = null;
            status = VerifyStatus.InternalError;
        }
        finally {
            _loginLock.Release();
        }

        GameLogic.Enqueue(() => FinishLogin(user, connectionId, acc, status, banned, start));
    }

    private void FinishLogin(User user, int connectionId, Account acc, VerifyStatus status, bool banned, long start) {
        if (user.ConnectionId != connectionId) // It belongs to another connection now
            return;

        user.LoggingIn = false;
        if (!user.IsActive)
            return;

        if (acc == null) {
            if (status == VerifyStatus.AccountInUse)
                user.SendFailure(Failure.ACCOUNT_IN_USE, "Account in use.");
            else
                user.SendFailure(Failure.DEFAULT, status.GetDescription());
            return;
        }

        // The other session has to save its progress first, this one's account was read before that
        var otherUser = RealmManager.FindUser(acc.Id);
        if (otherUser != null && otherUser != user) {
            otherUser.Kick("Your account logged in from another client.");
            user.SendFailure(Failure.ACCOUNT_IN_USE, "Account in use.");
            return;
        }

        // Read it again if it changed in the meantime, otherwise that progress would be lost
        if (RealmManager.IsDisconnecting(acc.Id) || DbClient.SavedSince(acc.Id, start)) {
            user.LoggingIn = true;
            _ = LogInAsync(user, connectionId, acc.Id);
            return;
        }

        if (banned) {
            user.SendFailure(Failure.DEFAULT, "Account is banned.");
            return;
        }

        if (acc.IsBanned) { // It expired
            acc.IsBanned = false;
            _ = DbClient.SaveAccountAsync(acc);
        }

        EnterWorld(user, acc);
    }

    private void EnterWorld(User user, Account acc) {
        if (acc == null) {
            user.SendFailure(Failure.DEFAULT, "Invalid user state.");
            return;
        }

        if (acc.IsBanned) {
            user.SendFailure(Failure.DEFAULT, "Account is banned.");
            return;
        }

        if (GameServerConfig.Config.AdminOnly && !acc.IsAdmin) {
            user.SendFailure(Failure.DEFAULT, "Admin only server.");
            return;
        }
        
        RealmManager.Worlds.TryGetValue(GameId, out var world);
        
        if (GameId == World.TEST_ID) {
            if (!acc.IsAdmin) {
                user.SendFailure(Failure.FORCE_CLOSE_GAME, "Only players with admin permissions can make test maps.");
                return;
            }

            if (MapJSONLength < 1 || string.IsNullOrEmpty(MapJSON)) {
                user.SendFailure(Failure.FORCE_CLOSE_GAME, "Invalid test map data.");
                return;
            }

            try {
                world = new TestWorld(acc.Name, MapJSON);
            }
            catch (Exception ex) {
                _log.Error($"Failed to load test map from {acc.Name}: {ex}");
                user.SendFailure(Failure.FORCE_CLOSE_GAME, "Invalid test map data.");
                return;
            }

            RealmManager.AddWorld(world);
        }
        else if (world == null || world.Deleted || !world.CanEnter(acc)) {
            user.SendFailure(Failure.DEFAULT, $"Invalid target world: {GameId}");
            return;
        }
        
        var seed = (uint)Random.Shared.Next(1, int.MaxValue);
        user.SetGameInfo(acc, seed, world);
        
        user.SendPacket(new MapInfo(
            world.Map.Data.Width,
            world.Map.Data.Height,
            world.Config.Name,
            world.DisplayName,
            world.Config.Difficulty,
            seed,
            world.Config.Background,
            world.Config.AllowTeleport,
            world.Config.ShowDisplays,
            world.Music ?? ""));
    }
}