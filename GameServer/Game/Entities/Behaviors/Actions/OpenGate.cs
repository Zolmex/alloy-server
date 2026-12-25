using Common.Utilities.Collections;
using Common.Game;
using Common.Resources.Xml;

namespace GameServer.Game.Entities.Behaviors.Actions;

public record OpenGate : BehaviorScript {
    private readonly int _area;

    private readonly string _target;
    private readonly bool _useArea;
    private readonly int _xMax;
    private readonly int _xMin;
    private readonly int _yMax;
    private readonly int _yMin;

    public OpenGate(int xMin, int xMax, int yMin, int yMax) {
        _xMin = xMin;
        _xMax = xMax;
        _yMin = yMin;
        _yMax = yMax;
    }

    public OpenGate(string target, int area = 10) {
        _target = target;
        _area = area;
        _useArea = true;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var target = _useArea ? XmlLibrary.Id2Object(_target)?.ObjectType : null;
        if (_useArea && target == null)
            return BehaviorTickState.BehaviorFailed;

        var pos = host.Stats.Pos;
        var (xMin, xMax) = _useArea ? ((int)pos.X - _area, (int)pos.X + _area) : (_xMin, _xMax);
        var (yMin, yMax) = _useArea ? ((int)pos.Y - _area, (int)pos.Y + _area) : (_yMin, _yMax);
        for (var x = xMin; x <= xMax; x++)
            for (var y = yMin; y <= yMax; y++) {
                var tile = host.World.Map[x, y];
                if (!tile.Exists || tile.ObjectId == EntityId.Null || (target != null && tile.ObjectType != target))
                    continue;

                host.World.LeaveWorld(tile.ObjectId); // The tile is freed along with it
            }

        return BehaviorTickState.BehaviorActive;
    }
}
