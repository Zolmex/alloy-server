using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("EH Ev Chase Fat Bees")]
    public static State EHEvChaseFatBees =>
        new(
            new Prioritize(
                new Follow(6.29f, 1.5f, 12, cooldownMS: 0),
                new Wander(1.29f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("EH Ev Chase Red Fat Bees")]
    public static State EHEvChaseRedFatBees =>
        new(
            new Prioritize(
                new Follow(5.18f, 1.5f, 12, cooldownMS: 0),
                new Wander(1.29f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("EH Ev Chase Blue Fat Bees")]
    public static State EHEvChaseBlueFatBees =>
        new(
            new Prioritize(
                new Follow(6.29f, 1.5f, 12, cooldownMS: 0),
                new Wander(1.29f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("EH Ev Fat Bees")]
    public static State EHEvFatBees =>
        new(
            new State("init",
                new Orbit(3, 2, 10, target: "EH Hive Bomb", speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("bombDead", "EH Hive Bomb", 3)
            ),
            new State("bombDead",
                new Follow(5.18f, 1, 10, cooldownMS: 0),
                new Shoot(10, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("EH Ev Red Fat Bees")]
    public static State EHEvRedFatBees =>
        new(
            new State("init",
                new Orbit(3, 2, 10, target: "EH Hive Bomb", speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("bombDead", "EH Hive Bomb", 3)
            ),
            new State("bombDead",
                new Follow(5.18f, 1, 10, cooldownMS: 0),
                new Shoot(10, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("EH Ev Blue Fat Bees")]
    public static State EHEvBlueFatBees =>
        new(
            new State("init",
                new Orbit(3, 2, 10, target: "EH Hive Bomb", speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("bombDead", "EH Hive Bomb", 3)
            ),
            new State("bombDead",
                new Follow(5.18f, 1, 10, cooldownMS: 0),
                new Shoot(10, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("EH Blue Guardian Bee")]
    public static State EHBlueGuardianBee =>
        new(
            new LootDrop(
                new ItemLoot("EH Blue Quiver", 0.003f, 0.01f),
                new ItemLoot("EH Blue Bee Armor", 0.02f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new ScaleHP(20),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(1500, "start")
            ),
            new State("start",
                new Follow(7.12f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new TossObject("EH Ev Chase Blue Fat Bees", 2, 30, cooldownMS: 25000),
                new TossObject("EH Ev Chase Blue Fat Bees", 2, 150, cooldownMS: 25000),
                new TossObject("EH Ev Chase Blue Fat Bees", 2, 270, cooldownMS: 25000),
                new EntityNotWithinTransition("oneBeeDead", "EH Red Guardian Bee", 30),
                new EntityNotWithinTransition("oneBeeDead", "EH Yellow Guardian Bee", 30),
                new HpLessTransition(0.5f, "angy")
            ),
            new State("angy",
                new Follow(7.12f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new EntityNotWithinTransition("oneBeeDead", "EH Red Guardian Bee", 30),
                new EntityNotWithinTransition("oneBeeDead", "EH Yellow Guardian Bee", 30),
                new HpLessTransition(0.1f, "decay")
            ),
            new State("oneBeeDead",
                new Orbit(3.8f, 5, 30, target: "EH Event Hive Corpse", speedVariance: 0.38f, radiusVariance: 0.38f),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new EntitiesNotWithinTransition(30, "backToCenter", "EH Yellow Guardian Bee", "EH Red Guardian Bee"),
                new HpLessTransition(0.1f, "decay")
            ),
            new State("backToCenter",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ReturnToSpawn(11.84f, 1),
                new TimedTransition(1500, "big")
            ),
            new State("big",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(300, "bigger")
            ),
            new State("bigger",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(300, "biggest")
            ),
            new State("biggest",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(300, "aggro")
            ),
            new State("aggro",
                new Follow(6.29f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, cooldownMS: 400),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, coolDownOffset: 200, cooldownMS: 400),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new HpLessTransition(0.1f, "startDecay")
            ),
            new State("startDecay",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Flash(0xF00000, 2, 4),
                new TimedTransition(1500, "decay")
            ),
            new State("decay",
                new Shoot(10, count: 18, shootAngle: 20, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Decay(100)
            )
        );

    [CharacterBehavior("EH Yellow Guardian Bee")]
    public static State EHYellowGuardianBee =>
        new(
            new LootDrop(
                new ItemLoot("EH Yellow Quiver", 0.003f, 0.01f),
                new ItemLoot("EH Yellow Bee Armor", 0.02f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new ScaleHP(20),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(1500, "start")
            ),
            new State("start",
                new Follow(6.29f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new TossObject("EH Ev Chase Fat Bees", 2, 30, cooldownMS: 25000),
                new TossObject("EH Ev Chase Fat Bees", 2, 150, cooldownMS: 25000),
                new TossObject("EH Ev Chase Fat Bees", 2, 270, cooldownMS: 25000),
                new EntityNotWithinTransition("oneBeeDead", "EH Red Guardian Bee", 30),
                new EntityNotWithinTransition("oneBeeDead", "EH Blue Guardian Bee", 30),
                new HpLessTransition(0.5f, "angy")
            ),
            new State("angy",
                new Follow(6.29f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new EntityNotWithinTransition("oneBeeDead", "EH Red Guardian Bee", 30),
                new EntityNotWithinTransition("oneBeeDead", "EH Blue Guardian Bee", 30),
                new HpLessTransition(0.1f, "decay")
            ),
            new State("oneBeeDead",
                new Orbit(4.4f, 5, 30, target: "EH Event Hive Corpse", speedVariance: 0.44f, radiusVariance: 0.44f),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new EntitiesNotWithinTransition(30, "backToCenter", "EH Blue Guardian Bee", "EH Red Guardian Bee"),
                new HpLessTransition(0.1f, "decay")
            ),
            new State("backToCenter",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ReturnToSpawn(11.84f, 1),
                new TimedTransition(1500, "big")
            ),
            new State("big",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(300, "bigger")
            ),
            new State("bigger",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(300, "biggest")
            ),
            new State("biggest",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(300, "aggro")
            ),
            new State("aggro",
                new Follow(6.29f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, cooldownMS: 400),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, coolDownOffset: 200, cooldownMS: 400),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new HpLessTransition(0.1f, "startDecay")
            ),
            new State("startDecay",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Flash(0xF00000, 2, 4),
                new TimedTransition(1500, "decay")
            ),
            new State("decay",
                new Shoot(10, count: 18, shootAngle: 20, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Decay(100)
            )
        );

    [CharacterBehavior("EH Red Guardian Bee")]
    public static State EHRedGuardianBee =>
        new(
            new LootDrop(
                new ItemLoot("EH Red Quiver", 0.003f, 0.01f),
                new ItemLoot("EH Red Bee Armor", 0.02f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new ScaleHP(20),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(1500, "start")
            ),
            new State("start",
                new Follow(7.96f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new TossObject("EH Ev Chase Red Fat Bees", 2, 30, cooldownMS: 25000),
                new TossObject("EH Ev Chase Red Fat Bees", 2, 150, cooldownMS: 25000),
                new TossObject("EH Ev Chase Red Fat Bees", 2, 270, cooldownMS: 25000),
                new EntityNotWithinTransition("oneBeeDead", "EH Blue Guardian Bee", 30),
                new EntityNotWithinTransition("oneBeeDead", "EH Yellow Guardian Bee", 30),
                new HpLessTransition(0.5f, "angy")
            ),
            new State("angy",
                new Follow(7.96f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new EntityNotWithinTransition("oneBeeDead", "EH Blue Guardian Bee", 30),
                new EntityNotWithinTransition("oneBeeDead", "EH Yellow Guardian Bee", 30),
                new HpLessTransition(0.1f, "decay")
            ),
            new State("oneBeeDead",
                new Orbit(5, 5, 30, target: "EH Event Hive Corpse", speedVariance: 0.5f, radiusVariance: 0.5f),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new EntitiesNotWithinTransition(30, "backToCenter", "EH Yellow Guardian Bee", "EH Blue Guardian Bee"),
                new HpLessTransition(0.1f, "decay")
            ),
            new State("backToCenter",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ReturnToSpawn(11.84f, 1),
                new TimedTransition(1500, "big")
            ),
            new State("big",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(500, "bigger")
            ),
            new State("bigger",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(500, "biggest")
            ),
            new State("biggest",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(25, 200),
                new HealSelf(1000, 25, true),
                new TimedTransition(500, "aggro")
            ),
            new State("aggro",
                new Follow(6.29f, 2, 12, cooldownMS: 0),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, cooldownMS: 400),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, coolDownOffset: 200, cooldownMS: 400),
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, angleOffset: 30, cooldownMS: 1500,
                    targeted: true),
                new Shoot(10, count: 3, shootAngle: 120, projectilePropsId: 3, cooldownMS: 7000),
                new HpLessTransition(0.1f, "startDecay")
            ),
            new State("startDecay",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Flash(0xF00000, 2, 4),
                new TimedTransition(1500, "decay")
            ),
            new State("decay",
                new Shoot(10, count: 18, shootAngle: 20, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Decay(100)
            )
        );

    [CharacterBehavior("EH Hive Bomb")]
    public static State EHHiveBomb =>
        new(
            new ScaleHP(10),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(1500, true, "blue", "yellow", "red")
            ),
            new State("blue",
                new TossObject("EH Ev Blue Fat Bees", 2, 0, cooldownMS: 25000),
                new TossObject("EH Ev Chase Blue Fat Bees", 2, 72, cooldownMS: 25000),
                new TossObject("EH Ev Blue Fat Bees", 2, 144, cooldownMS: 25000),
                new TossObject("EH Ev Chase Blue Fat Bees", 2, 216, cooldownMS: 25000),
                new TossObject("EH Ev Blue Fat Bees", 2, 288, cooldownMS: 25000),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 200,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 400,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 600,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 85, coolDownOffset: 800,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 5, coolDownOffset: 1000,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 15, coolDownOffset: 1200,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 25, coolDownOffset: 1400,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 35, coolDownOffset: 1600,
                    cooldownMS: 1800),
                new HpLessTransition(0.2f, "startDecay")
            ),
            new State("yellow",
                new TossObject("EH Ev Fat Bees", 2, 0, cooldownMS: 25000),
                new TossObject("EH Ev Chase Fat Bees", 2, 72, cooldownMS: 25000),
                new TossObject("EH Ev Fat Bees", 2, 144, cooldownMS: 25000),
                new TossObject("EH Ev Chase Fat Bees", 2, 216, cooldownMS: 25000),
                new TossObject("EH Ev Fat Bees", 2, 288, cooldownMS: 25000),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 45, cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 55, coolDownOffset: 200,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 65, coolDownOffset: 400,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 75, coolDownOffset: 600,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 85, coolDownOffset: 800,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 5, coolDownOffset: 1000,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 15, coolDownOffset: 1200,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 25, coolDownOffset: 1400,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 4, fixedAngle: 35, coolDownOffset: 1600,
                    cooldownMS: 1800),
                new HpLessTransition(0.2f, "startDecay")
            ),
            new State("red",
                new TossObject("EH Ev Red Fat Bees", 2, 0, cooldownMS: 25000),
                new TossObject("EH Ev Chase Red Fat Bees", 2, 72, cooldownMS: 25000),
                new TossObject("EH Ev Red Fat Bees", 2, 144, cooldownMS: 25000),
                new TossObject("EH Ev Chase Red Fat Bees", 2, 216, cooldownMS: 25000),
                new TossObject("EH Ev Red Fat Bees", 2, 288, cooldownMS: 25000),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 45, cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 55, coolDownOffset: 200,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 65, coolDownOffset: 400,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 75, coolDownOffset: 600,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 85, coolDownOffset: 800,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 5, coolDownOffset: 1000,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 15, coolDownOffset: 1200,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 25, coolDownOffset: 1400,
                    cooldownMS: 1800),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 5, fixedAngle: 35, coolDownOffset: 1600,
                    cooldownMS: 1800),
                new HpLessTransition(0.2f, "startDecay")
            ),
            new State("startDecay",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 2, cooldownMS: 1000),
                new Shoot(10, count: 24, shootAngle: 15, projectilePropsId: 1, cooldownMS: 1000),
                new Shoot(10, count: 24, shootAngle: 15, cooldownMS: 1000),
                new TimedTransition(250, "decay")
            ),
            new State("decay",
                new Decay(1)
            )
        );

    [CharacterBehavior("EH Event Hive Corpse")]
    public static State EHEventHiveCorpse =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(500, "checkBees")
            ),
            new State("checkBees",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new EntitiesNotWithinTransition(30, "enrageRed", "EH Blue Guardian Bee", "EH Yellow Guardian Bee"),
                new EntitiesNotWithinTransition(30, "enrageYellow", "EH Blue Guardian Bee", "EH Red Guardian Bee"),
                new EntitiesNotWithinTransition(30, "enrageBlue", "EH Red Guardian Bee", "EH Yellow Guardian Bee")
            ),
            new State("enrageRed",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2000, "enragedRed")
            ),
            new State("enrageYellow",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2000, "enragedYellow")
            ),
            new State("enrageBlue",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2000, "enragedBlue")
            ),
            new State("enragedRed",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Shoot(10, count: 12, shootAngle: 30, fixedAngle: 15, cooldownMS: 1400),
                new Shoot(10, count: 12, shootAngle: 30, coolDownOffset: 700, cooldownMS: 1400),
                new EntityNotWithinTransition("decay", "EH Red Guardian Bee", 20)
            ),
            new State("enragedBlue",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Shoot(10, count: 12, shootAngle: 30, projectilePropsId: 1, fixedAngle: 16, cooldownMS: 1400),
                new Shoot(10, count: 12, shootAngle: 30, projectilePropsId: 1, coolDownOffset: 700, cooldownMS: 1400),
                new EntityNotWithinTransition("decay", "EH Blue Guardian Bee", 20)
            ),
            new State("enragedYellow",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Shoot(10, count: 12, shootAngle: 30, projectilePropsId: 2, fixedAngle: 17, cooldownMS: 1400),
                new Shoot(10, count: 12, shootAngle: 30, projectilePropsId: 2, coolDownOffset: 700, cooldownMS: 1400),
                new EntityNotWithinTransition("decay", "EH Yellow Guardian Bee", 20)
            ),
            new State("decay",
                new Decay(1)
            )
        );

    [CharacterBehavior("EH Event Hive")]
    public static State EHEventHive =>
        new(
            new ScaleHP(20),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(1000, "invincBlue")
            ),
            new State("invincBlue",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new AOE(3.5f, 100, 1250, 5, color: 0x0000FF, damageColor: 0x0000FF),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 5, fixedAngle: -15, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 5, fixedAngle: 75, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 5, fixedAngle: 165, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 5, fixedAngle: 255, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 1, fixedAngle: -14, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 1, fixedAngle: 76, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 1, fixedAngle: 166, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 1, fixedAngle: 256, cooldownMS: 3500),
                new EntityNotWithinTransition("startBlue", "EH Hive Bomb", 20),
                new TimedTransition(3500, "invincRed")
            ),
            new State("invincRed",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new AOE(3.5f, 100, 1250, 5, color: 0xFF7800, damageColor: 0xFF7800),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 4, fixedAngle: -15, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 4, fixedAngle: 75, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 4, fixedAngle: 165, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 4, fixedAngle: 255, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, fixedAngle: -14, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, fixedAngle: 76, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, fixedAngle: 166, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, fixedAngle: 256, cooldownMS: 3500),
                new EntityNotWithinTransition("startBlue", "EH Hive Bomb", 20),
                new TimedTransition(3500, "invincYellow")
            ),
            new State("invincYellow",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new AOE(3.5f, 100, 1250, 5, color: 0xFFFF00, damageColor: 0xFFFF00),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 3, fixedAngle: -15, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 3, fixedAngle: 75, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 3, fixedAngle: 165, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 3, fixedAngle: 255, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 2, fixedAngle: -14, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 2, fixedAngle: 76, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 2, fixedAngle: 166, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 2, fixedAngle: 256, cooldownMS: 3500),
                new EntityNotWithinTransition("startBlue", "EH Hive Bomb", 20),
                new TimedTransition(3500, "invincBlue")
            ),
            new State("startBlue",
                new AOE(3.5f, 100, 1250, 5, color: 0x0000FF, damageColor: 0x0000FF),
                new AOE(1.5f, 80, 2000, 8, targetType: BehaviorScript.TargetType.FixedAngle),
                new AOE(1.5f, 80, 2000, 8, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 120),
                new AOE(1.5f, 80, 2000, 8, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 240),
                new Shoot(10, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, projectilePropsId: 1, fixedAngle: -17.5f, coolDownOffset: 200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, projectilePropsId: 1, fixedAngle: 102.5f, coolDownOffset: 200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, projectilePropsId: 1, fixedAngle: 222.5f, coolDownOffset: 200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, projectilePropsId: 1, fixedAngle: -30, coolDownOffset: 400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, projectilePropsId: 1, fixedAngle: 90, coolDownOffset: 400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, projectilePropsId: 1, fixedAngle: 210, coolDownOffset: 400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, projectilePropsId: 1, fixedAngle: -42.5f, coolDownOffset: 600,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, projectilePropsId: 1, fixedAngle: 77.5f, coolDownOffset: 600,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, projectilePropsId: 1, fixedAngle: 197.5f, coolDownOffset: 600,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, projectilePropsId: 1, fixedAngle: -55, coolDownOffset: 800,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, projectilePropsId: 1, fixedAngle: 65, coolDownOffset: 800,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, projectilePropsId: 1, fixedAngle: 185, coolDownOffset: 800,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, projectilePropsId: 1, fixedAngle: -67.5f, coolDownOffset: 1000,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, projectilePropsId: 1, fixedAngle: 52.5f, coolDownOffset: 1000,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, projectilePropsId: 1, fixedAngle: 172.5f, coolDownOffset: 1000,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, projectilePropsId: 1, fixedAngle: -80, coolDownOffset: 1200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, projectilePropsId: 1, fixedAngle: 40, coolDownOffset: 1200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, projectilePropsId: 1, fixedAngle: 160, coolDownOffset: 1200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, projectilePropsId: 1, fixedAngle: -97.5f, coolDownOffset: 1400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, projectilePropsId: 1, fixedAngle: 22.5f, coolDownOffset: 1400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, projectilePropsId: 1, fixedAngle: 142.5f, coolDownOffset: 1400,
                    cooldownMS: 3500),
                new TimedTransition(3250, "blueBuffer")
            ),
            new State("blueBuffer",
                new HpLessTransition(0.75f, "kaboomBlue"),
                new TimedTransition(250, "startRed")
            ),
            new State("startRed",
                new AOE(3.5f, 100, 1250, 5, color: 0xFF7800, damageColor: 0xFF7800),
                new AOE(1.5f, 80, 1500, 8, targetType: BehaviorScript.TargetType.FixedAngle),
                new AOE(1.5f, 80, 1500, 8, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 120),
                new AOE(1.5f, 80, 1500, 8, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 240),
                new Shoot(10, count: 3, shootAngle: 120, fixedAngle: 60, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, fixedAngle: 42.5f, coolDownOffset: 200, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, fixedAngle: 162.5f, coolDownOffset: 200, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, fixedAngle: 282.5f, coolDownOffset: 200, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, fixedAngle: 30, coolDownOffset: 400, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, fixedAngle: 150, coolDownOffset: 400, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, fixedAngle: 270, coolDownOffset: 400, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, fixedAngle: 17.5f, coolDownOffset: 600, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, fixedAngle: 137.5f, coolDownOffset: 600, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, fixedAngle: 257.5f, coolDownOffset: 600, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, fixedAngle: 5, coolDownOffset: 800, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, fixedAngle: 125, coolDownOffset: 800, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, fixedAngle: 245, coolDownOffset: 800, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, fixedAngle: -7.5f, coolDownOffset: 1000, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, fixedAngle: 112.5f, coolDownOffset: 1000, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, fixedAngle: 232.5f, coolDownOffset: 1000, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, fixedAngle: -20, coolDownOffset: 1200, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, fixedAngle: 100, coolDownOffset: 1200, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, fixedAngle: 220, coolDownOffset: 1200, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, fixedAngle: -37.5f, coolDownOffset: 1400, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, fixedAngle: 82.5f, coolDownOffset: 1400, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, fixedAngle: 202.5f, coolDownOffset: 1400, cooldownMS: 3500),
                new TimedTransition(3250, "redBuffer")
            ),
            new State("redBuffer",
                new HpLessTransition(0.75f, "kaboomRed"),
                new TimedTransition(250, "startYellow")
            ),
            new State("startYellow",
                new AOE(3.5f, 100, 1250, 5, color: 0xFFFF00, damageColor: 0xFFFF00),
                new AOE(1.5f, 80, 1500, 8, targetType: BehaviorScript.TargetType.FixedAngle),
                new AOE(1.5f, 80, 1500, 8, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 120),
                new AOE(1.5f, 80, 1500, 8, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 240),
                new Shoot(10, count: 3, shootAngle: 120, projectilePropsId: 2, cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, projectilePropsId: 2, fixedAngle: -17.5f, coolDownOffset: 200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, projectilePropsId: 2, fixedAngle: 102.5f, coolDownOffset: 200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 35, projectilePropsId: 2, fixedAngle: 222.5f, coolDownOffset: 200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, projectilePropsId: 2, fixedAngle: -30, coolDownOffset: 400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, projectilePropsId: 2, fixedAngle: 90, coolDownOffset: 400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 60, projectilePropsId: 2, fixedAngle: 210, coolDownOffset: 400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, projectilePropsId: 2, fixedAngle: -42.5f, coolDownOffset: 600,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, projectilePropsId: 2, fixedAngle: 77.5f, coolDownOffset: 600,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 85, projectilePropsId: 2, fixedAngle: 197.5f, coolDownOffset: 600,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, projectilePropsId: 2, fixedAngle: -55, coolDownOffset: 800,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, projectilePropsId: 2, fixedAngle: 65, coolDownOffset: 800,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 110, projectilePropsId: 2, fixedAngle: 185, coolDownOffset: 800,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, projectilePropsId: 2, fixedAngle: -67.5f, coolDownOffset: 1000,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, projectilePropsId: 2, fixedAngle: 52.5f, coolDownOffset: 1000,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 135, projectilePropsId: 2, fixedAngle: 172.5f, coolDownOffset: 1000,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, projectilePropsId: 2, fixedAngle: -80, coolDownOffset: 1200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, projectilePropsId: 2, fixedAngle: 40, coolDownOffset: 1200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 160, projectilePropsId: 2, fixedAngle: 160, coolDownOffset: 1200,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, projectilePropsId: 2, fixedAngle: -97.5f, coolDownOffset: 1400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, projectilePropsId: 2, fixedAngle: 22.5f, coolDownOffset: 1400,
                    cooldownMS: 3500),
                new Shoot(10, count: 2, shootAngle: 195, projectilePropsId: 2, fixedAngle: 142.5f, coolDownOffset: 1400,
                    cooldownMS: 3500),
                new TimedTransition(3250, "yellowBuffer")
            ),
            new State("yellowBuffer",
                new HpLessTransition(0.75f, "kaboomYellow"),
                new TimedTransition(250, "startBlue")
            ),
            new State("kaboomBlue",
                new AOE(3.5f, 100, 1000, 5, color: 0x0000FF, damageColor: 0x0000FF),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 5, fixedAngle: -15, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 5, fixedAngle: 75, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 5, fixedAngle: 165, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 5, fixedAngle: 255, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 1, fixedAngle: -14, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 1, fixedAngle: 76, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 1, fixedAngle: 166, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 1, fixedAngle: 256, cooldownMS: 3500),
                new HpLessTransition(0.5f, "skipToBees"),
                new TimedTransition(3500, "kaboomRed")
            ),
            new State("kaboomRed",
                new AOE(3.5f, 100, 1250, 5, color: 0xFF7800, damageColor: 0xFF7800),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 4, fixedAngle: -15, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 4, fixedAngle: 75, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 4, fixedAngle: 165, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 4, fixedAngle: 255, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, fixedAngle: -14, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, fixedAngle: 76, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, fixedAngle: 166, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, fixedAngle: 256, cooldownMS: 3500),
                new HpLessTransition(0.5f, "skipToBees"),
                new TimedTransition(3500, "kaboomYellow")
            ),
            new State("kaboomYellow",
                new AOE(3.5f, 100, 1250, 5, color: 0xFFFF00, damageColor: 0xFFFF00),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 3, fixedAngle: -15, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 3, fixedAngle: 75, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 3, fixedAngle: 165, cooldownMS: 3500),
                new Shoot(10, count: 6, shootAngle: 6, projectilePropsId: 3, fixedAngle: 255, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 2, fixedAngle: -14, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 2, fixedAngle: 76, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 2, fixedAngle: 166, cooldownMS: 3500),
                new Shoot(10, count: 5, shootAngle: 7, projectilePropsId: 2, fixedAngle: 256, cooldownMS: 3500),
                new HpLessTransition(0.5f, "skipToBees"),
                new TimedTransition(3500, "kaboomBlue")
            ),
            new State("skipToBees",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Flash(0x00FF00, 0.5, 3),
                new TimedTransition(2000, "spawnBees")
            ),
            new State("spawnBees",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TossObject("EH Blue Guardian Bee", 2, 0, cooldownMS: 25000),
                new TossObject("EH Yellow Guardian Bee", 2, 120, cooldownMS: 25000),
                new TossObject("EH Red Guardian Bee", 2, 240, cooldownMS: 25000),
                new TimedTransition(1500, "idle")
            ),
            new State("idle",
                new Transform("EH Event Hive Corpse"),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            )
        );
}
