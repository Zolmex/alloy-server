using Common;
using Common.Database;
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

    public Task<BuyStatus?> BuySkin(int accountId, int skinType) {
        return ChangeAccount(accountId, info => DbClient.BuySkinAsync(info.Account, (ushort)skinType));
    }

    public Task<BuyStatus?> BuyCharSlot(int accountId) {
        return ChangeAccount(accountId, info => DbClient.BuyCharSlotAsync(info.Account));
    }

    public Task<RenameStatus?> ChangeName(int accountId, string newName) {
        return ChangeAccount(accountId, info => {
            var status = DbClient.BuyNameAsync(info.Account, newName);
            if (info.State == GameState.Playing)
                info.World.EntityStats.Get(info.PlayerId).Set(StatType.Name, info.Account.Name);
            return status;
        });
    }

    public Task<DeleteCharStatus?> DeleteCharacter(int accountId, int charId) {
        return ChangeAccount(accountId, info => info.Char?.CharId == charId
            ? Task.FromResult(DeleteCharStatus.InUse)
            : DbClient.DeleteCharacterAsync(info.Account, charId));
    }

    // Finishes once the progress of a player that's leaving can be read from the database
    public async Task WaitForSave(int accountId) {
        while (RealmManager.IsDisconnecting(accountId))
            await Task.Delay(50);
        await DbClient.WaitForSaveAsync(accountId);
    }

    // Null if the account isn't in use here
    private Task<T?> ChangeAccount<T>(int accountId, Func<GameInfo, Task<T>> change) where T : struct {
        var tcs = new TaskCompletionSource<T?>(TaskCreationOptions.RunContinuationsAsynchronously);
        GameLogic.Enqueue(async () => {
            try {
                var info = RealmManager.FindUser(accountId)?.GameInfo;
                if (info == null) {
                    await WaitForSave(accountId);
                    tcs.SetResult(null);
                    return;
                }

                var acc = info.Account;
                var result = change(info); // Already changed here, what's left is saving the account
                if (info.State == GameState.Playing) {
                    ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
                    stats.Set(StatType.Credits, acc.Stats.CurrentCredits);
                    stats.Set(StatType.Fame, acc.Stats.CurrentFame);
                }

                tcs.SetResult(await result);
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