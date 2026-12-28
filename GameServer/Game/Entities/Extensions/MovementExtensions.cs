using Common;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

public static class MovementExtensions {
    // In tiles per second, same as the client
    private const float MIN_SPEED = 4f;
    private const float MAX_SPEED = 9.6f; // With 75 speed
    private const float SPEED_TOLERANCE = 1.2f;

    // Slowing effects aren't considered because the client doesn't apply them, and neither is slow ground
    public static float GetMaxSpeed(World world, EntityId playerId, WorldPosData pos) {
        ref var stats = ref world.EntityStats.Get(playerId);
        var speed = MIN_SPEED + Math.Max(0, stats.GetInt(StatType.Speed)) / 75f * (MAX_SPEED - MIN_SPEED);
        ref var conditions = ref world.EntityConditions.Get(playerId);
        if (conditions.Has(ConditionEffectIndex.Speedy) || conditions.Has(ConditionEffectIndex.NinjaSpeedy))
            speed *= 1.5f;

        var tile = world.Map[(int)pos.X, (int)pos.Y];
        if (tile.Exists) {
            speed *= Math.Max(1f, tile.Desc.Speed);
            if (tile.Desc.Push)
                speed += MathF.Sqrt(tile.Desc.DX * tile.Desc.DX + tile.Desc.DY * tile.Desc.DY) * 1000;
        }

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
