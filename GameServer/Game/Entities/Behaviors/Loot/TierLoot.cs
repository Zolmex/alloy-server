using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Components.Data;

namespace GameServer.Game.Entities.Behaviors.Loot;

// Drops a random item from the given tier
public class TierLoot : ILoot {
    private static readonly int[] _weaponSlots = [1, 2, 3, 8, 17, 24];
    private static readonly int[] _armorSlots = [6, 7, 14];
    private static readonly int[] _abilitySlots = [4, 5, 11, 12, 13, 15, 16, 18, 19, 20, 21, 22, 23, 25, 27, 28];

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

        // Untiered items have a tier of -1
        _items ??= XmlLibrary.ItemDescs.Values
            .Where(i => i.Tier == _tier && MatchesType(i.SlotType))
            .ToArray();
        if (_items.Length == 0)
            return;

        var item = _items[Random.Shared.Next(_items.Length)];
        drops.Enqueue(new Item(boosts.UpgradeTier(item).Root));
    }

    private bool MatchesType(int slotType) {
        return _itemType switch {
            ItemType.All => true,
            ItemType.Weapon => _weaponSlots.Contains(slotType),
            ItemType.Armor => _armorSlots.Contains(slotType),
            ItemType.Ability => _abilitySlots.Contains(slotType),
            _ => slotType == (int)_itemType // The other values are the same as the slot types
        };
    }
}
