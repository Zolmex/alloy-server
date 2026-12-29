using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("CR Royal Cnidarian")]
    public static State CRRoyalCnidarian =>
        new(
            new LootDrop(
                new ItemLoot("Bottled Medusozoan", 0.03f, 0.01f),
                new ItemLoot("Cnidaria Rod", 0.06f, 0.01f),
                new ItemLoot("Large Blue Wave Cloth", 0.5f, 0.01f),
                new ItemLoot("Small Blue Wave Cloth", 0.5f, 0.01f),
                new ItemLoot("Yellow Clothing Dye", 0.5f, 0.01f),
                new ItemLoot("Yellow Accessory Dye", 0.5f, 0.01f),
                new ItemLoot("Potion of Mana", 1, 0.01f),
                new ItemLoot("Potion of Wisdom", 1, 0.01f),
                new ItemLoot("Potion of Vitality", 0.08f, 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new State("Invunerable",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new TimedTransition(400, "PreIdle1")
            ),
            new State("PreIdle1",
                new SetAltTexture(0),
                new TimedTransition(400, "PreIdle2")
            ),
            new State("PreIdle2",
                new SetAltTexture(1),
                new TimedTransition(400, "PreIdle3")
            ),
            new State("PreIdle3",
                new SetAltTexture(2),
                new TimedTransition(400, "PreIdle4")
            ),
            new State("PreIdle4",
                new SetAltTexture(3),
                new TimedTransition(400, "PreIdle5")
            ),
            new State("PreIdle5",
                new SetAltTexture(4),
                new TimedTransition(400, "PreIdle6")
            ),
            new State("PreIdle6",
                new SetAltTexture(0),
                new TimedTransition(400, "PreIdle7")
            ),
            new State("PreIdle7",
                new SetAltTexture(1),
                new TimedTransition(400, "PreIdle8")
            ),
            new State("PreIdle8",
                new SetAltTexture(2),
                new TimedTransition(400, "PreIdle9")
            ),
            new State("PreIdle9",
                new SetAltTexture(3),
                new TimedTransition(400, "PreIdle10")
            ),
            new State("PreIdle10",
                new SetAltTexture(4),
                new TimedTransition(400, "Idle1")
            ),
            new State("Idle1",
                new SetAltTexture(0),
                new TimedTransition(400, "Idle2")
            ),
            new State("Idle2",
                new SetAltTexture(1),
                new TimedTransition(400, "Idle3")
            ),
            new State("Idle3",
                new SetAltTexture(2),
                new TimedTransition(400, "Idle4")
            ),
            new State("Idle4",
                new SetAltTexture(3),
                new TimedTransition(400, "Idle5")
            ),
            new State("Idle5",
                new SetAltTexture(4),
                new TimedTransition(400, "Idle6")
            ),
            new State("Idle6",
                new SetAltTexture(0),
                new TimedTransition(400, "Idle7")
            ),
            new State("Idle7",
                new SetAltTexture(1),
                new TimedTransition(400, "Idle8")
            ),
            new State("Idle8",
                new SetAltTexture(2),
                new TimedTransition(400, "Idle9")
            ),
            new State("Idle9",
                new SetAltTexture(3),
                new TimedTransition(400, "Idle10")
            ),
            new State("Idle10",
                new SetAltTexture(4),
                new TimedTransition(400, "FlashIdle1")
            ),
            new State("FlashIdle1",
                new SetAltTexture(0),
                new Flash(0xFF4F4F, 0.5, 1),
                new TimedTransition(500, "FlashIdle2")
            ),
            new State("FlashIdle2",
                new SetAltTexture(1),
                new Flash(0xFF4F4F, 0.5, 1),
                new TimedTransition(500, "FlashIdle3")
            ),
            new State("FlashIdle3",
                new SetAltTexture(2),
                new Flash(0xFF4F4F, 0.5, 1),
                new TimedTransition(500, "FlashIdle4")
            ),
            new State("FlashIdle4",
                new SetAltTexture(3),
                new Flash(0xFF4F4F, 0.5, 1),
                new TimedTransition(500, "FlashIdle5")
            ),
            new State("FlashIdle5",
                new SetAltTexture(4),
                new Flash(0xFF4F4F, 0.5, 1),
                new TimedTransition(500, "First Phase")
            ),
            new State("First Phase",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(0),
                new Shoot(8, projectilePropsId: 1, cooldownMS: 250, targeted: true),
                new Spawn("CR Gold Cnidarian", maxSpawnsPerReset: 1),
                new Spawn("CR Blue Cnidarian", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("CR Green Cnidarian", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("CR Pink Cnidarian", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new EntityNotWithinTransition("Second Phase", "CR Gold Cnidarian", 50),
                new TimedTransition(500, "First Phase2")
            ),
            new State("First Phase2",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(1),
                new EntityNotWithinTransition("Second Phase", "CR Gold Cnidarian", 50),
                new TimedTransition(500, "First Phase3")
            ),
            new State("First Phase3",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(2),
                new EntityNotWithinTransition("Second Phase", "CR Gold Cnidarian", 50),
                new Shoot(8, projectilePropsId: 1, cooldownMS: 250, targeted: true),
                new TimedTransition(500, "First Phase4")
            ),
            new State("First Phase4",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(3),
                new EntityNotWithinTransition("Second Phase", "CR Gold Cnidarian", 50),
                new TimedTransition(500, "First Phase5")
            ),
            new State("First Phase5",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(4),
                new EntityNotWithinTransition("Second Phase", "CR Gold Cnidarian", 50),
                new Shoot(8, projectilePropsId: 1, cooldownMS: 250, targeted: true),
                new TimedTransition(500, "First Phase6")
            ),
            new State("First Phase6",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(0),
                new EntityNotWithinTransition("Second Phase", "CR Gold Cnidarian", 50),
                new TimedTransition(500, "First Phase2")
            ),
            new State("Second Phase",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, cooldownMS: 1000),
                new Shoot(12, count: 3, shootAngle: 10, projectilePropsId: 3, cooldownMS: 1000, targeted: true),
                new TimedTransition(4100, "First Phase"),
                new HpLessTransition(0.85f, "Third Phase")
            ),
            new State("Third Phase",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(0),
                new Shoot(8, projectilePropsId: 1, cooldownMS: 250, targeted: true),
                new EntityNotWithinTransition("Third Phase Return", "CR Gold Cnidarian", 50)
            ),
            new State("Third Phase Return",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new Order(20, "CR Blue Cnidarian", "Return Home", repeat: true),
                new Order(20, "CR Green Cnidarian", "Return Home", repeat: true),
                new Order(20, "CR Pink Cnidarian", "Return Home", repeat: true),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, cooldownMS: 1000),
                new Shoot(10, count: 3, shootAngle: 120, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new TimedTransition(2000, "Third Phase2")
            ),
            new State("Third Phase2",
                new Order(50, "CR Blue Cnidarian", "Orbit Closer", repeat: true),
                new Order(50, "CR Green Cnidarian", "Orbit Closer", repeat: true),
                new Order(50, "CR Pink Cnidarian", "Orbit Closer", repeat: true),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, cooldownMS: 1000),
                new Shoot(12, count: 3, shootAngle: 120, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new TimedTransition(2000, "Third Phase3")
            ),
            new State("Third Phase3",
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, cooldownMS: 1000),
                new Shoot(10, count: 3, shootAngle: 120, projectilePropsId: 2, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("CR Blue Cnidarian")]
    public static State CRBlueCnidarian =>
        new(
            new State("Orbit",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new Orbit(6.29f, 10, 15, target: "CR Royal Cnidarian", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(5, projectilePropsId: 1, cooldownMS: 1000, targeted: true)
            ),
            new State("Return Home",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new ReturnToSpawn(3.51f, 1)
            ),
            new State("Orbit Closer",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new Orbit(6.29f, 8, 8, target: "CR Royal Cnidarian", speedVariance: 0.56f, radiusVariance: 0.1f)
            )
        );

    [CharacterBehavior("CR Green Cnidarian")]
    public static State CRGreenCnidarian =>
        new(
            new State("Orbit",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new Orbit(6.29f, 10, 15, target: "CR Royal Cnidarian", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(5, projectilePropsId: 1, cooldownMS: 1000, targeted: true)
            ),
            new State("Return Home",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new ReturnToSpawn(3.51f, 1)
            ),
            new State("Orbit Closer",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new Orbit(6.29f, 8, 8, target: "CR Royal Cnidarian", speedVariance: 0.56f, radiusVariance: 0.1f)
            )
        );

    [CharacterBehavior("CR Pink Cnidarian")]
    public static State CRPinkCnidarian =>
        new(
            new State("Orbit",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new Orbit(6.29f, 10, 15, target: "CR Royal Cnidarian", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(5, projectilePropsId: 1, cooldownMS: 1000, targeted: true)
            ),
            new State("Return Home",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new ReturnToSpawn(3.51f, 1)
            ),
            new State("Orbit Closer",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new Orbit(6.29f, 8, 8, target: "CR Royal Cnidarian", speedVariance: 0.56f, radiusVariance: 0.1f)
            )
        );

    [CharacterBehavior("CR Gold Cnidarian")]
    public static State CRGoldCnidarian =>
        new(
            new State("Orbit",
                new Orbit(6.29f, 10, 15, target: "CR Royal Cnidarian", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(5, projectilePropsId: 1, cooldownMS: 1000, targeted: true)
            ),
            new State("Return Home",
                new ReturnToSpawn(3.51f, 1)
            ),
            new State("Orbit Closer",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new Orbit(6.29f, 8, 8, target: "CR Royal Cnidarian", speedVariance: 0.56f, radiusVariance: 0.1f)
            )
        );
}
