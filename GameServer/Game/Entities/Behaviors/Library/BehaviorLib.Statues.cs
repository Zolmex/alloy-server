using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Garnet Statue")]
    public static State GarnetStatue =>
        new(
            new LootDrop(
                LootTemplates.BasicPots(0.01f),
                LootTemplates.BasicDrop(0.01f),
                new ItemLoot("Kageboshi", 0.004f, 0.01f)
            ),
            new State("Wait",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true)
            ),
            new State("Activate",
                new TimedTransition(20, "RemINVINC")
            ),
            new State("RemINVINC",
                new Flash(0xFFFFFF, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2000, "Shotgun")
            ),
            new State("FlashRING",
                new Flash(0xD40000, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(2000, "RingCharge"),
                new EntitiesNotWithinTransition(50, "JadeDied", "Jade Statue")
            ),
            new State("RingCharge",
                new Follow(10.73f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 5, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 220, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 420, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 620, cooldownMS: 99999,
                    targeted: true),
                new TimedTransition(800, "ChooseRandom"),
                new EntitiesNotWithinTransition(50, "JadeDied", "Jade Statue")
            ),
            new State("Shotgun",
                new Follow(4.62f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, count: 5, shootAngle: 5, predictive: 1, cooldownMS: 500, targeted: true),
                new TimedTransition(3700, "ChooseRandom"),
                new EntitiesNotWithinTransition(50, "JadeDied", "Jade Statue")
            ),
            new State("Singular",
                new Follow(4.62f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, predictive: 1, cooldownMS: 200, targeted: true),
                new TimedTransition(1800, "ChooseRandom"),
                new EntitiesNotWithinTransition(50, "JadeDied", "Jade Statue")
            ),
            new State("PetRing",
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 4, cooldownMS: 400, targeted: true),
                new TimedTransition(120, "ChooseRandom"),
                new EntitiesNotWithinTransition(50, "JadeDied", "Jade Statue")
            ),
            new State("Spawn",
                new TossObject("Corrupted Spirit", 5, cooldownMS: 8000),
                new TossObject("Corrupted Spirit", 5, cooldownMS: 8000),
                new TimedTransition(700, "ChooseRandom")
            ),
            new State("ChooseRandom",
                new Flash(0xFFFFFF, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(1200, true, "Singular"),
                new TimedTransition(1200, true, "FlashRING"),
                new TimedTransition(1200, true, "Shotgun"),
                new TimedTransition(1200, true, "PetRing"),
                new TimedTransition(1200, true, "Spawn"),
                new EntitiesNotWithinTransition(50, "JadeDied", "Jade Statue")
            ),
            new State("JadeDied",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new HealSelf(999999, 7000),
                new ChangeSize(20, 130),
                new Flash(0xFFFFFF, 2, 100),
                new TimedTransition(1500, "ChooseRandomV2")
            ),
            new State("ChooseRandomV2",
                new Flash(0xFFFFFF, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(1200, true, "SingularV2"),
                new TimedTransition(1200, true, "FlashRINGV2"),
                new TimedTransition(1200, true, "ShotgunV2"),
                new TimedTransition(1200, true, "PetRingV2"),
                new TimedTransition(1200, true, "ShotgunWIDER"),
                new TimedTransition(1200, true, "Swirl"),
                new TimedTransition(1200, true, "SpawnV2")
            ),
            new State("SpawnV2",
                new TossObject("Corrupted Spirit", 5, cooldownMS: 8000),
                new TossObject("Corrupted Spirit", 5, cooldownMS: 8000),
                new TimedTransition(700, "ChooseRandomV2")
            ),
            new State("FlashRINGV2",
                new Flash(0xD40000, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(2000, "RingChargeV2")
            ),
            new State("RingChargeV2",
                new Follow(10.73f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 5, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 220, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 420, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 620, cooldownMS: 99999,
                    targeted: true),
                new TimedTransition(800, "ChooseRandomV2")
            ),
            new State("ShotgunV2",
                new Follow(4.62f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, count: 5, shootAngle: 5, predictive: 1, cooldownMS: 500, targeted: true),
                new TimedTransition(2300, "ChooseRandomV2")
            ),
            new State("ShotgunWIDER",
                new Shoot(10, count: 5, shootAngle: 5, predictive: 1, coolDownOffset: 50, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, projectilePropsId: 3, predictive: 1, coolDownOffset: 50, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 10, shootAngle: 5, predictive: 1, coolDownOffset: 500, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, projectilePropsId: 3, predictive: 1, coolDownOffset: 500, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 15, shootAngle: 5, predictive: 1, coolDownOffset: 1000, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, projectilePropsId: 3, predictive: 1, coolDownOffset: 1000, cooldownMS: 99999,
                    targeted: true),
                new TimedTransition(1200, "ChooseRandomV2")
            ),
            new State("SingularV2",
                new Follow(4.62f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, predictive: 1, cooldownMS: 200, targeted: true),
                new TimedTransition(2500, "ChooseRandomV2")
            ),
            new State("PetRingV2",
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 4, fixedAngle: 9, cooldownMS: 9400),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 4, fixedAngle: 1, coolDownOffset: 100,
                    cooldownMS: 9400),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 4, fixedAngle: 11, coolDownOffset: 300,
                    cooldownMS: 9400),
                new TimedTransition(120, "ChooseRandomV2")
            ),
            new State("Swirl",
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: -10, coolDownOffset: 50,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 80, coolDownOffset: 200,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 170, coolDownOffset: 400,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 260, coolDownOffset: 600,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 35, coolDownOffset: 800,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 125, coolDownOffset: 1000,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 215, coolDownOffset: 1200,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 305, coolDownOffset: 1400,
                    cooldownMS: 99999),
                new TimedTransition(1500, "ChooseRandomV2")
            )
        );

    [CharacterBehavior("Jade Statue")]
    public static State JadeStatue =>
        new(
            new LootDrop(
                LootTemplates.BasicPots(0.01f),
                LootTemplates.BasicDrop(0.01f),
                new ItemLoot("Kageboshi", 0.004f, 0.01f)
            ),
            new State("Wait",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true)
            ),
            new State("Activate",
                new TimedTransition(20, "RemINVINC")
            ),
            new State("RemINVINC",
                new Flash(0xFFFFFF, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2000, "Shotgun")
            ),
            new State("FlashRING",
                new Flash(0xD40000, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(2000, "RingCharge"),
                new EntitiesNotWithinTransition(50, "GarnetDied", "Garnet Statue")
            ),
            new State("RingCharge",
                new Follow(10.73f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 5, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 220, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 420, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 620, cooldownMS: 99999,
                    targeted: true),
                new TimedTransition(800, "ChooseRandom"),
                new EntitiesNotWithinTransition(50, "GarnetDied", "Garnet Statue")
            ),
            new State("Shotgun",
                new Follow(4.62f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, count: 5, shootAngle: 5, predictive: 1, cooldownMS: 500, targeted: true),
                new TimedTransition(3700, "ChooseRandom"),
                new EntitiesNotWithinTransition(50, "GarnetDied", "Garnet Statue")
            ),
            new State("Singular",
                new Follow(4.62f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, predictive: 1, cooldownMS: 200, targeted: true),
                new TimedTransition(1800, "ChooseRandom"),
                new EntitiesNotWithinTransition(50, "GarnetDied", "Garnet Statue")
            ),
            new State("PetRing",
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 4, cooldownMS: 400, targeted: true),
                new TimedTransition(120, "ChooseRandom"),
                new EntitiesNotWithinTransition(50, "GarnetDied", "Garnet Statue")
            ),
            new State("Spawn",
                new TossObject("Corrupted Sprite", 5, cooldownMS: 8000),
                new TossObject("Corrupted Sprite", 5, cooldownMS: 8000),
                new TimedTransition(700, "ChooseRandom")
            ),
            new State("ChooseRandom",
                new Flash(0xFFFFFF, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(1200, true, "Singular"),
                new TimedTransition(1200, true, "FlashRING"),
                new TimedTransition(1200, true, "Shotgun"),
                new TimedTransition(1200, true, "PetRing"),
                new TimedTransition(1200, true, "Spawn"),
                new EntitiesNotWithinTransition(50, "GarnetDied", "Garnet Statue")
            ),
            new State("GarnetDied",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new HealSelf(999999, 7000),
                new ChangeSize(20, 130),
                new Flash(0xFFFFFF, 2, 100),
                new TimedTransition(1500, "ChooseRandomV2")
            ),
            new State("ChooseRandomV2",
                new Flash(0xFFFFFF, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(1200, true, "SingularV2"),
                new TimedTransition(1200, true, "FlashRINGV2"),
                new TimedTransition(1200, true, "ShotgunV2"),
                new TimedTransition(1200, true, "PetRingV2"),
                new TimedTransition(1200, true, "ShotgunWIDER"),
                new TimedTransition(1200, true, "Swirl"),
                new TimedTransition(1200, true, "SpawnV2")
            ),
            new State("SpawnV2",
                new TossObject("Corrupted Sprite", 5, cooldownMS: 8000),
                new TossObject("Corrupted Sprite", 5, cooldownMS: 8000),
                new TimedTransition(700, "ChooseRandomV2")
            ),
            new State("FlashRINGV2",
                new Flash(0xD40000, 2, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(2000, "RingChargeV2")
            ),
            new State("RingChargeV2",
                new Follow(10.73f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 5, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 220, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 420, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 1, coolDownOffset: 620, cooldownMS: 99999,
                    targeted: true),
                new TimedTransition(800, "ChooseRandomV2")
            ),
            new State("ShotgunV2",
                new Follow(4.62f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, count: 5, shootAngle: 5, predictive: 1, cooldownMS: 500, targeted: true),
                new TimedTransition(2300, "ChooseRandomV2")
            ),
            new State("ShotgunWIDER",
                new Shoot(10, count: 5, shootAngle: 5, predictive: 1, coolDownOffset: 50, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, projectilePropsId: 3, predictive: 1, coolDownOffset: 50, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 10, shootAngle: 5, predictive: 1, coolDownOffset: 500, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, projectilePropsId: 3, predictive: 1, coolDownOffset: 500, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 15, shootAngle: 5, predictive: 1, coolDownOffset: 1000, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, projectilePropsId: 3, predictive: 1, coolDownOffset: 1000, cooldownMS: 99999,
                    targeted: true),
                new TimedTransition(1200, "ChooseRandomV2")
            ),
            new State("SingularV2",
                new Follow(4.62f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, predictive: 1, cooldownMS: 200, targeted: true),
                new TimedTransition(2500, "ChooseRandomV2")
            ),
            new State("PetRingV2",
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 4, fixedAngle: 9, cooldownMS: 9400),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 4, fixedAngle: 1, coolDownOffset: 100,
                    cooldownMS: 9400),
                new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 4, fixedAngle: 11, coolDownOffset: 300,
                    cooldownMS: 9400),
                new TimedTransition(120, "ChooseRandomV2")
            ),
            new State("Swirl",
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: -10, coolDownOffset: 50,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 80, coolDownOffset: 200,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 170, coolDownOffset: 400,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 260, coolDownOffset: 600,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 35, coolDownOffset: 800,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 125, coolDownOffset: 1000,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 215, coolDownOffset: 1200,
                    cooldownMS: 99999),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 4, fixedAngle: 305, coolDownOffset: 1400,
                    cooldownMS: 99999),
                new TimedTransition(1500, "ChooseRandomV2")
            )
        );

    [CharacterBehavior("Corrupted Sprite")]
    public static State CorruptedSprite =>
        new(
            new State("One",
                new Follow(2.96f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, predictive: 1, cooldownMS: 99999, targeted: true),
                new Shoot(10, predictive: 1, coolDownOffset: 400, cooldownMS: 99999, targeted: true),
                new Shoot(10, count: 2, shootAngle: 25, predictive: 1, coolDownOffset: 1200, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 2, shootAngle: 25, predictive: 1, coolDownOffset: 1600, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 8, shootAngle: 30, predictive: 1, coolDownOffset: 2300, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 8, shootAngle: 30, predictive: 1, coolDownOffset: 2800, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 2, shootAngle: 25, predictive: 1, coolDownOffset: 3200, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 2, shootAngle: 25, predictive: 1, coolDownOffset: 3500, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, predictive: 1, coolDownOffset: 4000, cooldownMS: 99999, targeted: true),
                new Shoot(10, predictive: 1, coolDownOffset: 4400, cooldownMS: 99999, targeted: true),
                new TimedTransition(10000, "KYS")
            ),
            new State("KYS",
                new Suicide()
            )
        );

    [CharacterBehavior("Corrupted Spirit")]
    public static State CorruptedSpirit =>
        new(
            new State("One",
                new Follow(2.96f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Shoot(10, predictive: 1, cooldownMS: 99999, targeted: true),
                new Shoot(10, predictive: 1, coolDownOffset: 400, cooldownMS: 99999, targeted: true),
                new Shoot(10, count: 2, shootAngle: 25, predictive: 1, coolDownOffset: 1200, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 2, shootAngle: 25, predictive: 1, coolDownOffset: 1600, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 8, shootAngle: 30, predictive: 1, coolDownOffset: 2300, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 8, shootAngle: 30, predictive: 1, coolDownOffset: 2800, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 2, shootAngle: 25, predictive: 1, coolDownOffset: 3200, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, count: 2, shootAngle: 25, predictive: 1, coolDownOffset: 3500, cooldownMS: 99999,
                    targeted: true),
                new Shoot(10, predictive: 1, coolDownOffset: 4000, cooldownMS: 99999, targeted: true),
                new Shoot(10, predictive: 1, coolDownOffset: 4400, cooldownMS: 99999, targeted: true),
                new TimedTransition(10000, "KYS")
            ),
            new State("KYS",
                new Suicide()
            )
        );

    [CharacterBehavior("Encounter Altar")]
    public static State EncounterAltar =>
        new(
            new DropPortalOnDeath("Mountain Temple Portal"),
            new State("Wait",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new EntityWithinTransition("ActivateG&J", radius: 6)
            ),
            new State("ActivateG&J",
                new Order(100, "Garnet Statue", "Activate", repeat: true),
                new Order(100, "Jade Statue", "Activate", repeat: true),
                new TimedTransition(170, "IsG&JDead?")
            ),
            new State("IsG&JDead?",
                new EntitiesNotWithinTransition(50, "DropPortal", "Garnet Statue", "Jade Statue")
            ),
            new State("DropPortal",
                new Suicide()
            )
        );
}
