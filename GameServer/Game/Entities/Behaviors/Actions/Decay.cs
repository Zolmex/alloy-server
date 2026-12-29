using Common.Game;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class DecayInfo {
    public int TimeLeft;
}

// Disappears after some time in the same state. Suicide does it even if the state changes before that
public record Decay : BehaviorScript {
    private readonly int _time;

    public Decay(int time = 10000) {
        _time = time;
    }

    public override void Start(ref EntityView host) {
        var info = host.Behavior.Resources.ResolveResource<DecayInfo>(this);
        info.TimeLeft = _time;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var info = host.Behavior.Resources.ResolveResource<DecayInfo>(this);
        info.TimeLeft -= time.ElapsedMsDelta;
        if (info.TimeLeft > 0)
            return BehaviorTickState.OnCooldown;

        host.World.LeaveWorld(host.Id);
        return BehaviorTickState.BehaviorActive;
    }
}
