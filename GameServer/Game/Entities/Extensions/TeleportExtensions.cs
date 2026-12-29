using Common;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

public static class TeleportExtensions {
    private const int TELEPORT_COOLDOWN_MS = 10_000;

    extension(User user) {
        // Returns false while on cooldown. Forced teleports ignore it
        public bool TeleportTo(WorldPosData pos, bool force = false) {
            if (user.GameInfo.State != GameState.Playing)
                return false;

            var world = user.GameInfo.World;
            var playerId = user.GameInfo.PlayerId;
            ref var progress = ref world.PlayerProgress.Get(playerId);
            ref var timeline = ref world.PlayerTimelines.Get(playerId);
            if (!force) {
                if (timeline.IsTeleporting || user.GetTeleportCooldown() > 0)
                    return false;

                progress.NextTeleport = GameLogic.WorldTime.TotalElapsedMs + TELEPORT_COOLDOWN_MS;
                user.GameInfo.Char.ExplorationStats.Teleports++;
            }

            if (world.Focuses.IsSpectating(playerId))
                world.Focuses.Stop(playerId, false);

            timeline.AddGoto(pos);
            world.EntityStats.Get(playerId).Move(pos.X, pos.Y);
            foreach (var other in world.Users.Values) {
                if (other != user && world.IsHidden(playerId))
                    continue;

                other.SendPacket(new Goto(playerId, pos));
                other.SendPacket(new ShowEffect((byte)ShowEffectIndex.Teleport, playerId, 0xFFFFFF, 0, pos, default));
            }

            return true;
        }

        public void TeleportToPlayer(EntityId targetId) {
            var world = user.GameInfo.World;
            if (!world.Config.AllowTeleport) {
                user.SendError("You can't teleport in this world.");
                return;
            }

            if (targetId == user.GameInfo.PlayerId || !world.Users.ContainsKey(targetId) || world.IsHidden(targetId))
                return;

            if (world.EntityConditions.Get(targetId).Has(ConditionEffectIndex.Invisible)) {
                user.SendError("You can't teleport to an invisible player.");
                return;
            }

            if (!user.TeleportTo(world.EntityStats.Get(targetId).Pos))
                user.SendError($"You can teleport again in {user.GetTeleportCooldown() / 1000 + 1} seconds.");
        }

        public int GetTeleportCooldown() {
            var nextTeleport = user.GameInfo.World.PlayerProgress.Get(user.GameInfo.PlayerId).NextTeleport;
            return (int)Math.Max(0, nextTeleport - GameLogic.WorldTime.TotalElapsedMs);
        }
    }
}
