using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Log Trap Clockwise")]
    public static State LogTrapClockwise =>
        new(
            new Shoot(20, cooldownMS: 200, targeted: true),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new SetAltTexture(0, 3, 100, loop: true),
            new State("Check Ground",
                new OnGroundTransition("Track N End", "Move Down"),
                new OnGroundTransition("Track S End", "Move Up"),
                new OnGroundTransition("Track W End", "Move Left"),
                new OnGroundTransition("Track E End", "Move Right")
            ),
            new State("Move Down",
                new OnGroundTransition("Track N End", "Move Down"),
                new OnGroundTransition("Track S End", "Move Up"),
                new OnGroundTransition("Track W End", "Move Left"),
                new OnGroundTransition("Track E End", "Move Right"),
                new MoveLine(3.51f, 90)
            ),
            new State("Move Up",
                new OnGroundTransition("Track N End", "Move Down"),
                new OnGroundTransition("Track S End", "Move Up"),
                new OnGroundTransition("Track W End", "Move Left"),
                new OnGroundTransition("Track E End", "Move Right"),
                new MoveLine(3.51f, -90)
            ),
            new State("Move Left",
                new OnGroundTransition("Track N End", "Move Down"),
                new OnGroundTransition("Track S End", "Move Up"),
                new OnGroundTransition("Track W End", "Move Left"),
                new OnGroundTransition("Track E End", "Move Right"),
                new MoveLine(3.51f, 0)
            ),
            new State("Move Right",
                new OnGroundTransition("Track N End", "Move Down"),
                new OnGroundTransition("Track S End", "Move Up"),
                new OnGroundTransition("Track W End", "Move Left"),
                new OnGroundTransition("Track E End", "Move Right"),
                new MoveLine(3.51f, 180)
            )
        );

    [CharacterBehavior("Boulder")]
    public static State Boulder =>
        new(
            new SetAltTexture(0, 3, 100, loop: true),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("Move",
                new Shoot(20, cooldownMS: 200, targeted: true),
                new MoveLine(17.39f, 90),
                new OnGroundTransition("Tunnel Ground M", "Suicide")
            ),
            new State("Suicide",
                new Suicide()
            )
        );

    [CharacterBehavior("Boulder Spawner")]
    public static State BoulderSpawner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("CHeck Player",
                new EntityWithinTransition("Start", radius: 100)
            ),
            new State("Start",
                new Reproduce("Boulder", cooldownMs: 200, maxDensity: 1, densityRadius: 20, cooldownOffsetMs: 200)
            )
        );

    [CharacterBehavior("Treasure Pot")]
    public static State TreasurePot =>
        new(
            new LootDrop(
                new TierLoot(1, ItemType.Ability, 0.12f),
                new TierLoot(2, ItemType.Ability, 0.08f),
                new TierLoot(1, ItemType.Ring, 0.1f),
                new TierLoot(6, ItemType.Weapon, 0.12f),
                new ItemLoot("Magic Potion", 0.8f),
                new ItemLoot("Health Potion", 0.8f),
                new TierLoot(7, ItemType.Weapon, 0.1f, 0.01f),
                new TierLoot(8, ItemType.Weapon, 0.07f, 0.01f),
                new TierLoot(9, ItemType.Weapon, 0.05f, 0.01f),
                new TierLoot(6, ItemType.Armor, 0.12f, 0.01f),
                new TierLoot(7, ItemType.Armor, 0.1f, 0.01f),
                new TierLoot(8, ItemType.Armor, 0.07f, 0.01f),
                new TierLoot(9, ItemType.Armor, 0.05f, 0.01f),
                new TierLoot(3, ItemType.Armor, 0.1f, 0.01f),
                new TierLoot(4, ItemType.Armor, 0.05f, 0.01f),
                new TierLoot(2, ItemType.Ring, 0.07f, 0.01f),
                new TierLoot(3, ItemType.Ring, 0.05f, 0.01f)
            )
        );

    [CharacterBehavior("Treasure Plunderer")]
    public static State TreasurePlunderer =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.3f),
                new ItemLoot("Health Potion", 0.3f),
                new ItemLoot("Potion of Defense", 0.03f, 0.01f)
            ),
            new State("Player",
                new EntityWithinTransition("Start", radius: 15)
            ),
            new State("Start",
                new Shoot(7, cooldownMS: 200, targeted: true),
                new AOE(3, 75, 1000, 7),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Treasure Robber")]
    public static State TreasureRobber =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.3f),
                new ItemLoot("Health Potion", 0.3f)
            ),
            new State("Player",
                new EntityWithinTransition("Start", radius: 10)
            ),
            new State("Start",
                new SetAltTexture(0, 0),
                new Shoot(15, count: 3, shootAngle: 20, cooldownMS: 1000, targeted: true),
                new TimedTransition(2500, "Invisible"),
                new Wander(2.96f)
            ),
            new State("Invisible",
                new SetAltTexture(0, 7, 140),
                new Shoot(15, count: 3, shootAngle: 20, cooldownMS: 1000, targeted: true),
                new Wander(2.96f),
                new TimedTransition(6000, "Start")
            )
        );

    [CharacterBehavior("Treasure Thief")]
    public static State TreasureThief =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.3f),
                new ItemLoot("Health Potion", 0.3f),
                new ItemLoot("Potion of Attack", 0.01f, 0.01f),
                new ItemLoot("Potion of Dexterity", 0.01f, 0.01f)
            ),
            new State("Player",
                new EntityWithinTransition("Start", radius: 10)
            ),
            new State("Start",
                new Prioritize(
                    new StayAwayFrom(4.07f, 6, 6, cooldownMS: 0),
                    new Wander(4.07f)
                )
            )
        );

    [CharacterBehavior("Treasure Enemy")]
    public static State TreasureEnemy =>
        new(
            new LootDrop(
                new ItemLoot("Potion of Speed", 0.01f, 0.01f),
                new ItemLoot("Potion of Defense", 0.01f, 0.01f),
                new ItemLoot("Potion of Dexterity", 0.01f, 0.01f),
                new ItemLoot("Potion of Attack", 0.01f, 0.01f)
            ),
            new State("Player",
                new EntityWithinTransition("Start", radius: 4)
            ),
            new State("Start",
                new Shoot(20, count: 2, shootAngle: 20, cooldownMS: 1000, targeted: true),
                new Shoot(20, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Player", radius: 4),
                new Prioritize(
                    new Follow(2.96f, 1, 6, cooldownMS: 0),
                    new Wander(2.96f)
                )
            )
        );

    [CharacterBehavior("Treasure Rat")]
    public static State TreasureRat =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.3f),
                new ItemLoot("Magic Potion", 0.3f)
            ),
            new State("Player",
                new EntityWithinTransition("Start", radius: 7)
            ),
            new State("Start",
                new SetAltTexture(0, 1, 140),
                new ChangeSize(20, 200),
                new Shoot(10, cooldownMS: 1500, targeted: true),
                new Prioritize(
                    new Follow(2.4f, 1, 10, cooldownMS: 0),
                    new Wander(2.4f)
                )
            )
        );

    [CharacterBehavior("Golden Oryx Effigy")]
    public static State GoldenOryxEffigy =>
        new(
            new LootDrop(
                new ItemLoot("Potion of Defense", 1, 0.01f),
                new ItemLoot("Potion of Attack", 1, 0.01f),
                new ItemLoot("Potion of Speed", 1, 0.01f),
                new ItemLoot("Potion of Dexterity", 0.5f, 0.01f),
                new ItemLoot("Potion of Vitality", 0.5f, 0.01f),
                new ItemLoot("Potion of Wisdom", 0.5f, 0.01f),
                new TierLoot(10, ItemType.Weapon, 0.1f, 0.01f),
                new TierLoot(10, ItemType.Armor, 0.1f, 0.01f),
                new TierLoot(11, ItemType.Weapon, 0.05f, 0.01f),
                new TierLoot(11, ItemType.Armor, 0.05f, 0.01f),
                new TierLoot(5, ItemType.Ability, 0.05f, 0.01f),
                new TierLoot(5, ItemType.Ring, 0.05f, 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new ScaleHP(20),
            new State("Ini",
                new HpLessTransition(0.99f, "Q1 Spawn Minion")
            ),
            new State("Q1 Spawn Minion",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TossObject("Gold Planet", 7, 0, cooldownMS: 10000000),
                new TossObject("Gold Planet", 7, 45, cooldownMS: 10000000),
                new TossObject("Gold Planet", 7, 90, cooldownMS: 10000000),
                new TossObject("Gold Planet", 7, 135, cooldownMS: 10000000),
                new TossObject("Gold Planet", 7, 180, cooldownMS: 10000000),
                new TossObject("Gold Planet", 7, 225, cooldownMS: 10000000),
                new TossObject("Gold Planet", 7, 270, cooldownMS: 10000000),
                new TossObject("Gold Planet", 7, 315, cooldownMS: 10000000),
                new TossObject("Treasure Oryx Defender", 3, 0, cooldownMS: 10000000),
                new TossObject("Treasure Oryx Defender", 3, 90, cooldownMS: 10000000),
                new TossObject("Treasure Oryx Defender", 3, 180, cooldownMS: 10000000),
                new TossObject("Treasure Oryx Defender", 3, 270, cooldownMS: 10000000),
                new ChangeSize(-1, 60),
                new TimedTransition(4000, "Q1 Invulnerable")
            ),
            new State("Q1 Invulnerable",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntitiesNotWithinTransition(99, "Q1 Vulnerable Transition", "Treasure Oryx Defender")
            ),
            new State("Q1 Vulnerable Transition",
                new State("T1",
                    new SetAltTexture(2),
                    new TimedTransition(50, "T2")
                ),
                new State("T2",
                    new SetAltTexture(0, 1, 100, loop: true)
                ),
                new TimedTransition(800, "Q1 Vulnerable")
            ),
            new State("Q1 Vulnerable",
                new SetAltTexture(1),
                new Taunt(
                    "My protectors!||My guardians are gone!||What have you done?||You destroy my guardians in my house? Blasphemy!",
                    probability: 0.75f, range: 15),
                new HpLessTransition(0.75f, "Q2 Invulnerable Transition")
            ),
            new State("Q2 Invulnerable Transition",
                new State("T1_2",
                    new SetAltTexture(2),
                    new TimedTransition(50, "T2_2")
                ),
                new State("T2_2",
                    new SetAltTexture(0, 1, 100, loop: true)
                ),
                new TimedTransition(800, "Q2 Spawn Minion")
            ),
            new State("Q2 Spawn Minion",
                new SetAltTexture(0),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TossObject("Treasure Oryx Defender", 3, 0, cooldownMS: 10000000),
                new TossObject("Treasure Oryx Defender", 3, 90, cooldownMS: 10000000),
                new TossObject("Treasure Oryx Defender", 3, 180, cooldownMS: 10000000),
                new TossObject("Treasure Oryx Defender", 3, 270, cooldownMS: 10000000),
                new ChangeSize(-1, 60),
                new TimedTransition(4000, "Q2 Invulnerable")
            ),
            new State("Q2 Invulnerable",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntitiesNotWithinTransition(99, "Q2 Vulnerable Transition", "Treasure Oryx Defender")
            ),
            new State("Q2 Vulnerable Transition",
                new State("T1_3",
                    new SetAltTexture(2),
                    new TimedTransition(50, "T2_3")
                ),
                new State("T2_3",
                    new SetAltTexture(0, 1, 100, loop: true)
                ),
                new TimedTransition(800, "Q2 Vulnerable")
            ),
            new State("Q2 Vulnerable",
                new SetAltTexture(1),
                new Taunt(
                    "My protectors are no more!||You Mongrels are ruining my beautiful treasure!||You won't leave with your pilfered loot!||I'm weakened",
                    probability: 0.75f, range: 15),
                new HpLessTransition(0.6f, "Q3 Vulnerable Transition")
            ),
            new State("Q3 Vulnerable Transition",
                new State("T1_4",
                    new SetAltTexture(2),
                    new TimedTransition(50, "T2_4")
                ),
                new State("T2_4",
                    new SetAltTexture(0, 1, 100, loop: true)
                ),
                new TimedTransition(800, "Q3")
            ),
            new State("Q3",
                new SetAltTexture(1),
                new State("Attack1",
                    new State("CardinalBarrage",
                        new AOE(0.5f, 70, 1000, 0, targetType: BehaviorScript.TargetType.FixedAngle),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 90),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 180),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 270),
                        new TimedTransition(1500, "OrdinalBarrage")
                    ),
                    new State("OrdinalBarrage",
                        new AOE(0.5f, 70, 1000, 0, targetType: BehaviorScript.TargetType.FixedAngle),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 45),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 135),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 225),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 315),
                        new TimedTransition(1500, "CardinalBarrage2")
                    ),
                    new State("CardinalBarrage2",
                        new AOE(0.5f, 70, 1000, 0, targetType: BehaviorScript.TargetType.FixedAngle),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 90),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 180),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 270),
                        new TimedTransition(1500, "OrdinalBarrage2")
                    ),
                    new State("OrdinalBarrage2",
                        new AOE(0.5f, 70, 1000, 0, targetType: BehaviorScript.TargetType.FixedAngle),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 45),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 135),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 225),
                        new AOE(1, 70, 1000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 315),
                        new TimedTransition(1500, "CardinalBarrage")
                    ),
                    new TimedTransition(8500, "Attack2")
                ),
                new State("Attack2",
                    new Flash(0x0000FF, 0.1, 10),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 200,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 35, coolDownOffset: 400,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 25, coolDownOffset: 600,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 15, coolDownOffset: 800,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 5, coolDownOffset: 1000,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 85, coolDownOffset: 1200,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 75, coolDownOffset: 1400,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 65, coolDownOffset: 1600,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 55, coolDownOffset: 1800,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 45, projectilePropsId: 2, fixedAngle: -67.5f,
                        coolDownOffset: 2200, cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 45, projectilePropsId: 2, fixedAngle: -67.5f,
                        coolDownOffset: 2400, cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 2600,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 55, coolDownOffset: 2800,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 65, coolDownOffset: 3000,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 75, coolDownOffset: 3200,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 85, coolDownOffset: 3400,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 5, coolDownOffset: 3600,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 15, coolDownOffset: 3800,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 25, coolDownOffset: 4000,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 35, coolDownOffset: 4200,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 4400,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 45, projectilePropsId: 2, fixedAngle: 22.5f,
                        coolDownOffset: 4600, cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 4800,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 5000,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 5200,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 35, coolDownOffset: 5400,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 25, coolDownOffset: 5600,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 15, coolDownOffset: 5800,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 5, coolDownOffset: 6000,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 85, coolDownOffset: 6200,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 75, coolDownOffset: 6400,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 65, coolDownOffset: 6600,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 55, coolDownOffset: 6800,
                        cooldownMS: 10000000),
                    new Shoot(10, count: 4, shootAngle: 45, projectilePropsId: 2, fixedAngle: -67.5f,
                        coolDownOffset: 7000, cooldownMS: 10000000),
                    new TimedTransition(7000, "Recuperate")
                ),
                new State("Recuperate",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new HealSelf(1000, 200),
                    new TimedTransition(3000, "Attack1")
                )
            )
        );

    [CharacterBehavior("Treasure Oryx Defender")]
    public static State TreasureOryxDefender =>
        new(
            new Orbit(3, 3, 6, target: "Golden Oryx Effigy"),
            new Shoot(10, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 3000)
        );

    [CharacterBehavior("Gold Planet")]
    public static State GoldPlanet =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new EntityNotWithinTransition("Die", "Golden Oryx Effigy", 999),
            new Orbit(2.5f, 7, 20, target: "Golden Oryx Effigy"),
            new State("GreySpiral",
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, coolDownOffset: 400, cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 170, coolDownOffset: 800,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 160, coolDownOffset: 1200,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 1, fixedAngle: 150, coolDownOffset: 1600,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 140, coolDownOffset: 2000,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 130, coolDownOffset: 2400,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 120, coolDownOffset: 2800,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 110, coolDownOffset: 3200,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 1, fixedAngle: 100, coolDownOffset: 3600,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 90, coolDownOffset: 4000,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 80, coolDownOffset: 4400,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 70, coolDownOffset: 4800,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 2, fixedAngle: 60, coolDownOffset: 5200,
                    cooldownMS: 10000),
                new Shoot(10, count: 2, shootAngle: 180, projectilePropsId: 1, fixedAngle: 50, coolDownOffset: 5600,
                    cooldownMS: 10000),
                new TimedTransition(5600, "Reset")
            ),
            new State("Reset",
                new TimedTransition(0, "GreySpiral")
            ),
            new State("Die",
                new Suicide()
            )
        );

    [CharacterBehavior("Treasure Flame Trap")]
    public static State TreasureFlameTrap =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("Off",
                new SetAltTexture(0),
                new TimedTransition(2000, "Rising")
            ),
            new State("Rising",
                new SetAltTexture(1, 3, 100),
                new TimedTransition(300, "On")
            ),
            new State("On",
                new SetAltTexture(4, 5, 100, true),
                new Shoot(3, cooldownMS: 200),
                new TimedTransition(2000, "Off")
            )
        );

    [CharacterBehavior("Treasure Flame Trap Fast")]
    public static State TreasureFlameTrapFast =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("Off",
                new SetAltTexture(0),
                new TimedTransition(1000, "Rising")
            ),
            new State("Rising",
                new SetAltTexture(1, 3, 100),
                new TimedTransition(300, "On")
            ),
            new State("On",
                new SetAltTexture(4, 5, 100, true),
                new Shoot(3, cooldownMS: 200),
                new TimedTransition(1000, "Off")
            )
        );
}
