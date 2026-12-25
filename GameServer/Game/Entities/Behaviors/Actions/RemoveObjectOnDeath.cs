using Common.Game;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Events;

namespace GameServer.Game.Entities.Behaviors.Actions;

public record RemoveObjectOnDeath : BehaviorScript {
    private readonly string _objName;
    private readonly int _range;

    public RemoveObjectOnDeath(string objName, int range) {
        _objName = objName;
        _range = range;
    }

    public override void Start(ref EntityView host) {
        host.Events.OnDeath.Subscribe(OnDeath);
    }

    public override void End(ref EntityView host, ref RealmTime time) {
        host.Events.OnDeath.Unsubscribe(OnDeath);
    }

    public void OnDeath(ref DeathEvent evt) {
        ref var stats = ref evt.World.EntityStats.Get(evt.HostId);
        foreach (var id in evt.World.Map.GetEntitiesByName(stats.Pos, _objName, _range * _range))
            evt.World.LeaveWorld(id);
    }
}