using Common;
using Common.Structs;
using GameServer.Game.Entities.Components;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

public static class MovementExtensions {
    // In tiles per second, same as the client
    private const float MIN_SPEED = 4f;
    private const float MAX_SPEED = 9.6f; // With 75 speed
    private const float SPEED_TOLERANCE = 1.2f;
    private const float MAX_ALLOWANCE_SECONDS = 1f; // Positions arrive all at once after a lag spike

    extension(User user) {
        // Moves the player to a position chosen by its client, or sends it back if it couldn't have gotten there
        public void MoveFromClient(WorldPosData pos) {
            var world = user.GameInfo.World;
            var playerId = user.GameInfo.PlayerId;
            ref var stats = ref world.EntityStats.Get(playerId);
            ref var progress = ref world.PlayerProgress.Get(playerId);
            if (progress.Teleporting) // Sent before the client got its new position
                return;

            // The distance that can be moved builds up over time
            var now = GameLogic.WorldTime.TotalElapsedMs;
            var speed = GetMaxSpeed(world, ref stats);
            progress.MoveAllowance = Math.Min(speed * MAX_ALLOWANCE_SECONDS,
                progress.MoveAllowance + speed * (now - progress.LastMove) / 1000f);
            progress.LastMove = now;

            var distance = MathF.Sqrt(stats.Pos.DistSqr(pos));
            if (distance <= progress.MoveAllowance && CanEnterTile(world, stats.Pos, pos)) { // False when it's NaN
                progress.MoveAllowance -= distance;
                if (distance > 0)
                    progress.MoveAngle = stats.Pos.AngleRadians(pos);
                stats.Move(pos.X, pos.Y);
                return;
            }

            progress.Teleporting = true; // Until GotoAck
            user.SendPacket(new Goto(playerId, stats.Pos));
        }
    }

    // Slowing effects aren't considered because the client doesn't apply them, and neither is slow ground
    private static float GetMaxSpeed(World world, ref EntityStats stats) {
        var speed = MIN_SPEED + Math.Max(0, stats.GetInt(StatType.Speed)) / 75f * (MAX_SPEED - MIN_SPEED);
        ref var conditions = ref world.EntityConditions.Get(stats.Id);
        if (conditions.Has(ConditionEffectIndex.Speedy) || conditions.Has(ConditionEffectIndex.NinjaSpeedy))
            speed *= 1.5f;

        var tile = world.Map[(int)stats.Pos.X, (int)stats.Pos.Y];
        if (tile.Exists)
            speed *= Math.Max(1f, tile.Desc.Speed);
        return speed * SPEED_TOLERANCE;
    }

    // Players can always move inside of their own tile, something may have spawned on top of them
    public static bool CanEnterTile(World world, WorldPosData from, WorldPosData to) {
        var tile = world.Map[(int)to.X, (int)to.Y];
        if (!tile.Exists)
            return false;

        if (tile.X == (int)from.X && tile.Y == (int)from.Y)
            return true;

        return !tile.Desc.NoWalk && (tile.Flags & (TileFlags.OccupySquare | TileFlags.FullOccupy)) == 0;
    }
}
