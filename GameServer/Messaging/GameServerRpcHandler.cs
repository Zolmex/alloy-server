using Common;
using Common.Game;
using Common.Messaging;
using Common.Structs;
using Common.Utilities;
using GameServer.Game;
using GameServer.Game.Network;

namespace GameServer.Messaging;

public class GameServerRpcHandler : IGameServerRpc {
    private static readonly Logger _log = new Logger(typeof(GameServerRpcHandler));
    
    public Task<bool> GlobalAnnouncement(string from, string message) {
        _log.Info($"[RPC](GlobalAnnouncement) {from}: {message}");
        return Task.FromResult(true);
    }
    
    public Task<ServerInfo> GetGameServer() {
        return Task.FromResult(new ServerInfo(Program.Guid, ServerType.GameServer, GameLogic.WorldTime.TotalElapsedMs, RealmManager.Users.Count));
    }
    
    public Task<GameInfoDto?> GetUserInfo(string name, int accountId) {
        // Components can only be touched by the game thread, and this runs on a RPC one
        var tcs = new TaskCompletionSource<GameInfoDto?>(TaskCreationOptions.RunContinuationsAsynchronously);
        GameLogic.Enqueue(() => {
            try {
                tcs.SetResult(FindUserInfo(name, accountId));
            }
            catch (Exception ex) {
                tcs.SetException(ex);
            }
        });
        return tcs.Task;
    }

    private static GameInfoDto? FindUserInfo(string name, int accountId) {
        foreach (var user in RealmManager.GetUserList()) {
            var info = user.GameInfo;
            if (info.State == GameState.Playing && (info.Account.Id == accountId || info.Account.Name == name))
                return info.Data;
        }

        return null;
    }
}