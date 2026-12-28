using Common;
using Common.Game;
using Common.Resources.Xml.Descriptors;
using Common.Utilities;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Events;
using GameServer.Game.Entities.Extensions;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Behaviors.Actions;

public record LootDrop : BehaviorScript {
    private const int BAG_SIZE = 8;
    private const float MAX_BAG_OFFSET = 0.5f; // From where the enemy died, so bags aren't all in the same place

    private readonly ILoot[] _loots;
    private readonly bool _public;

    // Every player that qualifies gets their own bag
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

        var playerDrops = new Dictionary<int, Queue<Item>>();
        var boostedAccIds = new HashSet<int>(); // Their bags look different
        foreach (ref var record in host.Combat.DamageRecords.AsSpan()) {
            if (record.FromAccId <= 0) // Only players can get loot
                continue;

            var key = _public ? -1 : record.FromAccId;
            if (!playerDrops.TryGetValue(key, out var drops))
                drops = playerDrops[key] = new Queue<Item>();
            
            var boosts = new LootBoosts(ref host.World.PlayerProgress.Get(record.Id));
            if (!_public && boosts.HasDropBoost)
                boostedAccIds.Add(key);

            foreach (var loot in _loots)
                loot.Populate(ref host, ref drops, ref record, boosts);
        }

        foreach (var (accId, drops) in playerDrops)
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
                host.World.SpawnLootBag(bagType, boostedAccIds.Contains(accId), pos, items, accId);
            }
    }
}
