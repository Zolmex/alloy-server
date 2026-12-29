using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Dragon Head")]
    public static State DragonHead =>
        new(
            new LootDrop(
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f),
                new ItemLoot("Ray Katana", 0.01f, 0.01f)
            ),
            new Reproduce("Rock Dragon Bat", cooldownMs: 10000, maxDensity: 5, densityRadius: 5,
                cooldownOffsetMs: 10000),
            new DropPortalOnDeath("Lair of Draconis Portal"),
            new State("default",
                new EntityWithinTransition("spawnbody", radius: 10)
            ),
            new State("spawnbody",
                new ChangeSize(60, 120),
                new SetAltTexture(0),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Spawn("Body Segment A", maxSpawnsPerReset: 1),
                new Spawn("Body Segment B", maxSpawnsPerReset: 1),
                new Spawn("Body Segment C", maxSpawnsPerReset: 1),
                new Spawn("Body Segment D", maxSpawnsPerReset: 1),
                new Spawn("Body Segment E", maxSpawnsPerReset: 1),
                new Spawn("Body Segment F", maxSpawnsPerReset: 1),
                new Spawn("Body Segment G", maxSpawnsPerReset: 1),
                new Spawn("Body Segment H", maxSpawnsPerReset: 1),
                new Spawn("Body Segment I", maxSpawnsPerReset: 1),
                new Spawn("Body Segment Tail", maxSpawnsPerReset: 1),
                new TimedTransition(400, "weirdmovement")
            ),
            new State("weirdmovement",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new StayAbove(11.84f, 265),
                new TimedSequence(
                    (1000, new ReturnToSpawn(4.07f, 1)),
                    (5000, new Wander(1.85f)),
                    (5000, new Swirl(7.68f, 8, 10, false)),
                    (700, new Prioritize(
                        new StayCloseToSpawn(3.51f, 3),
                        new Follow(5.74f, 1, 11, cooldownMS: 0)
                    ))
                ),
                new Shoot(4, count: 8, shootAngle: 8, projectilePropsId: 1, cooldownMS: 1250, targeted: true),
                new EntitiesNotWithinTransition(9999, "vulnerable", "Body Segment A", "Body Segment B",
                    "Body Segment C", "Body Segment D", "Body Segment E", "Body Segment F", "Body Segment G",
                    "Body Segment H", "Body Segment I")
            ),
            new State("vulnerable",
                new ChangeSize(60, 165),
                new SetAltTexture(1),
                new RemoveEntity(9999, "Body Segment Tail"),
                new TimedSequence(
                    (1250, new ReturnToSpawn(4.07f, 1)),
                    (1000, new BackAndForth(6.07f, 5)),
                    (2700, new Prioritize(
                        new StayCloseToSpawn(6.01f, 8),
                        new Follow(6.85f, 1, 11, cooldownMS: 0)
                    ))
                ),
                new Shoot(8, count: 6, shootAngle: 60, projectilePropsId: 3, cooldownMS: 3000, targeted: true),
                new Shoot(10, projectilePropsId: 2, cooldownMS: 4123, targeted: true),
                new TimedTransition(11000, "spawnbody")
            )
        );

    [CharacterBehavior("Body Segment Bomb")]
    public static State BodySegmentBomb =>
        new(
            new State("BoutToBlow",
                new TimedTransition(1620, "bom")
            ),
            new State("bom",
                new Shoot(8.4f, count: 13, shootAngle: 27.6923f, cooldownMS: 1000, targeted: true),
                new Suicide()
            )
        );

    [CharacterBehavior("Body Segment A")]
    public static State BodySegmentA =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment B")]
    public static State BodySegmentB =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Body Segment A", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment A")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment C")]
    public static State BodySegmentC =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Body Segment B", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment B")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment D")]
    public static State BodySegmentD =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Body Segment C", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment C")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment E")]
    public static State BodySegmentE =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Body Segment D", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment D")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment F")]
    public static State BodySegmentF =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Body Segment E", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment E")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment G")]
    public static State BodySegmentG =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Body Segment E", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment F")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment H")]
    public static State BodySegmentH =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Body Segment G", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment G")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment I")]
    public static State BodySegmentI =>
        new(
            new TransformOnDeath("Body Segment Bomb"),
            new State("go",
                new Protect(6.12f, "Body Segment H", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment H")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Body Segment Tail")]
    public static State BodySegmentTail =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("go",
                new Protect(6.12f, "Body Segment I", protectionRange: 1),
                new EntitiesNotWithinTransition(9999, "2plan", "Body Segment I")
            ),
            new State("2plan",
                new Protect(6.12f, "Dragon Head", protectionRange: 1)
            )
        );

    [CharacterBehavior("Rock Dragon Bat")]
    public static State RockDragonBat =>
        new(
            new State("BoutToBlow",
                new Prioritize(
                    new Follow(3.51f, 1, 8, cooldownMS: 0),
                    new Wander(1.85f)
                ),
                new Shoot(7, count: 3, shootAngle: 8, projectilePropsId: 3, cooldownMS: 1300, targeted: true),
                new HpLessTransition(0.11f, "bom"),
                new TimedTransition(5500, "bom")
            ),
            new State("bom",
                new Shoot(8.4f, count: 7, shootAngle: 51.4286f, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Suicide()
            )
        );
}
