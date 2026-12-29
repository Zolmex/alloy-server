using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Encore Huntress Statue")]
    public static State EncoreHuntressStatue =>
        new(
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true)
            ),
            new State("2",
                new Flash(0xFFFF00, 2, 5),
                new MoveTo(9.5f, 16.5f, 1.29f),
                new TimedTransition(2000, "3")
            ),
            new State("3",
                new TransformOnDeath("Encore Huntress"),
                new Suicide()
            )
        );

    [CharacterBehavior("Encore Trickster Statue")]
    public static State EncoreTricksterStatue =>
        new(
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true)
            ),
            new State("2",
                new Flash(0xFFFF00, 2, 5),
                new MoveTo(16.5f, 16.5f, 1.29f),
                new TimedTransition(2000, "3")
            ),
            new State("3",
                new TransformOnDeath("Encore Trickster"),
                new Suicide()
            )
        );

    [CharacterBehavior("Confuse Puppet Statue")]
    public static State ConfusePuppetStatue =>
        new(
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true)
            ),
            new State("2",
                new Flash(0xFFFF00, 2, 5),
                new MoveTo(9.5f, 9.5f, 1.29f),
                new TimedTransition(2000, "3")
            ),
            new State("3",
                new TransformOnDeath("Confuse Puppet"),
                new Suicide()
            )
        );

    [CharacterBehavior("Bleed Puppet Statue")]
    public static State BleedPuppetStatue =>
        new(
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true)
            ),
            new State("2",
                new Flash(0xFFFF00, 2, 5),
                new MoveTo(16.5f, 9.5f, 1.29f),
                new TimedTransition(2000, "3")
            ),
            new State("3",
                new TransformOnDeath("Bleed Puppet"),
                new Suicide()
            )
        );

    [CharacterBehavior("Confuse Puppet")]
    public static State ConfusePuppet =>
        new(
            new State("1",
                new Orbit(4, 10, 15, target: "Puppet Master v2", speedVariance: 0.4f, radiusVariance: 0.4f),
                new Shoot(15, count: 3, shootAngle: 120, fixedAngle: 45, cooldownMS: 1250),
                new Shoot(15, count: 3, shootAngle: 120, projectilePropsId: 2, fixedAngle: 100, cooldownMS: 1250),
                new HpLessTransition(0.5f, "chase")
            ),
            new State("chase",
                new Follow(7.96f, 6, 15, cooldownMS: 0),
                new Shoot(15, count: 3, shootAngle: 120, fixedAngle: 45, cooldownMS: 1250),
                new Shoot(15, count: 3, shootAngle: 120, projectilePropsId: 2, fixedAngle: 100, cooldownMS: 1250)
            )
        );

    [CharacterBehavior("Bleed Puppet")]
    public static State BleedPuppet =>
        new(
            new Orbit(3, 3, 15, target: "Puppet Master v2", speedVariance: 0.3f, radiusVariance: 0.3f),
            new State("1",
                new Shoot(15, count: 4, shootAngle: 90, cooldownMS: 750),
                new HpLessTransition(0.5f, "chase")
            ),
            new State("chase",
                new Follow(7.96f, 6, 15, cooldownMS: 0),
                new Shoot(15, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 750)
            )
        );

    [CharacterBehavior("Encore Huntress")]
    public static State EncoreHuntress =>
        new(
            new State("1",
                new Prioritize(
                    new StayAwayFrom(2.4f, 5, 5, cooldownMS: 0),
                    new Follow(2.96f, 5, 10, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new HpLessTransition(0.5f, "2"),
                new Shoot(15, count: 2, shootAngle: 14, cooldownMS: 750, targeted: true)
            ),
            new State("2",
                new StayAwayFrom(2.4f, 2, 2, cooldownMS: 0),
                new Follow(2.96f, 3, 10, cooldownMS: 0),
                new Shoot(15, count: 2, shootAngle: 14, cooldownMS: 500, targeted: true),
                new Shoot(15, count: 3, shootAngle: 50, projectilePropsId: 1, cooldownMS: 1750, targeted: true)
            )
        );

    [CharacterBehavior("Encore Trickster")]
    public static State EncoreTrickster =>
        new(
            new Prioritize(
                new Follow(2.4f, 3, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new State("1",
                new HpLessTransition(0.6f, "2"),
                new AOE(3, 100, 4500, 10),
                new Shoot(15, cooldownMS: 1000, targeted: true)
            ),
            new State("2",
                new Spawn("Puppet Clone", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new TimedTransition(100, "3")
            ),
            new State("3",
                new Shoot(15, count: 3, shootAngle: 5, projectilePropsId: 1, fixedAngle: 85, cooldownMS: 600),
                new Shoot(15, count: 3, shootAngle: 5, projectilePropsId: 1, fixedAngle: 175, cooldownMS: 600),
                new Shoot(15, count: 3, shootAngle: 5, projectilePropsId: 1, fixedAngle: 265, cooldownMS: 600),
                new Shoot(15, count: 3, shootAngle: 5, projectilePropsId: 1, fixedAngle: -5, cooldownMS: 600),
                new TimedTransition(3000, "4")
            ),
            new State("4",
                new Shoot(15, count: 3, shootAngle: 5, projectilePropsId: 1, fixedAngle: 130, cooldownMS: 600),
                new Shoot(15, count: 3, shootAngle: 5, projectilePropsId: 1, fixedAngle: 220, cooldownMS: 600),
                new Shoot(15, count: 3, shootAngle: 5, projectilePropsId: 1, fixedAngle: 310, cooldownMS: 600),
                new Shoot(15, count: 3, shootAngle: 5, projectilePropsId: 1, fixedAngle: 40, cooldownMS: 600),
                new TimedTransition(3000, "3")
            )
        );

    [CharacterBehavior("Puppet Clone")]
    public static State PuppetClone =>
        new(
            new State("1",
                new Prioritize(
                    new Follow(2.96f, 0, 10, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Shoot(15, count: 4, shootAngle: 30, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("HomingFire")]
    public static State HomingFire =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("idle",
                new Follow(5.18f, 5, 50, cooldownMS: 0),
                new TimedTransition(1000, "white")
            ),
            new State("white",
                new Flash(0xFFFFFF, 1, 1),
                new TimedTransition(500, "shoot")
            ),
            new State("shoot",
                new Shoot(50, cooldownMS: 1000, targeted: true),
                new Suicide()
            )
        );

    [CharacterBehavior("Puppet Master v2")]
    public static State PuppetMasterV2 =>
        new(
            new LootDrop(
                new ItemLoot("Potion of Attack", 1, 0.01f),
                new ItemLoot("Potion of Defense", 1, 0.01f),
                new ItemLoot("Potion of Mana", 0.5f, 0.01f),
                new ItemLoot("Thousand Shot", 0.003f, 0.03f),
                new ItemLoot("Puppet Master's Encore Key", 0.01f, 0.03f),
                LootTemplates.StrongerDrop(0.02f)
            ),
            new ScaleHP(20),
            new MoveTo(0.5f, 0.5f, 1000, true),
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new EntityWithinTransition("2", radius: 30)
            ),
            new State("2",
                new Taunt("Hello. Hero. Did you truly think that I was gone forever?"),
                new TimedTransition(3500, "3")
            ),
            new State("3",
                new Taunt("No! I cannot allow you to end my story in such a way"),
                new TimedTransition(3500, "4")
            ),
            new State("4",
                new Taunt("Behold!"),
                new Flash(0xFFFF00, 1.75, 2),
                new TossObject("Encore Trickster Statue", 8, 45, cooldownMS: 3500),
                new TossObject("Encore Huntress Statue", 8, 135, cooldownMS: 3500),
                new TossObject("Confuse Puppet Statue", 8, 225, cooldownMS: 3500),
                new TossObject("Bleed Puppet Statue", 8, 315, cooldownMS: 3500),
                new TimedTransition(3500, "5")
            ),
            new State("5",
                new Taunt(
                    "You fail to appreciate my puppets, hero... you do not understand my art. If you cannot be sensible of their beauty then you must die."),
                new TimedTransition(3500, "6")
            ),
            new State("6",
                new Taunt(
                    "You cannot return from whence you came. Face me now, hero and prepare to become the finest of my puppets when I am done with you!"),
                new Flash(0x00FF00, 1.75, 2),
                new TimedTransition(3500, "7")
            ),
            new State("7",
                new DropPortalOnDeath("Realm Portal"),
                new Spawn("HomingFire", maxSpawnsPerReset: 1),
                new Spawn("HomingFire", cooldownMs: 2500, cooldownOffsetMs: 2500, maxSpawnsPerReset: 998),
                new State("8",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 500),
                    new TimedTransition(1000, "9")
                ),
                new State("9",
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 12, shootAngle: 30, projectilePropsId: 1, cooldownMS: 500),
                    new TimedTransition(1000, "10")
                ),
                new State("10",
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 16, shootAngle: 22, projectilePropsId: 1, fixedAngle: -120, cooldownMS: 500),
                    new TimedTransition(1000, "11")
                ),
                new State("11",
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 4, fixedAngle: -30, cooldownMS: 300),
                    new TimedTransition(300, "12")
                ),
                new State("12",
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 13, shootAngle: 10, projectilePropsId: 4, fixedAngle: -60, cooldownMS: 300),
                    new TimedTransition(300, "13")
                ),
                new State("13",
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 19, shootAngle: 10, projectilePropsId: 4, fixedAngle: -90, cooldownMS: 300),
                    new TimedTransition(300, "14")
                ),
                new State("14",
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 4, fixedAngle: 150, cooldownMS: 300),
                    new TimedTransition(300, "15")
                ),
                new State("15",
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 13, shootAngle: 10, projectilePropsId: 4, fixedAngle: 120, cooldownMS: 300),
                    new TimedTransition(300, "16")
                ),
                new State("16",
                    new HpLessTransition(0.9f, "17"),
                    new Shoot(20, count: 19, shootAngle: 10, projectilePropsId: 4, fixedAngle: 90, cooldownMS: 300),
                    new TimedTransition(300, "11")
                ),
                new State("17",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                    new Taunt("Awaken, my dear puppet. Hunt them down!"),
                    new State("01",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 500),
                        new TimedTransition(500, "02")
                    ),
                    new State("02",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "03")
                    ),
                    new State("03",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "04")
                    ),
                    new State("04",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "05")
                    ),
                    new State("05",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "06")
                    ),
                    new State("06",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "07")
                    ),
                    new State("07",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "08")
                    ),
                    new State("08",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "09")
                    ),
                    new State("09",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "010")
                    ),
                    new State("010",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "011")
                    ),
                    new State("011",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "012")
                    ),
                    new State("012",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "013")
                    ),
                    new State("013",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "014")
                    ),
                    new State("014",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "015")
                    ),
                    new State("015",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "016")
                    ),
                    new State("016",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "017")
                    ),
                    new State("017",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "018")
                    ),
                    new State("018",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "01")
                    ),
                    new Order(50, "Encore Huntress Statue", "2"),
                    new EntitiesNotWithinTransition(50, "18", "Encore Huntress", "Encore Huntress Statue")
                ),
                new State("18",
                    new HpLessTransition(0.7f, "19"),
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 0),
                    new Taunt("How dare you destroy my prized puppet! You shall pay for this with your life!"),
                    new Shoot(15, count: 12, shootAngle: 30, projectilePropsId: 3, cooldownMS: 1250),
                    new Shoot(15, count: 3, shootAngle: 12, projectilePropsId: 4, predictive: 0.07f, cooldownMS: 750,
                        targeted: true)
                ),
                new State("19",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                    new Taunt("Awaken, my dear puppet. Fear its blades"),
                    new State("0111",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 500),
                        new TimedTransition(500, "0211")
                    ),
                    new State("0211",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "0311")
                    ),
                    new State("0311",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "0411")
                    ),
                    new State("0411",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "0511")
                    ),
                    new State("0511",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "0611")
                    ),
                    new State("0611",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "0711")
                    ),
                    new State("0711",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "0811")
                    ),
                    new State("0811",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "0911")
                    ),
                    new State("0911",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "01011")
                    ),
                    new State("01011",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "01111")
                    ),
                    new State("01111",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "01211")
                    ),
                    new State("01211",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "01311")
                    ),
                    new State("01311",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "01411")
                    ),
                    new State("01411",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "01511")
                    ),
                    new State("01511",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "01611")
                    ),
                    new State("01611",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "01711")
                    ),
                    new State("01711",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "01811")
                    ),
                    new State("01811",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "0111")
                    ),
                    new Order(50, "Encore Trickster Statue", "2"),
                    new EntitiesNotWithinTransition(50, "20", "Encore Trickster", "Encore Trickster Statue",
                        "Puppet Clone")
                ),
                new State("20",
                    new HpLessTransition(0.35f, "27"),
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new Taunt("No! You will suffer for destroying my precious puppets!"),
                    new TimedTransition(1, "21")
                ),
                new State("21",
                    new HpLessTransition(0.35f, "27"),
                    new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 4, fixedAngle: -30, cooldownMS: 300),
                    new TimedTransition(300, "22")
                ),
                new State("22",
                    new HpLessTransition(0.35f, "27"),
                    new Shoot(20, count: 13, shootAngle: 10, projectilePropsId: 4, fixedAngle: -60, cooldownMS: 300),
                    new TimedTransition(300, "23")
                ),
                new State("23",
                    new HpLessTransition(0.35f, "27"),
                    new Shoot(20, count: 19, shootAngle: 10, projectilePropsId: 4, fixedAngle: -90, cooldownMS: 300),
                    new TimedTransition(300, "24")
                ),
                new State("24",
                    new HpLessTransition(0.35f, "27"),
                    new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 4, fixedAngle: 150, cooldownMS: 300),
                    new TimedTransition(300, "25")
                ),
                new State("25",
                    new HpLessTransition(0.35f, "27"),
                    new Shoot(20, count: 13, shootAngle: 10, projectilePropsId: 4, fixedAngle: 120, cooldownMS: 300),
                    new TimedTransition(300, "26")
                ),
                new State("26",
                    new HpLessTransition(0.35f, "27"),
                    new Shoot(20, count: 19, shootAngle: 10, projectilePropsId: 4, fixedAngle: 90, cooldownMS: 300),
                    new TimedTransition(300, "21")
                ),
                new State("27",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                    new Taunt(
                        "Awaken, my dear puppets, and avenge your fallen brothers. Destroy these so-called heroes, leave them to rot here and become one with the dust."),
                    new State("20111",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 500),
                        new TimedTransition(500, "20211")
                    ),
                    new State("20211",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "20311")
                    ),
                    new State("20311",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "20411")
                    ),
                    new State("20411",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "20511")
                    ),
                    new State("20511",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "20611")
                    ),
                    new State("20611",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "20711")
                    ),
                    new State("20711",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "20811")
                    ),
                    new State("20811",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "20911")
                    ),
                    new State("20911",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "201011")
                    ),
                    new State("201011",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "201111")
                    ),
                    new State("201111",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "201211")
                    ),
                    new State("201211",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "201311")
                    ),
                    new State("201311",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "201411")
                    ),
                    new State("201411",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "201511")
                    ),
                    new State("201511",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "201611")
                    ),
                    new State("201611",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, cooldownMS: 5000),
                        new TimedTransition(500, "201711")
                    ),
                    new State("201711",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 50, cooldownMS: 5000),
                        new TimedTransition(500, "201811")
                    ),
                    new State("201811",
                        new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 10, cooldownMS: 5000),
                        new TimedTransition(500, "20111")
                    ),
                    new Order(50, "Confuse Puppet Statue", "2"),
                    new Order(50, "Bleed Puppet Statue", "2"),
                    new EntitiesNotWithinTransition(50, "28", "Confuse Puppet Statue", "Confuse Puppet",
                        "Bleed Puppet Statue", "Bleed Puppet")
                ),
                new State("28",
                    new Taunt(
                        "I will rend your souls from your bodies and turn you into my puppet slaves when this is over!"),
                    new AOE(5, 120, 3000, 20),
                    new Shoot(20, count: 12, shootAngle: 30, projectilePropsId: 1, cooldownMS: 350),
                    new Shoot(20, projectilePropsId: 4, predictive: 0.09f, cooldownMS: 500, targeted: true),
                    new State("29",
                        new HpLessTransition(0.05f, "49"),
                        new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                        new Shoot(25, projectilePropsId: 2, cooldownMS: 200),
                        new TimedTransition(100, "30")
                    ),
                    new State("30",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 3, shootAngle: 8, projectilePropsId: 2, fixedAngle: -8, cooldownMS: 200),
                        new TimedTransition(100, "31")
                    ),
                    new State("31",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 5, shootAngle: 8, projectilePropsId: 2, fixedAngle: -16, cooldownMS: 200),
                        new TimedTransition(100, "32")
                    ),
                    new State("32",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 7, shootAngle: 8, projectilePropsId: 2, fixedAngle: -24, cooldownMS: 200),
                        new TimedTransition(100, "33")
                    ),
                    new State("33",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 9, shootAngle: 8, projectilePropsId: 2, fixedAngle: -32, cooldownMS: 200),
                        new TimedTransition(2000, "34")
                    ),
                    new State("34",
                        new HpLessTransition(0.05f, "49"),
                        new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                        new Shoot(25, projectilePropsId: 2, fixedAngle: 90, cooldownMS: 200),
                        new TimedTransition(100, "35")
                    ),
                    new State("35",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 3, shootAngle: 8, projectilePropsId: 2, fixedAngle: 82, cooldownMS: 200),
                        new TimedTransition(100, "36")
                    ),
                    new State("36",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 5, shootAngle: 8, projectilePropsId: 2, fixedAngle: 74, cooldownMS: 200),
                        new TimedTransition(100, "37")
                    ),
                    new State("37",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 7, shootAngle: 8, projectilePropsId: 2, fixedAngle: 66, cooldownMS: 200),
                        new TimedTransition(100, "38")
                    ),
                    new State("38",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 9, shootAngle: 8, projectilePropsId: 2, fixedAngle: 58, cooldownMS: 200),
                        new TimedTransition(2000, "39")
                    ),
                    new State("39",
                        new HpLessTransition(0.05f, "49"),
                        new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                        new Shoot(25, projectilePropsId: 2, fixedAngle: 180, cooldownMS: 200),
                        new TimedTransition(100, "40")
                    ),
                    new State("40",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 3, shootAngle: 8, projectilePropsId: 2, fixedAngle: 172, cooldownMS: 200),
                        new TimedTransition(100, "41")
                    ),
                    new State("41",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 5, shootAngle: 8, projectilePropsId: 2, fixedAngle: 164, cooldownMS: 200),
                        new TimedTransition(100, "42")
                    ),
                    new State("42",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 7, shootAngle: 8, projectilePropsId: 2, fixedAngle: 156, cooldownMS: 200),
                        new TimedTransition(100, "43")
                    ),
                    new State("43",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 9, shootAngle: 8, projectilePropsId: 2, fixedAngle: 148, cooldownMS: 200),
                        new TimedTransition(2000, "44")
                    ),
                    new State("44",
                        new HpLessTransition(0.05f, "49"),
                        new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                        new Shoot(25, projectilePropsId: 2, fixedAngle: 270, cooldownMS: 200),
                        new TimedTransition(100, "45")
                    ),
                    new State("45",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 3, shootAngle: 8, projectilePropsId: 2, fixedAngle: 262, cooldownMS: 200),
                        new TimedTransition(100, "46")
                    ),
                    new State("46",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 5, shootAngle: 8, projectilePropsId: 2, fixedAngle: 254, cooldownMS: 200),
                        new TimedTransition(100, "47")
                    ),
                    new State("47",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 7, shootAngle: 8, projectilePropsId: 2, fixedAngle: 246, cooldownMS: 200),
                        new TimedTransition(100, "48")
                    ),
                    new State("48",
                        new HpLessTransition(0.05f, "49"),
                        new Shoot(25, count: 9, shootAngle: 8, projectilePropsId: 2, fixedAngle: 238, cooldownMS: 200),
                        new TimedTransition(2000, "29")
                    )
                ),
                new State("49",
                    new Flash(0xD3D3D3, 2, 15),
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                    new Taunt("I don't understand it wasn't supposed to end this way. Noooo!!!"),
                    new Shoot(50, count: 12, shootAngle: 30, projectilePropsId: 3, coolDownOffset: 3500, cooldownMS: 9999),
                    new TimedTransition(4000, "50")
                ),
                new State("50",
                    new Suicide(killed: true)
                )
            )
        );
}
