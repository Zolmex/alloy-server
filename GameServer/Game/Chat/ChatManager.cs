using Common.Utilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Worlds;

namespace GameServer.Game.Chat;

public static class ChatManager {
    public const string ORYX_NAME = "Oryx the Mad God";

    private static readonly Logger _log = new(typeof(ChatManager));

    // Plain message to everyone in the server
    public static void ServerInfo(string text) {
        RealmManager.BroadcastAll(user => {
            if (user.GameInfo.State == GameState.Playing)
                user.SendInfo(text);
        });
        _log.Debug(text);
    }

    public static void Realm(string realmName, string text) {
        ServerInfo($"[{realmName}] {text}");
    }

    public static void Oryx(World world, string text) {
        foreach (var user in world.Users.Values)
            user.SendEnemy(ORYX_NAME, text);
    }

    public static void WorldInfo(World world, string text) {
        foreach (var user in world.Users.Values)
            user.SendInfo(text);
        _log.Debug($"[{world.DisplayName}] {text}");
    }

    public static void Announce(string text, bool global = false) {
        var msg = $"<ANNOUNCEMENT> {text}";

        // TODO: send global announcement to all GameServer instances
        
        RealmManager.BroadcastAll(user => {
            if (user.GameInfo.State != GameState.Playing)
                return;
            
            user.SendInfo(msg);
        });
        _log.Debug(msg);
    }
}