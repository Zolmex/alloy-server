using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Dark Elf Queen")]
    public static State DarkElfQueen =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Magic Potion", 0.1f),
                new TierLoot(6, ItemType.Weapon, 0.1f),
                new TierLoot(6, ItemType.Armor, 0.1f),
                new TierLoot(3, ItemType.Ability, 0.05f),
                new TierLoot(3, ItemType.Ring, 0.05f)
            ),
            new Prioritize(
                new StayCloseToSpawn(4.07f, 8),
                new Follow(3.51f, 6, 11, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Spawn("Dark Elf Royal Guard", minX: -2, maxX: 2, minY: -2, maxY: 2,
                minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
            new Spawn("Dark Elf Scout", minX: -3, maxX: 3, minY: -3, maxY: 3,
                minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
            new Spawn("Dark Elf Swordsman", minX: -3, maxX: 3, minY: -3, maxY: 3,
                minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
            new Spawn("Dark Elf Cleric", minX: -2, maxX: 2, minY: -2, maxY: 2, maxSpawnsPerReset: 1),
            new Shoot(11, count: 3, shootAngle: 15, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Dark Elf Scout")]
    public static State DarkElfScout =>
        new(
            new Prioritize(
                new Protect(5.18f, "Dark Elf Queen", acquireRange: 14, protectionRange: 8, reprotectRange: 3),
                new Follow(5.18f, 7, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(11, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Dark Elf Swordsman")]
    public static State DarkElfSwordsman =>
        new(
            new Prioritize(
                new Protect(5.74f, "Dark Elf Queen", acquireRange: 14, protectionRange: 8, reprotectRange: 3),
                new Follow(5.74f, 1, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(6, cooldownMS: 800, targeted: true)
        );

    [CharacterBehavior("Dark Elf Cleric")]
    public static State DarkElfCleric =>
        new(
            new Prioritize(
                new Protect(4.07f, "Dark Elf Queen", acquireRange: 14, protectionRange: 4, reprotectRange: 3),
                new Follow(4.07f, 6, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new HealGroup(8, "Dark Elves", 4000, 60),
            new Shoot(10, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Dark Elf Royal Guard")]
    public static State DarkElfRoyalGuard =>
        new(
            new Prioritize(
                new Protect(4.62f, "Dark Elf Queen", acquireRange: 14, protectionRange: 4, reprotectRange: 3),
                new Follow(4.62f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );
}
