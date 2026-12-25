using Common.Game;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Events;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Whoever damaged the host also counts as having damaged the target, which is the one that drops the loot
public record TransferDamageOnDeath : BehaviorScript {
    private readonly float _rangeSqr;
    private readonly string _target;

    public TransferDamageOnDeath(string target, float range = 50) {
        _target = target;
        _rangeSqr = range * range;
    }

    public override void Start(ref EntityView host) {
        host.Events.OnDeath.Subscribe(OnDeath);
    }

    public override void End(ref EntityView host, ref RealmTime time) {
        host.Events.OnDeath.Unsubscribe(OnDeath);
    }

    private void OnDeath(ref DeathEvent evt) {
        var host = new EntityView(evt.World, evt.HostId);
        if (!host.Combat.Killed) // Despawned
            return;

        var targetId = host.World.Map.GetNearestOtherEntityByName(host.Stats.Pos, host.Id, _target, _rangeSqr);
        ref var target = ref host.World.EntityCombat.Get(targetId);
        if (target.Id == EntityId.Null)
            return;

        foreach (ref var record in host.Combat.DamageRecords.AsSpan())
            target.AddRecord(record.Id, record.DamageDealt, record.FromAccId);
    }
}
