using Common.Game;
using Common.Resources.Xml.Descriptors;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class DurationInfo {
    public int TimeLeft;
}

public record Duration : BehaviorScript {
    private readonly BehaviorScript _behavior;
    private readonly int _duration;

    public Duration(BehaviorScript behavior, int duration) {
        _behavior = behavior;
        _duration = duration;
    }

    public override void Setup(ObjectDesc desc) {
        _behavior.Setup(desc);
    }

    public override void Start(ref EntityView host) {
        var state = host.Behavior.Resources.ResolveResource<DurationInfo>(this);
        state.TimeLeft = _duration;
        _behavior.Start(ref host);
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var state = host.Behavior.Resources.ResolveResource<DurationInfo>(this);

        if (state.TimeLeft <= 0) return BehaviorTickState.BehaviorFailed;

        _behavior.Tick(ref host, ref time);
        state.TimeLeft -= time.ElapsedMsDelta;
        return BehaviorTickState.BehaviorActive;
    }

    public override void End(ref EntityView host, ref RealmTime time) {
        _behavior.End(ref host, ref time);
        host.Behavior.Resources.RemoveResource(_behavior);
    }
}