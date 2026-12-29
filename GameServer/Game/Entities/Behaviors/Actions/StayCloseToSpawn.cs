using Common;
using Common.Game;
using Common.Structs;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class StayCloseToSpawnInfo {
    public WorldPosData StartPos;
}

// Goes back when it's too far from where the state started
public record StayCloseToSpawn : BehaviorScript {
    private readonly float _rangeSqr;
    private readonly float _speed;

    public StayCloseToSpawn(float speed, float range = 5) {
        _speed = speed;
        _rangeSqr = range * range;
    }

    public override void Start(ref EntityView host) {
        var info = host.Behavior.Resources.ResolveResource<StayCloseToSpawnInfo>(this);
        info.StartPos = host.Stats.Pos;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        if (host.Conditions.Has(ConditionEffectIndex.Paralyzed))
            return BehaviorTickState.BehaviorFailed;

        var info = host.Behavior.Resources.ResolveResource<StayCloseToSpawnInfo>(this);
        if (host.Stats.DistSqr(info.StartPos.X, info.StartPos.Y) <= _rangeSqr)
            return BehaviorTickState.BehaviorFailed;

        host.Stats.MoveTowards(ref time, ref info.StartPos, _speed);
        return BehaviorTickState.BehaviorActive;
    }
}
