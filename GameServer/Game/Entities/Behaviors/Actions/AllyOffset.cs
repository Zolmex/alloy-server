using Common.Structs;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Appears next to where it was summoned instead of right there
public record AllyOffset : BehaviorScript {
    private readonly float? _angle;
    private readonly float _distance;

    // The angle is in degrees, and it's a random one when there's none
    public AllyOffset(float distance, float? angle = null) {
        _distance = distance;
        _angle = angle;
    }

    public override void Start(ref EntityView host) {
        var angle = _angle * MathF.PI / 180f ?? Random.Shared.NextSingle() * MathF.Tau;
        var pos = host.Stats.Pos;
        var target = new WorldPosData(pos.X + MathF.Cos(angle) * _distance, pos.Y + MathF.Sin(angle) * _distance);
        if (host.World.Map.Contains((int)target.X, (int)target.Y))
            host.Stats.Move(target.X, target.Y);
    }
}
