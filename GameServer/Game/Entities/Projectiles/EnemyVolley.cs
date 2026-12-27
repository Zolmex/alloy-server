using System.Numerics;
using Common;
using Common.Projectiles.ProjectilePaths;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;

namespace GameServer.Game.Entities.Projectiles;

// Projectiles that an enemy shot at the same time. Shared by every player that was told about them, each one has its own
// EnemyShots because they don't see them at the same time or in the same place. The enemy can be gone before they hit
public class EnemyVolley {
    public required EntityId OwnerId { get; init; }
    public required string OwnerName { get; init; }
    public required PositionHistory OwnerHistory { get; init; } // Null if it had never moved
    public required WorldPosData OwnerPos { get; init; } // Only when there's no history
    public required WorldPosData Offset { get; init; }
    public required ushort FirstId { get; init; }
    public required byte Count { get; init; }
    public required float AngleDeg { get; init; }
    public required float AngleIncDeg { get; init; }
    public required ProjectilePath Path { get; init; }
    public required int LifetimeMs { get; init; }
    public required int Damage { get; init; }
    public required bool MultiHit { get; init; }
    public required bool PassesCover { get; init; }
    public required bool ArmorPiercing { get; init; }
    public required (ConditionEffectIndex, int)[] Effects { get; init; }

    private List<Vector2>[] _offsets; // For each projectile, one per step

    // Distance from the start. Only calculated by the first player that gets to each step, it's the same for everyone
    public Vector2 GetOffset(int index, int step) {
        _offsets ??= new List<Vector2>[Count];
        var offsets = _offsets[index] ??= [];
        while (offsets.Count <= step) {
            var angle = (AngleDeg + AngleIncDeg * index).Deg2Rad();
            offsets.Add(Path.PositionAt(offsets.Count * EnemyShot.STEP_MS, (ushort)(FirstId + index), angle));
        }

        return offsets[step];
    }
}
