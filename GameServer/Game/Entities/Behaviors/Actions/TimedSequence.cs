using Common.Game;
using Common.Resources.Xml.Descriptors;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class TimedSequenceInfo {
    public int Index;
    public int TimeLeft;
}

// Runs one behavior after another, each of them for its own time, and starts over after the last one
public record TimedSequence : BehaviorScript {
    private readonly (int TimeMs, BehaviorScript Script)[] _steps;

    public TimedSequence(params (int, BehaviorScript)[] steps) {
        _steps = steps;
    }

    public override void Setup(ObjectDesc desc) {
        foreach (var step in _steps)
            step.Script.Setup(desc);
    }

    public override void Start(ref EntityView host) {
        var state = host.Behavior.Resources.ResolveResource<TimedSequenceInfo>(this);
        state.Index = 0;
        state.TimeLeft = _steps[0].TimeMs;
        _steps[0].Script.Start(ref host);
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var state = host.Behavior.Resources.ResolveResource<TimedSequenceInfo>(this);
        state.TimeLeft -= time.ElapsedMsDelta;
        if (state.TimeLeft <= 0) {
            EndStep(ref host, ref time, state.Index);
            state.Index = (state.Index + 1) % _steps.Length;
            state.TimeLeft = _steps[state.Index].TimeMs;
            _steps[state.Index].Script.Start(ref host);
        }

        return _steps[state.Index].Script.Tick(ref host, ref time);
    }

    public override void End(ref EntityView host, ref RealmTime time) {
        EndStep(ref host, ref time, host.Behavior.Resources.ResolveResource<TimedSequenceInfo>(this).Index);
    }

    private void EndStep(ref EntityView host, ref RealmTime time, int index) {
        _steps[index].Script.End(ref host, ref time);
        host.Behavior.Resources.RemoveResource(_steps[index].Script);
    }
}
