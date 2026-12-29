using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Hunter Centaur")]
    public static State HunterCentaur =>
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
                new StayCloseToSpawn(5.18f, 9),
                new Follow(5.18f, 7, 12, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Spawn("Realm Manticore", minX: -3, maxX: 3, minY: -3, maxY: 3,
                minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
            new Shoot(12, predictive: 0.8f, cooldownMS: 1500, targeted: true),
            new Shoot(4, count: 6, shootAngle: 60, projectilePropsId: 1, cooldownMS: 2500)
        );

    [CharacterBehavior("Realm Manticore")]
    public static State RealmManticore =>
        new(
            new Prioritize(
                new Protect(5.18f, "Hunter Centaur", acquireRange: 14, protectionRange: 8, reprotectRange: 4),
                new Follow(5.18f, 3, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(10, count: 3, shootAngle: 15, cooldownMS: 1500, targeted: true)
        );
}
