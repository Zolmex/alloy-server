using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Components.Data;

namespace GameServer.Game.Entities.Behaviors.Loot;

// Drops that are shared by many enemies
public static class LootTemplates {
    public static ILoot MountainDrop(float threshold) {
        return new LootGroup(
            new TierLoot(6, ItemType.Weapon, 0.1f, threshold),
            new TierLoot(7, ItemType.Weapon, 0.06f, threshold),
            new TierLoot(8, ItemType.Weapon, 0.04f, threshold),
            new TierLoot(6, ItemType.Armor, 0.1f, threshold),
            new TierLoot(7, ItemType.Armor, 0.06f, threshold),
            new TierLoot(8, ItemType.Armor, 0.04f, threshold),
            new TierLoot(9, ItemType.Armor, 0.04f, threshold),
            new TierLoot(2, ItemType.Ability, 0.06f, threshold),
            new TierLoot(3, ItemType.Ability, 0.04f, threshold),
            new TierLoot(4, ItemType.Ability, 0.04f, threshold),
            new TierLoot(3, ItemType.Ring, 0.06f, threshold),
            new TierLoot(4, ItemType.Ring, 0.04f, threshold)
        );
    }

    public static ILoot HeroDrop(float threshold) { // Quest enemies of the realm that aren't events of their own
        return new LootGroup(
            new TierLoot(5, ItemType.Weapon, 0.2f, threshold),
            new TierLoot(6, ItemType.Weapon, 0.15f, threshold),
            new TierLoot(7, ItemType.Weapon, 0.08f, threshold),
            new TierLoot(8, ItemType.Weapon, 0.04f, threshold),
            new TierLoot(5, ItemType.Armor, 0.2f, threshold),
            new TierLoot(6, ItemType.Armor, 0.15f, threshold),
            new TierLoot(7, ItemType.Armor, 0.08f, threshold),
            new TierLoot(8, ItemType.Armor, 0.04f, threshold),
            new TierLoot(2, ItemType.Ability, 0.15f, threshold),
            new TierLoot(3, ItemType.Ability, 0.08f, threshold),
            new TierLoot(2, ItemType.Ring, 0.15f, threshold),
            new TierLoot(3, ItemType.Ring, 0.08f, threshold)
        );
    }

    public static ILoot BasicDrop(float threshold) {
        return new LootGroup(
            new TierLoot(10, ItemType.Weapon, 0.07f, threshold),
            new TierLoot(11, ItemType.Weapon, 0.07f, threshold),
            new TierLoot(4, ItemType.Ability, 0.07f, threshold),
            new TierLoot(5, ItemType.Ability, 0.07f, threshold),
            new TierLoot(11, ItemType.Armor, 0.07f, threshold),
            new TierLoot(12, ItemType.Armor, 0.07f, threshold),
            new TierLoot(4, ItemType.Ring, 0.07f, threshold),
            new TierLoot(5, ItemType.Ring, 0.07f, threshold)
        );
    }

    public static ILoot StrongerDrop(float threshold) {
        return new LootGroup(
            new TierLoot(11, ItemType.Weapon, 0.1f, threshold),
            new TierLoot(12, ItemType.Weapon, 0.05f, threshold),
            new TierLoot(5, ItemType.Ability, 0.1f, threshold),
            new TierLoot(6, ItemType.Ability, 0.05f, threshold),
            new TierLoot(12, ItemType.Armor, 0.1f, threshold),
            new TierLoot(13, ItemType.Armor, 0.05f, threshold),
            new TierLoot(5, ItemType.Ring, 0.1f, threshold),
            new TierLoot(6, ItemType.Ring, 0.05f, threshold)
        );
    }

    public static ILoot BasicPots(float threshold) {
        return new LootGroup(
            new ItemLoot("Potion of Defense", 0.16f, threshold),
            new ItemLoot("Potion of Attack", 0.16f, threshold),
            new ItemLoot("Potion of Speed", 0.16f, threshold),
            new ItemLoot("Potion of Vitality", 0.16f, threshold),
            new ItemLoot("Potion of Wisdom", 0.16f, threshold),
            new ItemLoot("Potion of Dexterity", 0.16f, threshold)
        );
    }

    public static ILoot PentaractPots(float threshold) {
        return new LootGroup(
            new ItemLoot("Potion of Defense", 0.08f, threshold),
            new ItemLoot("Potion of Attack", 0.08f, threshold),
            new ItemLoot("Potion of Speed", 0.08f, threshold),
            new ItemLoot("Potion of Vitality", 0.08f, threshold),
            new ItemLoot("Potion of Wisdom", 0.08f, threshold),
            new ItemLoot("Potion of Dexterity", 0.08f, threshold)
        );
    }

    private class LootGroup(params ILoot[] loots) : ILoot {
        public void Populate(ref EntityView host, ref Queue<Item> drops, ref DamageRecord record, LootBoosts boosts) {
            foreach (var loot in loots)
                loot.Populate(ref host, ref drops, ref record, boosts);
        }
    }
}
