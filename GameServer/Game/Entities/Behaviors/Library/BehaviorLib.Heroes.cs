using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Lich")]
    public static State Lich =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("Idle",
                new Wander(1.85f),
                new EntityWithinTransition("Summoning", radius: 10)
            ),
            new State("Summoning",
                new Spawn("Phylactery Bearer", minX: -3, maxX: 3, minY: -3, maxY: 3,
                    minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
                new Spawn("Haunted Spirit", minX: -3, maxX: 3, minY: -3, maxY: 3,
                    minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
                new Taunt("New recruits for my undead army? How delightful!"),
                new Flash(0xFFFFFF, 0.5, 4),
                new TimedTransition(3000, "Guarded")
            ),
            new State("Guarded",
                new Taunt("Time to meet your future brothers and sisters..."),
                new Prioritize(
                    new StayCloseToSpawn(2.96f, 5),
                    new Wander(1.85f)
                ),
                new Shoot(10, cooldownMS: 1500, targeted: true),
                new EntitiesNotWithinTransition(30, "Alone", "Phylactery Bearer", "Haunted Spirit")
            ),
            new State("Alone",
                new Taunt("Kneel before me! I am the master of life and death!"),
                new Flash(0xFF0000, 0.5, 4),
                new TimedTransition(2000, "Exposed")
            ),
            new State("Exposed",
                new Transform("Actual Lich")
            )
        );

    [CharacterBehavior("Actual Lich")]
    public static State ActualLich =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new Taunt("All that I touch turns to dust!||You will drown in a sea of undead!", 10000, 0.7f),
            new Prioritize(
                new StayCloseToSpawn(4.07f, 8),
                new Follow(3.51f, 5, 12, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Reproduce("Haunted Spirit", cooldownMs: 12000, maxDensity: 2, densityRadius: 12, cooldownOffsetMs: 5000),
            new Shoot(12, count: 3, shootAngle: 12, cooldownMS: 1200, targeted: true),
            new Shoot(12, projectilePropsId: 1, predictive: 0.5f, coolDownOffset: 600, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Phylactery Bearer")]
    public static State PhylacteryBearer =>
        new(
            new Prioritize(
                new Protect(4.07f, "Lich", acquireRange: 15, protectionRange: 6, reprotectRange: 4),
                new Wander(2.4f)
            ),
            new HealGroup(12, "Ghosts", 5000, 200),
            new Shoot(10, count: 3, shootAngle: 15, cooldownMS: 1500, targeted: true),
            new Shoot(10, projectilePropsId: 1, coolDownOffset: 750, cooldownMS: 3000, targeted: true)
        );

    [CharacterBehavior("Haunted Spirit")]
    public static State HauntedSpirit =>
        new(
            new Prioritize(
                new Protect(4.62f, "Lich", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.07f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(9, predictive: 0.5f, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Ent Ancient")]
    public static State EntAncient =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("Idle",
                new Wander(1.85f),
                new EntityWithinTransition("Summoning", radius: 10)
            ),
            new State("Summoning",
                new Spawn("Greater Nature Sprite", minX: -3, maxX: 3, minY: -3, maxY: 3,
                    minSpawnCount: 1, maxSpawnCount: 1, maxSpawnsPerReset: 1),
                new Spawn("Ent", minX: -3, maxX: 3, minY: -3, maxY: 3,
                    minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
                new Spawn("Ent Sapling", minX: -3, maxX: 3, minY: -3, maxY: 3,
                    minSpawnCount: 4, maxSpawnCount: 4, maxSpawnsPerReset: 1),
                new Flash(0xFFFFFF, 0.5, 4),
                new TimedTransition(3000, "Guarded")
            ),
            new State("Guarded",
                new Prioritize(
                    new StayCloseToSpawn(2.96f, 5),
                    new Wander(1.85f)
                ),
                new Shoot(10, cooldownMS: 1500, targeted: true),
                new EntitiesNotWithinTransition(30, "Alone", "Greater Nature Sprite", "Ent", "Ent Sapling")
            ),
            new State("Alone",
                new Flash(0xFF0000, 0.5, 4),
                new TimedTransition(2000, "Exposed")
            ),
            new State("Exposed",
                new Transform("Actual Ent Ancient")
            )
        );

    [CharacterBehavior("Actual Ent Ancient")]
    public static State ActualEntAncient =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new Prioritize(
                new StayCloseToSpawn(2.96f, 8),
                new Follow(2.4f, 3, 12, cooldownMS: 0),
                new Wander(1.85f)
            ),
            new State("Size 1",
                new ChangeSize(10, 100),
                new Shoot(10, count: 1, shootAngle: 12, projectilePropsId: 0, cooldownMS: 900, targeted: true),
                new TimedTransition(4000, "Size 2")
            ),
            new State("Size 2",
                new ChangeSize(10, 115),
                new Shoot(10, count: 1, shootAngle: 12, projectilePropsId: 1, cooldownMS: 960, targeted: true),
                new TimedTransition(4000, "Size 3")
            ),
            new State("Size 3",
                new ChangeSize(10, 130),
                new Shoot(10, count: 1, shootAngle: 12, projectilePropsId: 2, cooldownMS: 1020, targeted: true),
                new TimedTransition(4000, "Size 4")
            ),
            new State("Size 4",
                new ChangeSize(10, 145),
                new Shoot(10, count: 2, shootAngle: 12, projectilePropsId: 3, cooldownMS: 1080, targeted: true),
                new TimedTransition(4000, "Size 5")
            ),
            new State("Size 5",
                new ChangeSize(10, 160),
                new Shoot(10, count: 2, shootAngle: 12, projectilePropsId: 4, cooldownMS: 1140, targeted: true),
                new TimedTransition(4000, "Size 6")
            ),
            new State("Size 6",
                new ChangeSize(10, 175),
                new Shoot(10, count: 2, shootAngle: 12, projectilePropsId: 5, cooldownMS: 1200, targeted: true),
                new TimedTransition(4000, "Size 7")
            ),
            new State("Size 7",
                new ChangeSize(10, 190),
                new Shoot(10, count: 3, shootAngle: 12, projectilePropsId: 6, cooldownMS: 1260, targeted: true),
                new TimedTransition(4000, "Size 8")
            ),
            new State("Size 8",
                new ChangeSize(10, 205),
                new Shoot(10, count: 3, shootAngle: 12, projectilePropsId: 7, cooldownMS: 1320, targeted: true),
                new TimedTransition(4000, "Size 9")
            ),
            new State("Size 9",
                new ChangeSize(10, 220),
                new Shoot(10, count: 3, shootAngle: 12, projectilePropsId: 8, cooldownMS: 1380, targeted: true),
                new TimedTransition(4000, "Size 10")
            ),
            new State("Size 10",
                new ChangeSize(10, 235),
                new Shoot(10, count: 4, shootAngle: 12, projectilePropsId: 9, cooldownMS: 1440, targeted: true)
            )
        );

    [CharacterBehavior("Greater Nature Sprite")]
    public static State GreaterNatureSprite =>
        new(
            new Prioritize(
                new Protect(6.29f, "Ent Ancient", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(6.29f, 3, 10, cooldownMS: 0),
                new Wander(4.07f)
            ),
            new Shoot(10, count: 4, shootAngle: 10, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Ent")]
    public static State Ent =>
        new(
            new Prioritize(
                new Protect(2.96f, "Ent Ancient", acquireRange: 15, protectionRange: 6, reprotectRange: 3),
                new Wander(1.85f)
            ),
            new Shoot(9, count: 5, shootAngle: 15, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Ent Sapling")]
    public static State EntSapling =>
        new(
            new Prioritize(
                new Protect(4.07f, "Ent Ancient", acquireRange: 15, protectionRange: 7, reprotectRange: 3),
                new Wander(2.4f)
            ),
            new Shoot(9, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Ghost King")]
    public static State GhostKing =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("Idle",
                new Wander(1.85f),
                new EntityWithinTransition("Summoning", radius: 10)
            ),
            new State("Summoning",
                new Spawn("Small Ghost", minX: -3, maxX: 3, minY: -3, maxY: 3,
                    minSpawnCount: 3, maxSpawnCount: 3, maxSpawnsPerReset: 1),
                new Spawn("Medium Ghost", minX: -3, maxX: 3, minY: -3, maxY: 3,
                    minSpawnCount: 1, maxSpawnCount: 1, maxSpawnsPerReset: 1),
                new Spawn("Large Ghost", minX: -3, maxX: 3, minY: -3, maxY: 3,
                    minSpawnCount: 1, maxSpawnCount: 1, maxSpawnsPerReset: 1),
                new Flash(0xFFFFFF, 0.5, 4),
                new TimedTransition(3000, "Guarded")
            ),
            new State("Guarded",
                new Prioritize(
                    new StayCloseToSpawn(2.96f, 5),
                    new Wander(1.85f)
                ),
                new Shoot(10, cooldownMS: 1500, targeted: true),
                new EntitiesNotWithinTransition(30, "Alone", "Small Ghost", "Medium Ghost", "Large Ghost")
            ),
            new State("Alone",
                new Flash(0xFF0000, 0.5, 4),
                new TimedTransition(2000, "Exposed")
            ),
            new State("Exposed",
                new Transform("Actual Ghost King")
            )
        );

    [CharacterBehavior("Actual Ghost King")]
    public static State ActualGhostKing =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new State("Chasing",
                new Prioritize(
                    new StayCloseToSpawn(5.18f, 10),
                    new Follow(5.18f, 2, 12, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Shoot(5, count: 3, shootAngle: 20, cooldownMS: 800, targeted: true),
                new HpLessTransition(0.5f, "Cornered")
            ),
            new State("Cornered",
                new Flash(0xFF0000, 0.5, 4),
                new Prioritize(
                    new StayCloseToSpawn(6.29f, 10),
                    new Follow(6.29f, 1, 12, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Reproduce("Small Ghost", cooldownMs: 6000, maxDensity: 3, densityRadius: 10),
                new Shoot(5, count: 8, shootAngle: 45, cooldownMS: 800, targeted: true)
            )
        );

    [CharacterBehavior("Small Ghost")]
    public static State SmallGhost =>
        new(
            new Prioritize(
                new Protect(5.18f, "Ghost King", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(5.18f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Medium Ghost")]
    public static State MediumGhost =>
        new(
            new Prioritize(
                new Protect(4.07f, "Ghost King", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.07f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(10, count: 3, shootAngle: 12, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Large Ghost")]
    public static State LargeGhost =>
        new(
            new Prioritize(
                new Protect(2.96f, "Ghost King", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(2.96f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(10, count: 5, shootAngle: 12, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Deathmage")]
    public static State Deathmage =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new Prioritize(
                new StayCloseToSpawn(4.07f, 8),
                new Follow(3.51f, 6, 12, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new State("Idle",
                new EntityWithinTransition("Raising", radius: 12)
            ),
            new State("Raising",
                new Spawn("Skeleton Swordsman", minX: -2, maxX: 2, minY: -2, maxY: 2,
                    minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
                new Spawn("Skeleton Veteran", minX: -2, maxX: 2, minY: -2, maxY: 2,
                    minSpawnCount: 2, maxSpawnCount: 2, maxSpawnsPerReset: 1),
                new Spawn("Skeleton Mage", minX: -2, maxX: 2, minY: -2, maxY: 2,
                    minSpawnCount: 1, maxSpawnCount: 1, maxSpawnsPerReset: 1),
                new Reproduce("Skeleton", cooldownMs: 3000, maxDensity: 5, densityRadius: 10, cooldownOffsetMs: 3000),
                new Shoot(12, count: 3, shootAngle: 10, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("Skeleton")]
    public static State Skeleton =>
        new(
            new Prioritize(
                new Protect(4.07f, "Deathmage", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.07f, 5, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(7, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Skeleton Swordsman")]
    public static State SkeletonSwordsman =>
        new(
            new Prioritize(
                new Protect(5.18f, "Deathmage", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(5.18f, 1, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(3, cooldownMS: 800, targeted: true)
        );

    [CharacterBehavior("Skeleton Veteran")]
    public static State SkeletonVeteran =>
        new(
            new Prioritize(
                new Protect(4.62f, "Deathmage", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.62f, 1, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(3, cooldownMS: 800, targeted: true)
        );

    [CharacterBehavior("Skeleton Mage")]
    public static State SkeletonMage =>
        new(
            new Prioritize(
                new Protect(3.51f, "Deathmage", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(3.51f, 5, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(9, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Phoenix Lord")]
    public static State PhoenixLord =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new TransformOnDeath("Phoenix Egg"),
            new Taunt(
                "Alas, {PLAYER}, you will taste death but once!||" +
                "I have met many like you, {PLAYER}, in my thrice thousand years!||" +
                "Purge yourself, {PLAYER}, in the heat of my flames!||" +
                "The ashes of past heroes cover my plains!||" +
                "Some die and are ashes, but I am ever reborn!",
                10000, 0.7f),
            new Prioritize(
                new StayCloseToSpawn(4.62f, 10),
                new Follow(4.62f, 5, 12, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Reproduce("Birdman Chief", cooldownMs: 7000, maxDensity: 2, densityRadius: 14),
            new Reproduce("Birdman", cooldownMs: 5000, maxDensity: 4, densityRadius: 14),
            new Shoot(12, count: 3, shootAngle: 12, predictive: 0.5f, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Phoenix Egg")]
    public static State PhoenixEgg =>
        new(
            new State("Hatching",
                new Flash(0xFF8000, 0.5, 16),
                new TimedTransition(8000, "Hatched")
            ),
            new State("Hatched",
                new Transform("Phoenix Reborn")
            )
        );

    [CharacterBehavior("Phoenix Reborn")]
    public static State PhoenixReborn =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new Prioritize(
                new StayCloseToSpawn(5.18f, 10),
                new Follow(5.18f, 4, 12, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(12, count: 12, shootAngle: 30, cooldownMS: 2500),
            new Shoot(12, count: 3, shootAngle: 12, projectilePropsId: 1, predictive: 0.5f, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Birdman Chief")]
    public static State BirdmanChief =>
        new(
            new Prioritize(
                new Protect(5.18f, "Phoenix Lord", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.62f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(9, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Birdman")]
    public static State Birdman =>
        new(
            new Prioritize(
                new Protect(5.18f, "Phoenix Lord", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.62f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(7, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Red Demon")]
    public static State RedDemon =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new Taunt(
                "I will deliver your soul to Oryx, {PLAYER}!||" +
                "Oryx will not end our pain. We can only share it... with you!||" +
                "Our anguish is endless, unlike your lives!||" +
                "There can be no forgiveness!||" +
                "What do you know of suffering? I can teach you much, {PLAYER}||" +
                "Would you attempt to destroy us? I know your name, {PLAYER}!||" +
                "You cannot hurt us. You cannot help us. You will feed us.||" +
                "Your life is an affront to Oryx. You will die.",
                10000, 0.7f),
            new DropPortalOnDeath("Abyss of Demons Portal", 0.25f),
            new Prioritize(
                new StayCloseToSpawn(4.62f, 10),
                new Follow(4.62f, 5, 12, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Reproduce("Imp", cooldownMs: 4000, maxDensity: 4, densityRadius: 14),
            new Reproduce("Demon", cooldownMs: 6000, maxDensity: 3, densityRadius: 14),
            new Shoot(12, count: 5, shootAngle: 10, predictive: 0.5f, cooldownMS: 1400, targeted: true),
            new Shoot(12, projectilePropsId: 1, cooldownMS: 4000, targeted: true)
        );

    [CharacterBehavior("Imp")]
    public static State Imp =>
        new(
            new Prioritize(
                new Protect(5.18f, "Red Demon", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(5.18f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(8, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Demon")]
    public static State Demon =>
        new(
            new Prioritize(
                new Protect(5.18f, "Red Demon", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(5.18f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Oasis Giant")]
    public static State OasisGiant =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new Prioritize(
                new StayCloseToSpawn(3.51f, 8),
                new Follow(3.51f, 4, 12, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Reproduce("Oasis Ruler", cooldownMs: 6000, maxDensity: 2, densityRadius: 14),
            new Reproduce("Oasis Soldier", cooldownMs: 5000, maxDensity: 3, densityRadius: 14),
            new Reproduce("Oasis Creature", cooldownMs: 5000, maxDensity: 3, densityRadius: 14),
            new Reproduce("Oasis Monster", cooldownMs: 5000, maxDensity: 3, densityRadius: 14),
            new Shoot(12, count: 3, shootAngle: 12, predictive: 0.5f, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Oasis Ruler")]
    public static State OasisRuler =>
        new(
            new Prioritize(
                new Protect(4.07f, "Oasis Giant", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.07f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(10, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Oasis Soldier")]
    public static State OasisSoldier =>
        new(
            new Prioritize(
                new Protect(4.07f, "Oasis Giant", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.07f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(9, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Oasis Creature")]
    public static State OasisCreature =>
        new(
            new Prioritize(
                new Protect(4.07f, "Oasis Giant", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.07f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(7, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Oasis Monster")]
    public static State OasisMonster =>
        new(
            new Prioritize(
                new Protect(4.07f, "Oasis Giant", acquireRange: 15, protectionRange: 8, reprotectRange: 4),
                new Follow(4.07f, 4, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(5, cooldownMS: 800, targeted: true)
        );
}
