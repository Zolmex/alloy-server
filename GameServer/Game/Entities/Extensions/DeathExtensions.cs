using Common;
using Common.Database;
using Common.Database.Models;
using Common.Resources.Xml;
using Common.Utilities.Collections;
using GameServer.Game.Chat;
using GameServer.Game.Entities.Components;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Entities.Extensions;

public static class DeathExtensions {
    private const int PERMANENT = -1;
    private const int MAX_LEVEL = 20;

    // By how many stats were maxed, starting from one
    private static readonly ushort[] _maxedGravestones = [0x0726, 0x0727, 0x0728, 0x0729, 0x072a, 0x072b, 0x072c, 0x072d];

    private const int DISCONNECT_DELAY_MS = 1000; // Gives the client enough time to show the death screen

    extension(World world) {
        public void KillPlayer(EntityId playerId, string killer) {
            if (!world.Users.TryGetValue(playerId, out var user) || user.GameInfo.State != GameState.Playing)
                return;

            var info = user.GameInfo;
            var acc = info.Account;
            var chr = info.Char;
            ref var stats = ref world.EntityStats.Get(playerId);

            if (world is TestWorld) { // Nothing is lost there, it only sends them out
                user.ReconnectTo(RealmManager.Worlds[World.NEXUS_ID]);
                return;
            }

            var pos = stats.Pos;
            var level = stats.GetInt(StatType.Level);

            var deathTime = DateTime.UtcNow;
            var bonuses = user.GetFameBonuses(out var firstBorn);
            var maxedStats = CountMaxedStats(ref stats, chr.ObjectType);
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

            var (graveType, graveLifetime) = GetGravestone(level, maxedStats);
            var entity = new Entity(graveType);
            ref var grave = ref world.EnterWorld(ref entity);
            var graveId = grave.Id;
            grave.Move(world, pos.X, pos.Y);
            world.EntityStats.Get(graveId).Set(StatType.Name, $"{acc.Name} ({maxedStats}/{_maxedGravestones.Length}, {totalFame})");
            if (graveLifetime != PERMANENT)
                world.AddTimedAction(graveLifetime, w => w.LeaveWorld(graveId));

            ChatManager.ServerInfo($"{acc.Name} died at level {level} killed by {killer}!");

            user.SendPacket(new Death(acc.Id, chr.CharId, killer));
            world.AddTimedAction(DISCONNECT_DELAY_MS, _ => {
                if (user.GameInfo.Account == acc) // Users are recycled, this may be someone else by now
                    user.Disconnect(reason: DisconnectReason.Death);
            });
        }
    }

    // Boosts don't count
    private static int CountMaxedStats(ref EntityStats stats, ushort classType) {
        var count = 0;
        foreach (var (stat, desc) in XmlLibrary.PlayerDescs[classType].Stats)
            if (stats.GetBase(stat) >= desc.MaxValue)
                count++;
        return count;
    }

    private static (ushort Type, int LifetimeMs) GetGravestone(int level, int maxedStats) {
        if (maxedStats > 0)
            return (_maxedGravestones[maxedStats - 1], PERMANENT);

        return level switch {
            <= 1 => (0x0723, 30_000),
            < MAX_LEVEL => (0x0724, 60_000),
            _ => (0x0725, 5 * 60_000)
        };
    }
}
