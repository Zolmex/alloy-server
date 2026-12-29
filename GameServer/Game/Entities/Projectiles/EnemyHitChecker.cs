using System.Numerics;
using Common.Projectiles.ProjectilePaths;
using Common.Resources.Xml;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Components.Data;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Projectiles;

// A hit that was reported by a client, which happened between the last Move and the next one
public readonly record struct PendingHit(EntityId ProjectileId, EntityId TargetId, int TickId, int LastFrameAt, int ReportedAfter);

// Checks if a player's projectile could have hit an enemy on its screen. The client doesn't say exactly when it shot or when
// it hit, so this looks for any moment where it was possible. See Agents/plans/hit-validation.md
public static class EnemyHitChecker {
    private const int STEP_MS = 16;
    private const int TIME_TOLERANCE_MS = 50;
    private const float HIT_DIST = 0.5f + 0.25f; // The client's, and the tolerance
    private const float HIT_DIST_SQR = HIT_DIST * HIT_DIST;
    private const float WALL_TOLERANCE = 0.25f; // Clients can skip the corner of a wall in-between frames
    private const int MAX_STACK_STEPS = 512;

    // Until is the time of the first Move after the hit
    public static bool CouldHit(World world, TickHistory ticks, ref Projectile proj, PendingHit hit, int until) {
        return CouldHit(world, ticks, ref proj, proj.Path, hit, until) ||
               (proj.OtherPath != null && CouldHit(world, ticks, ref proj, proj.OtherPath, hit, until));
    }

    private static bool CouldHit(World world, TickHistory ticks, ref Projectile proj, ProjectilePath path, PendingHit hit,
        int until) {
        ref var stats = ref world.EntityStats.Get(hit.TargetId);
        Vector2 from, middle, to; // Glides in a straight line between these
        if (stats.History == null) // Has never moved
            from = middle = to = stats.PrevPos;
        else {
            var tickId = Math.Max(1, hit.TickId);
            // Clients keep showing the ones that aren't visible anymore until they find out
            var firstTick = world.PlayerSights.Get(proj.OwnerId).VisibleEntities.GetValueOrDefault(hit.TargetId, 1);
            var tracker = new ScreenTracker(ticks, stats.History, Math.Min(firstTick, tickId), tickId, hit.LastFrameAt);
            from = tracker.GetPos(hit.LastFrameAt);
            middle = tracker.GetPos(hit.ReportedAfter);
            to = tracker.GetPos(until);
        }

        ReadOnlySpan<TimedPos> starts;
        int lastFrameAt; // Before the shot, the client skips the time since then
        if (proj.Origin != null) {
            starts = proj.Origin.Path;
            lastFrameAt = proj.Origin.LastFrameAt;
        }
        else { // It started when the client got the packet, which was between two ticks
            var shownBy = proj.SentAfterTick < hit.TickId ? ticks.Get(proj.SentAfterTick + 1).HandledAt : until;
            starts = new[] { new TimedPos(shownBy, proj.StartPos) };
            lastFrameAt = ticks.Get(Math.Max(1, proj.SentAfterTick - 1)).HandledAt;
        }

        var lifetime = path.LifetimeMs;
        var lastStep = GetStep(until - lastFrameAt + TIME_TOLERANCE_MS, lifetime) + 1;
        Span<Vector2> offsets = lastStep < MAX_STACK_STEPS ? stackalloc Vector2[lastStep + 1] : new Vector2[lastStep + 1];
        for (var step = 0; step <= lastStep; step++)
            offsets[step] = path.PositionAt(Math.Min(step * STEP_MS, lifetime), proj.LocalId, proj.Angle);

        foreach (var (shotAt, startPos) in starts) {
            Vector2 start = startPos;
            var minElapsed = hit.LastFrameAt - shotAt - TIME_TOLERANCE_MS;
            var maxStep = Math.Min(lastStep, GetStep(until - lastFrameAt + TIME_TOLERANCE_MS, lifetime) + 1);
            lastFrameAt = shotAt;
            if (minElapsed > lifetime) // Already gone
                continue;

            for (var step = GetStep(minElapsed, lifetime); step <= maxStep; step++) {
                var pos = start + offsets[step];
                if (PlayerTimeline.GetClosestDistSqr(from - pos, middle - pos) > HIT_DIST_SQR &&
                    PlayerTimeline.GetClosestDistSqr(middle - pos, to - pos) > HIT_DIST_SQR)
                    continue;

                if (!HitsWall(world, start, offsets[..step], proj.PassesCover))
                    return true;
                break; // Everything after this is behind the wall too
            }
        }

        return false;
    }

    private static int GetStep(int elapsed, int lifetime) {
        return Math.Clamp(elapsed, 0, Math.Max(0, lifetime)) / STEP_MS;
    }

    private static bool HitsWall(World world, Vector2 start, ReadOnlySpan<Vector2> offsets, bool passesCover) {
        var startTile = new IntPoint((int)start.X, (int)start.Y);
        foreach (var offset in offsets) {
            var pos = start + offset;
            if (IsWall(world, pos.X - WALL_TOLERANCE, pos.Y - WALL_TOLERANCE, startTile, passesCover) &&
                IsWall(world, pos.X + WALL_TOLERANCE, pos.Y - WALL_TOLERANCE, startTile, passesCover) &&
                IsWall(world, pos.X - WALL_TOLERANCE, pos.Y + WALL_TOLERANCE, startTile, passesCover) &&
                IsWall(world, pos.X + WALL_TOLERANCE, pos.Y + WALL_TOLERANCE, startTile, passesCover))
                return true;
        }

        return false;
    }

    // Same as Projectile.IsBlocked on the client, except for the tiles that it hasn't discovered
    private static bool IsWall(World world, float posX, float posY, IntPoint startTile, bool passesCover) {
        var x = (int)MathF.Floor(posX);
        var y = (int)MathF.Floor(posY);
        if (x == startTile.X && y == startTile.Y) // Abilities can shoot from inside of one
            return false;

        var map = world.Map;
        if (!map.Contains(x, y) || map.GetGroundType(x, y) == WorldMap.EMPTY_GROUND)
            return true;

        var blocking = passesCover ? TileFlags.EnemyOccupySquare : TileFlags.EnemyOccupySquare | TileFlags.OccupySquare;
        if ((map.GetFlags(x, y) & blocking) == 0)
            return false;

        // The ones that can be destroyed don't block shots, they get hit instead
        return !XmlLibrary.ObjectDescs.TryGetValue(map.GetObjectType(x, y), out var desc) || !desc.Enemy;
    }
}
