using Common.Game;
using Common.Utilities.Collections;

namespace GameServer.Game.Entities.Behaviors.Transitions;

public class OnParentDeathTransition : BehaviorTransition {
    public OnParentDeathTransition(string targetState) {
        RegisterTargetStates(targetState);
    }

    // The parent is only known after the behavior has started, and its id is never valid again once it's gone
    public override string Tick(ref EntityView host, ref RealmTime time) {
        ref var parentStats = ref host.World.EntityStats.Get(host.Behavior.ParentId);
        return parentStats.Id == EntityId.Null ? GetTargetState() : null;
    }
}
