using Common.Game;
using Common.Resources.Xml.Descriptors;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Only runs the first behavior that can do something, so that they don't fight over where to move.
// Wander can always move, it has to be the last one
public record Prioritize : BehaviorScript {
    private readonly BehaviorScript[] _behaviors;

    public Prioritize(params BehaviorScript[] behaviors) {
        _behaviors = behaviors;
    }

    public override void Setup(ObjectDesc desc) {
        foreach (var behavior in _behaviors)
            behavior.Setup(desc);
    }

    public override void Start(ref EntityView host) {
        foreach (var behavior in _behaviors)
            behavior.Start(ref host);
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        foreach (var behavior in _behaviors) {
            var status = behavior.Tick(ref host, ref time);
            if (status is BehaviorTickState.BehaviorActive or BehaviorTickState.BehaviorActivate)
                return status;
        }

        return BehaviorTickState.BehaviorFailed;
    }

    public override void End(ref EntityView host, ref RealmTime time) {
        foreach (var behavior in _behaviors) {
            behavior.End(ref host, ref time);
            host.Behavior.Resources.RemoveResource(behavior);
        }
    }
}
