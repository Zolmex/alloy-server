using Common;
using Common.Game;
using Common.Structs;
using Common.Utilities.Collections;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Goes back towards the center of the realm when the terrain is too low, which keeps enemies in their own area
public record StayAbove : BehaviorScript {
    private readonly int _altitude;
    private readonly float _speed;

    public StayAbove(float speed, int altitude) {
        _speed = speed;
        _altitude = altitude;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        if (host.Conditions.Has(ConditionEffectIndex.Paralyzed))
            return BehaviorTickState.BehaviorFailed;

        var map = host.World.Map;
        var x = (int)host.Stats.Pos.X;
        var y = (int)host.Stats.Pos.Y;
        if (!map.Contains(x, y))
            return BehaviorTickState.BehaviorFailed;

        var elevation = map.Data.Tiles[x, y].Elevation; // Only realms have it
        if (elevation == 0 || elevation >= _altitude)
            return BehaviorTickState.BehaviorFailed;

        var center = new WorldPosData(map.Data.Width / 2f, map.Data.Height / 2f);
        host.Stats.MoveTowards(ref time, ref center, _speed);
        return BehaviorTickState.BehaviorActive;
    }
}
