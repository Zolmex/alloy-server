namespace GameServer.Game.Entities.Behaviors.Actions;

// Removes nearby entities without killing them, so they don't give out any rewards
public record RemoveEntity : BehaviorScript {
    private readonly string _name;
    private readonly float _rangeSqr;

    public RemoveEntity(float range, string name) {
        _rangeSqr = range * range;
        _name = name;
    }

    public override void Start(ref EntityView host) {
        foreach (var id in host.World.Map.GetEntitiesByName(host.Stats.Pos, _name, _rangeSqr))
            if (id != host.Id)
                host.World.LeaveWorld(id);
    }
}
