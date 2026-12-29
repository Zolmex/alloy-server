using System.Collections.Generic;
using Common.Game;
using Common.Resources.Xml;
using Common.Structs;
using Common.Utilities;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class GroundTransformInfo {
    public readonly List<(IntPoint Pos, ushort GroundType)> OldTiles = [];
}

// Changes the ground around the enemy. It goes back to what it was when the state ends, unless it persists. With a
// direction, it only changes the quarter on that side
public record GroundTransform : BehaviorScript {
    private readonly float? _direction;
    private readonly string _groundId;
    private readonly bool _persist;
    private readonly int _radius;

    public GroundTransform(string groundId, int radius = 0, bool persist = false, float? direction = null) {
        _direction = direction?.Deg2Rad();
        _groundId = groundId;
        _radius = radius;
        _persist = persist;
    }

    public override void Start(ref EntityView host) {
        var info = host.Behavior.Resources.ResolveResource<GroundTransformInfo>(this);
        info.OldTiles.Clear();

        var type = XmlLibrary.Id2Tile(_groundId).GroundType;
        var hostX = (int)host.Stats.Pos.X;
        var hostY = (int)host.Stats.Pos.Y;
        for (var x = hostX - _radius; x <= hostX + _radius; x++)
            for (var y = hostY - _radius; y <= hostY + _radius; y++) {
                if (!IsInDirection(x - hostX, y - hostY))
                    continue;

                var tile = host.World.Map[x, y];
                if (!tile.Exists || tile.GroundType == type)
                    continue;

                if (!_persist)
                    info.OldTiles.Add((tile.Pos, tile.GroundType));

                tile.GroundType = type;
                host.World.PlayerSights.TileUpdate(tile.Pos);
            }
    }

    public override void End(ref EntityView host, ref RealmTime time) {
        var info = host.Behavior.Resources.ResolveResource<GroundTransformInfo>(this);
        foreach (var (pos, groundType) in info.OldTiles) {
            var tile = host.World.Map[pos.X, pos.Y];
            tile.GroundType = groundType;
            host.World.PlayerSights.TileUpdate(pos);
        }
    }

    // The diagonals between the quarters don't belong to any of them
    private bool IsInDirection(int x, int y) {
        if (_direction == null)
            return true;

        var (sin, cos) = MathF.SinCos(_direction.Value);
        return x * cos + y * sin > MathF.Abs(y * cos - x * sin) + 0.1f;
    }
}
