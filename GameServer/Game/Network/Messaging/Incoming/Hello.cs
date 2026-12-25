using System;
using System.IO;
using System.Linq;
using System.Text;
using Common;
using Common.Database;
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

        if (BuildVersion != GameServerConfig.Config.Version) {
            user.SendFailure(Failure.INCORRECT_VERSION, GameServerConfig.Config.Version);
            return;
        }
        
        var acc = user.GameInfo.Account;
        if (user.State != ConnectionState.Reconnecting) {
            var verify = DbClient.VerifyAccount(Username, Password, Program.Guid);
            var status = verify.Status;
            acc = verify.Acc;
            if (acc == null) {
                user.SendFailure(Failure.DEFAULT, status.GetDescription());
                return;
            }
            
            if (status == VerifyStatus.AccountInUse) {
                user.SendFailure(Failure.ACCOUNT_IN_USE, "Account in use.");
                return;
            }

            // The other session has to save its progress first, this one's account was read before that
            var otherUser = RealmManager.FindUser(acc.Id);
            if (otherUser != null && otherUser != user) {
                otherUser.Disconnect("Logged in from another client", DisconnectReason.UserDisconnect);
                user.SendFailure(Failure.ACCOUNT_IN_USE, "Account in use.");
                return;
            }
        }
        
        if (acc == null) {
            user.SendFailure(Failure.DEFAULT, "Invalid user state.");
            return;
        }
        
        if (acc.IsBanned) {
            // Check if ban has expired
            if (DbClient.HasActiveBan(acc.Id)) {
                user.SendFailure(Failure.DEFAULT, "Account is banned.");
                return;
            }
        
            acc.IsBanned = false; // Update bool value 
            await DbClient.SaveAccountAsync(acc);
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
            world.Config.ShowDisplays));
    }
}