using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Components;

namespace GameServer.Game.Entities.Behaviors.Loot;

// How the potions that a player used change their drops
public readonly struct LootBoosts(ref PlayerProgress progress) {
    private const float DROP_CHANCE_MULT = 1.5f;
    private const int MAX_EXTRA_TIERS = 3;
    private const double EXTRA_TIER_CHANCE = 0.5; // For each one of them, stops at the first that fails

    // Only equipment. Tiers of consumables aren't better versions of the same thing
    private static readonly Lazy<Dictionary<(int SlotType, int Tier), Item[]>> _tieredItems = new(() =>
        XmlLibrary.ItemDescs.Values
            .Where(i => i.Tier >= 0 && i.SlotType != (int)ItemType.Potion)
            .GroupBy(i => (i.SlotType, i.Tier))
            .ToDictionary(i => i.Key, i => i.ToArray()));

    private readonly bool _drop = progress.LootDropBoostMs > 0;
    private readonly bool _tier = progress.LootTierBoostMs > 0;

    public bool HasDropBoost => _drop;

    public bool Roll(float dropChance) {
        return Random.Shared.NextDouble() <= dropChance * (_drop ? DROP_CHANCE_MULT : 1);
    }

    // Returns the same item if there's nothing better
    public Item UpgradeTier(Item item) {
        if (!_tier || !_tieredItems.Value.ContainsKey((item.SlotType, item.Tier)))
            return item;

        var extraTiers = 0;
        while (extraTiers < MAX_EXTRA_TIERS && Random.Shared.NextDouble() < EXTRA_TIER_CHANCE)
            extraTiers++;

        for (; extraTiers > 0; extraTiers--)
            if (_tieredItems.Value.TryGetValue((item.SlotType, item.Tier + extraTiers), out var items))
                return items[Random.Shared.Next(items.Length)];

        return item;
    }
}
