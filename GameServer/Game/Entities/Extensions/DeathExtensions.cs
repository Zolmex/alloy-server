using Common;
using Common.Database;
using Common.Database.Models;
using Common.Utilities.Collections;
using GameServer.Game.Chat;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

public static class DeathExtensions {
    private const ushort GRAVESTONE = 0x0502;
    private const int GRAVESTONE_LIFETIME_MS = 2 * 60_000;
    private const int DISCONNECT_DELAY_MS = 1000; // Gives the client enough time to show the death screen

    extension(World world) {
        public void KillPlayer(EntityId playerId, string killer) {
            if (!world.Users.TryGetValue(playerId, out var user) || user.GameInfo.State != GameState.Playing)
                return;

            var info = user.GameInfo;
            var acc = info.Account;
            var chr = info.Char;
            ref var stats = ref world.EntityStats.Get(playerId);
            var pos = stats.Pos;
            var level = stats.GetInt(StatType.Level);

            var deathTime = DateTime.UtcNow;
            var bonuses = user.GetFameBonuses(out var firstBorn);
            var totalFame = stats.GetInt(StatType.CharFame) + bonuses.Sum(b => b.Fame);

            user.GiveDeathFame(totalFame);
            chr.IsDead = true;
            chr.TotalFame = totalFame;
            chr.DeathTime = deathTime;
            info.Unload(); // Saves the character and leaves the world

            DbClient.SaveDeathRecord(new DeathRecord { // Before the client finds out, it requests this right away
                AccId = acc.Id,
                CharId = chr.CharId,
                ObjectType = chr.ObjectType,
                Level = level,
                Killer = killer,
                TotalFame = totalFame,
                DeathTime = deathTime,
                FirstBorn = firstBorn,
                Bonuses = bonuses
            });

            var entity = new Entity(GRAVESTONE);
            ref var grave = ref world.EnterWorld(ref entity);
            var graveId = grave.Id;
            grave.Move(world, pos.X, pos.Y);
            world.EntityStats.Get(graveId).Set(StatType.Name, acc.Name);
            world.AddTimedAction(GRAVESTONE_LIFETIME_MS, w => w.LeaveWorld(graveId));

            ChatManager.ServerInfo($"{acc.Name} died at level {level} killed by {killer}!");

            user.SendPacket(new Death(acc.Id, chr.CharId, killer));
            world.AddTimedAction(DISCONNECT_DELAY_MS, _ => {
                if (user.GameInfo.Account == acc) // Users are recycled, this may be someone else by now
                    user.Disconnect(reason: DisconnectReason.Death);
            });
        }
    }
}
