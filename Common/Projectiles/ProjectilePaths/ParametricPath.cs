using System;
using System.Numerics;
using Common.Network;
using Common.Resources.Xml.Descriptors;

namespace Common.Projectiles.ProjectilePaths;

// Draws an infinity symbol around the start position. Four consecutive projectiles cover both directions of both sides
public class ParametricPath : ProjectilePathSegment {
    private readonly float magnitude;

    public ParametricPath(float magnitude, float? angle = null, int? lifetimeMs = null, int? timeOffset = null,
        params PathSegmentModifier[] mods)
        : base(PathType.ParametricPath, 0, angle, lifetimeMs, timeOffset, mods) {
        this.magnitude = magnitude;
    }

    public override Vector2 PositionAt(int elapsedLifetimeMs, int projId, float angle) {
        if (TimeOffset > 0 && elapsedLifetimeMs < TimeOffset)
            return Vector2.Zero;

        elapsedLifetimeMs -= TimeOffset;

        ApplyModifiers(ref elapsedLifetimeMs);

        var turn = elapsedLifetimeMs / (float)LifetimeMs * 2 * MathF.PI;
        var x = MathF.Sin(turn) * (projId % 2 == 1 ? 1 : -1);
        var y = MathF.Sin(2 * turn) * (projId % 4 < 2 ? 1 : -1);
        var (sin, cos) = MathF.SinCos(GetAngle(angle));
        return new Vector2(x * cos - y * sin, x * sin + y * cos) * magnitude;
    }

    public override void Write(ref SpanWriter wtr) {
        base.Write(ref wtr);
        wtr.Write(magnitude);
    }
}
