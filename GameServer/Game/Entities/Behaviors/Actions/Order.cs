using Common.Game;

namespace GameServer.Game.Entities.Behaviors.Actions;

public record Order : BehaviorScript {
    private readonly string _children;
    private readonly float _range;
    private readonly bool _repeat;
    private readonly string _targetState;

    // With repeat, it also affects the ones that show up later or leave that state
    public Order(float range, string children, string targetState, bool repeat = false) {
        _range = range;
        _children = children;
        _targetState = targetState;
        _repeat = repeat;
    }

    public override void Start(ref EntityView host) {
        if (_repeat)
            return;

        foreach (var id in host.World.Map.GetEntitiesByName(host.Stats.Pos, _children, _range * _range)) {
            ref var behavior = ref host.World.EntityBehaviors.Get(id);
            behavior.TransitionTo(_targetState, ref GameLogic.WorldTime);
        }
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        if (!_repeat)
            return BehaviorTickState.OnCooldown;

        foreach (var id in host.World.Map.GetEntitiesByName(host.Stats.Pos, _children, _range * _range)) {
            ref var behavior = ref host.World.EntityBehaviors.Get(id);
            if (!behavior.IsInState(_targetState))
                behavior.TransitionTo(_targetState, ref time);
        }

        return BehaviorTickState.BehaviorActive;
    }
}