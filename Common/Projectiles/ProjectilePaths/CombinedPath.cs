#region

using System.Linq;
using System.Numerics;
using Common.Network;
using Common.Resources.Xml.Descriptors;

#endregion

namespace Common.Projectiles.ProjectilePaths;

public class CombinedPath : ProjectilePathSegment {
    private ProjectilePathSegment[] _segments;

    public CombinedPath(int? timeOffset = null, params ProjectilePathSegment[] segments)
        : base(PathType.CombinedPath, 0, timeOffset: timeOffset) {
        _segments = segments;

        LifetimeMs = segments.Max(i => i.TimeOffset + i.LifetimeMs);
    }

    public override Vector2 PositionAt(int elapsedLifetimeMs, int projId, float angle) {
        var p = Vector2.Zero;
        if (TimeOffset > 0 && elapsedLifetimeMs < TimeOffset)
            return p;

        elapsedLifetimeMs -= TimeOffset;

        ApplyModifiers(ref elapsedLifetimeMs);

        var deltaX = 0f;
        var deltaY = 0f;

        var count = 0;
        foreach (var segment in _segments) {
            if (segment.TimeOffset > 0 && elapsedLifetimeMs < segment.TimeOffset)
                continue;

            var segmentOffset = segment.PositionAt(elapsedLifetimeMs, projId, angle);
            deltaX += segmentOffset.X;
            deltaY += segmentOffset.Y;
            count++;
        }

        p.X = deltaX / count; // Return average deltaX and deltaY
        p.Y = deltaY / count;
        return p;
    }

    public override void Write(ref SpanWriter wtr) {
        wtr.Write((byte)_segments.Length);
        foreach (var segment in _segments) {
            wtr.Write((byte)segment.Type);
            segment.Write(ref wtr);
        }

        wtr.Write(TimeOffset);
        wtr.Write(_mods);
    }

    public override ProjectilePathSegment Clone() {
        var ret = (CombinedPath)base.Clone();
        ret._segments = _segments.Select(i => i.Clone()).ToArray();
        return ret;
    }
}