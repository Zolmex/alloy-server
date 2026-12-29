using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Mama Megamoth")]
    public static State MamaMegamoth =>
        new(
            new DropPortalOnDeath("Realm Portal"),
            new LootDrop(
                new ItemLoot("Forest Maze Key", 0.01f, 0.03f)
            ),
            new State("Idle",
                new Prioritize(
                    new Charge(17.39f, 10, 2000),
                    new Wander(6.29f)
                ),
                new Spawn("Mini Megamoth", maxSpawnsPerReset: 5, minSpawnCount: 5, maxSpawnCount: 5),
                new Reproduce("Mini Megamoth", cooldownMs: 4000, maxDensity: 4, densityRadius: 10,
                    cooldownOffsetMs: 4000),
                new Shoot(10, cooldownMS: 200, targeted: true)
            )
        );

    [CharacterBehavior("Mini Megamoth")]
    public static State MiniMegamoth =>
        new(
            new State("Check",
                new EntityWithinTransition("Protect", "Mama Megamoth", 100),
                new EntityNotWithinTransition("Alone", "Mama Megamoth", 100)
            ),
            new State("Protect",
                new Prioritize(
                    new Protect(6.29f, "Mama Megamoth", acquireRange: 100, protectionRange: 3, reprotectRange: 1),
                    new Wander(6.29f)
                ),
                new TimedTransition(5000, "Shoot")
            ),
            new State("Shoot",
                new Shoot(8, cooldownMS: 200, targeted: true),
                new TimedTransition(3000, "Protect")
            ),
            new State("Alone",
                new Wander(6.29f),
                new Shoot(10, predictive: 1, cooldownMS: 1000, targeted: true),
                new TimedTransition(5000, "Shoot Alone")
            ),
            new State("Shoot Alone",
                new Shoot(8, cooldownMS: 200, targeted: true),
                new TimedTransition(3000, "Alone")
            )
        );

    [CharacterBehavior("Armored Squirrel")]
    public static State ArmoredSquirrel =>
        new(
            new Prioritize(
                new Follow(11.84f, 1, 6, cooldownMS: 0),
                new Wander(6.29f)
            ),
            new Shoot(7, count: 2, shootAngle: 15, predictive: 1, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Ultimate Squirrel")]
    public static State UltimateSquirrel =>
        new(
            new Prioritize(
                new Follow(11.84f, 1, 6, cooldownMS: 0),
                new Wander(6.29f)
            ),
            new Shoot(7, count: 3, shootAngle: 20, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Forest Goblin")]
    public static State ForestGoblin =>
        new(
            new Prioritize(
                new Follow(6.29f, 3, 10, cooldownMS: 0),
                new Wander(11.84f)
            ),
            new Shoot(4, cooldownMS: 500, targeted: true)
        );

    [CharacterBehavior("Forest Goblin Mage")]
    public static State ForestGoblinMage =>
        new(
            new Wander(6.29f),
            new Shoot(10, count: 2, shootAngle: 2, predictive: 1, cooldownMS: 500, targeted: true)
        );
}
