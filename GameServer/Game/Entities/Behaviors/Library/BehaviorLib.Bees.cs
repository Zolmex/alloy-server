using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Warrior Bee")]
    public static State WarriorBee =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Magic Potion", 0.1f),
                new TierLoot(4, ItemType.Weapon, 0.1f),
                new TierLoot(4, ItemType.Armor, 0.1f),
                new TierLoot(2, ItemType.Ability, 0.05f)
            ),
            new Prioritize(
                new StayCloseToSpawn(4.62f, 10),
                new Follow(4.62f, 3, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Spawn("Scout Bee", minX: -2, maxX: 2, minY: -2, maxY: 2,
                minSpawnCount: 3, maxSpawnCount: 3, maxSpawnsPerReset: 1),
            new Spawn("Fighter Bee", minX: -2, maxX: 2, minY: -2, maxY: 2,
                minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
            new Shoot(9, count: 3, shootAngle: 15, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Scout Bee")]
    public static State ScoutBee =>
        new(
            new Prioritize(
                new Protect(6.29f, "Warrior Bee", acquireRange: 12, protectionRange: 6, reprotectRange: 3),
                new Follow(6.29f, 5, 8, cooldownMS: 0),
                new Wander(3.51f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Fighter Bee")]
    public static State FighterBee =>
        new(
            new Prioritize(
                new Protect(5.18f, "Warrior Bee", acquireRange: 12, protectionRange: 6, reprotectRange: 3),
                new Follow(5.18f, 2, 8, cooldownMS: 0),
                new Wander(3.51f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );
}
