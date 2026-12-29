using Common;
using Common.Game;
using Common.Resources.Xml.Descriptors;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Components.Data;
using GameServer.Game.Entities.Events;
using GameServer.Game.Entities.Extensions;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Behaviors.Actions;

public record LootDrop : BehaviorScript {
    private const int BAG_SIZE = 8;
    private const float MAX_BAG_OFFSET = 0.5f; // From where the enemy died, so bags aren't all in the same place

    private readonly ILoot[] _loots;
    private readonly bool _public;

    // Every player that qualifies gets their own bag, that others can't see. Public loot is only one for all of them
    public LootDrop(params ILoot[] loots) : this(false, loots) {
    }

    public LootDrop(bool publicLoot, params ILoot[] loots) {
        _loots = loots;
        _public = publicLoot;
    }

    public override void Start(ref EntityView host) {
        host.Events.OnDeath.Subscribe(HandleLoot);
    }

    public override void End(ref EntityView host, ref RealmTime time) {
        host.Events.OnDeath.Unsubscribe(HandleLoot);
    }

    private void HandleLoot(ref DeathEvent evt) {
        var host = new EntityView(evt.World, evt.HostId);
        if (!host.Combat.Killed) // Despawned
            return;

        if (_public) {
            DropPublicLoot(ref host);
            return;
        }

        foreach (ref var record in host.Combat.DamageRecords.AsSpan()) {
            if (record.FromAccId <= 0) // Only players can get loot
                continue;

            var boosts = new LootBoosts(ref host.World.PlayerProgress.Get(record.Id));
            SpawnBags(ref host, RollLoot(ref host, ref record, boosts), boosts.HasDropBoost, record.FromAccId);
        }
    }

    // As if a single player had done all of the damage, with the boosts of whoever did the most
    private void DropPublicLoot(ref EntityView host) {
        var topId = EntityId.Null;
        var topDamage = 0;
        var totalDamage = 0;
        foreach (ref var record in host.Combat.DamageRecords.AsSpan()) {
            if (record.FromAccId <= 0)
                continue;

            totalDamage += record.DamageDealt;
            if (record.DamageDealt > topDamage) {
                topDamage = record.DamageDealt;
                topId = record.Id;
            }
        }

        if (topDamage == 0) // No player has hit it
            return;

        var total = new DamageRecord(topId, totalDamage, -1);
        var boosts = new LootBoosts(ref host.World.PlayerProgress.Get(topId));
        SpawnBags(ref host, RollLoot(ref host, ref total, boosts), false, -1);
    }

    private Queue<Item> RollLoot(ref EntityView host, ref DamageRecord record, LootBoosts boosts) {
        var drops = new Queue<Item>();
        foreach (var loot in _loots)
            loot.Populate(ref host, ref drops, ref record, boosts);
        return drops;
    }

    private static void SpawnBags(ref EntityView host, Queue<Item> drops, bool boosted, int accId) {
        while (drops.Count > 0) {
            var bagType = 0;
            var items = new List<Item>(BAG_SIZE);
            while (items.Count < BAG_SIZE && drops.TryDequeue(out var item)) {
                bagType = InventoryUtils.GetBestBagType(bagType, item.BagType);
                items.Add(item);
            }

            var pos = host.Stats.Pos;
            pos.X += (Random.Shared.NextSingle() * 2 - 1) * MAX_BAG_OFFSET;
            pos.Y += (Random.Shared.NextSingle() * 2 - 1) * MAX_BAG_OFFSET;
            host.World.SpawnLootBag(bagType, boosted, pos, items, accId);
        }
    }
}
