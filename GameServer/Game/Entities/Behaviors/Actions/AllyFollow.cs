using Common.Game;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Abilities;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Follows its owner, or goes after the closest enemy when it has a range to look for them. Allies go through walls
public record AllyFollow : BehaviorScript {
    private const float LOST_RADIUS_SQR = 15f * 15f; // The owner teleported

    private readonly float _distance;
    private readonly float _enemyRange;
    private readonly float _speed;

    // In tiles per second
    public AllyFollow(float speed, float distance = 1.5f, float enemyRange = 0) {
        _speed = speed;
        _distance = distance;
        _enemyRange = enemyRange;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var world = host.World;
        ref var stats = ref host.Stats;
        var enemyId = _enemyRange > 0 ? world.GetNearestEnemy(stats.Pos, _enemyRange) : EntityId.Null;
        var target = world.EntityStats.Get(enemyId != EntityId.Null ? enemyId : host.Ally.OwnerId).Pos;
        var distSqr = stats.Pos.DistSqr(target);
        var minDist = enemyId != EntityId.Null ? 0.3f : _distance;
        if (distSqr <= minDist * minDist)
            return BehaviorTickState.OnCooldown;

        if (distSqr > LOST_RADIUS_SQR)
            stats.Move(target.X, target.Y);
        else
            stats.MoveTowards(ref time, ref target, _speed, true);
        return BehaviorTickState.BehaviorActive;
    }
}
