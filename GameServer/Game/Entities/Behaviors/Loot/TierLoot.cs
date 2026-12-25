using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Components.Data;

namespace GameServer.Game.Entities.Behaviors.Loot;

// Drops a random item from the given tier
public class TierLoot : ILoot {
    private readonly int _tier;
    private readonly ItemType _itemType;
    private readonly float _dropChance;
    private readonly float _threshold;
    private Item[] _items;

    public TierLoot(int tier, ItemType itemType, float dropChance, float threshold = 0) {
        _tier = tier;
        _itemType = itemType;
        _dropChance = dropChance;
        _threshold = threshold;
    }
    
    public void Populate(ref EntityView host, ref Queue<Item> drops, ref DamageRecord record,
        LootBoosts boosts) {
        if ((float)record.DamageDealt / host.Stats.GetInt(StatType.MaxHP) < _threshold)
            return;

        if (!boosts.Roll(_dropChance))
            return;

        // ItemType values are the same as the slot types. Untiered items have a tier of -1
        _items ??= XmlLibrary.ItemDescs.Values
            .Where(i => i.Tier == _tier && (_itemType == ItemType.All || i.SlotType == (int)_itemType))
            .ToArray();
        if (_items.Length == 0)
            return;

        var item = _items[Random.Shared.Next(_items.Length)];
        drops.Enqueue(new Item(boosts.UpgradeTier(item).Root));
    }
}
