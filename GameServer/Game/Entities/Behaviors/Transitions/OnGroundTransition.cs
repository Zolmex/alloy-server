using Common.Game;

namespace GameServer.Game.Entities.Behaviors.Transitions;

// When the enemy is standing on that kind of ground
public class OnGroundTransition : BehaviorTransition {
    private readonly string _groundId;

    public OnGroundTransition(string groundId, string targetState) {
        RegisterTargetStates(targetState);
        _groundId = groundId;
    }

    public override string Tick(ref EntityView host, ref RealmTime time) {
        var tile = host.World.Map[(int)host.Stats.Pos.X, (int)host.Stats.Pos.Y];
        return tile.Exists && tile.Desc.GroundId == _groundId ? GetTargetState() : null;
    }
}
