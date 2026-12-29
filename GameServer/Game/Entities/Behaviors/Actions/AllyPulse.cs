using Common.Game;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class AllyPulseInfo {
    public bool Done;
    public int TimeLeft;
}

// What allies do every now and then. It only happens once when there's no cooldown
public abstract record AllyPulse : BehaviorScript {
    private readonly int _cooldown;
    private readonly int _delay;

    protected AllyPulse(int cooldown, int delay) {
        _cooldown = cooldown;
        _delay = delay;
    }

    protected abstract void Pulse(ref EntityView host);

    public override void Start(ref EntityView host) {
        host.Behavior.Resources.ResolveResource<AllyPulseInfo>(this).TimeLeft = _delay;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var info = host.Behavior.Resources.ResolveResource<AllyPulseInfo>(this);
        if (info.Done)
            return BehaviorTickState.BehaviorDeactivate;

        info.TimeLeft -= time.ElapsedMsDelta;
        if (info.TimeLeft > 0)
            return BehaviorTickState.OnCooldown;

        info.Done = _cooldown <= 0;
        info.TimeLeft += _cooldown;
        Pulse(ref host);
        return BehaviorTickState.BehaviorActive;
    }
}
