using Common.Game;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class AllyOrbitInfo {
    public float Angle;
}

// Goes in circles around its owner
public record AllyOrbit : BehaviorScript {
    private readonly float _radius;
    private readonly float _speed;
    private readonly float _startAngle;

    // Turns per second, and the start angle is in degrees
    public AllyOrbit(float speed, float radius, float startAngle = 0) {
        _speed = speed;
        _radius = radius;
        _startAngle = startAngle;
    }

    public override void Start(ref EntityView host) {
        host.Behavior.Resources.ResolveResource<AllyOrbitInfo>(this).Angle = _startAngle * MathF.PI / 180f;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var info = host.Behavior.Resources.ResolveResource<AllyOrbitInfo>(this);
        info.Angle += _speed * MathF.Tau * time.ElapsedMsDelta / 1000f;

        var center = host.World.EntityStats.Get(host.Ally.OwnerId).Pos;
        host.Stats.Move(center.X + MathF.Cos(info.Angle) * _radius, center.Y + MathF.Sin(info.Angle) * _radius);
        return BehaviorTickState.BehaviorActive;
    }
}
