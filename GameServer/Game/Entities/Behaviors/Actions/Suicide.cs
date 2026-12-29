namespace GameServer.Game.Entities.Behaviors.Actions;

public record Suicide : BehaviorScript {
    private readonly int _delay;
    private readonly bool _killed;

    // With killed it counts as a kill for the players who attacked it, otherwise there isn't any loot or XP
    public Suicide(int delay = 300, bool killed = false) {
        _delay = delay;
        _killed = killed;
    }

    public override void Start(ref EntityView host) {
        var id = host.Id;
        var killed = _killed;
        host.World.AddTimedAction(_delay, w => {
            if (killed)
                w.EntityCombat.Get(id).Kill();
            else
                w.LeaveWorld(id);
        });
    }
}