using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("lod Ivory Wyvern")]
    public static State LodIvoryWyvern =>
        new(
            new ScaleHP(15),
            new HpLessTransition(0.05f, "45"),
            new TransformOnDeath("lod Ivory Loot"),
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new EntityWithinTransition("2", radius: 5)
            ),
            new State("2",
                new Taunt(
                    "Thank you adventurer, you have freed the souls of the four dragons so that i may consume their powers."),
                new TimedTransition(4000, "3")
            ),
            new State("3",
                new Taunt(
                    "i owe you much, but i cannot let you leave. These walls will make a fine graveyard for your bones."),
                new TimedTransition(4000, "4")
            ),
            new State("4",
                new Taunt("Behold the glory of my true powers..."),
                new TossObject("lod Mirror Wyvern1", 4, 180, cooldownMS: 10000),
                new TossObject("lod Mirror Wyvern2", 8, 180, cooldownMS: 10000),
                new TossObject("lod Mirror Wyvern3", 4, 0, cooldownMS: 10000),
                new TossObject("lod Mirror Wyvern4", 8, 0, cooldownMS: 10000),
                new TimedTransition(500, "5")
            ),
            new State("5",
                new MoveLine(3.51f, 90, 1),
                new TimedTransition(2000, "6")
            ),
            new State("6",
                new HpLessTransition(0.8f, "19"),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new State("7",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new MoveTo(18, 5.5f, 4.62f),
                    new TimedTransition(2000, "8")
                ),
                new State("8",
                    new Shoot(20, cooldownMS: 200, targeted: true),
                    new TimedTransition(1600, "9")
                ),
                new State("9",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new MoveTo(22, 5.5f, 4.62f),
                    new TimedTransition(2000, "10")
                ),
                new State("10",
                    new Shoot(20, cooldownMS: 200, targeted: true),
                    new TimedTransition(1600, "11")
                ),
                new State("11",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new MoveTo(12, 5.5f, 4.62f),
                    new TimedTransition(2000, "12")
                ),
                new State("12",
                    new Shoot(20, cooldownMS: 200, targeted: true),
                    new TimedTransition(1600, "13")
                ),
                new State("13",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new MoveTo(6, 5.5f, 4.62f),
                    new TimedTransition(2000, "14")
                ),
                new State("14",
                    new Shoot(20, cooldownMS: 200, targeted: true),
                    new TimedTransition(1600, "15")
                ),
                new State("15",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new MoveTo(2, 5.5f, 4.62f),
                    new TimedTransition(2000, "16")
                ),
                new State("16",
                    new Shoot(20, cooldownMS: 200, targeted: true),
                    new TimedTransition(1600, "17")
                ),
                new State("17",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new MoveTo(12, 5.5f, 4.62f),
                    new TimedTransition(2000, "18")
                ),
                new State("18",
                    new Shoot(20, cooldownMS: 200, targeted: true),
                    new TimedTransition(1600, "7")
                )
            ),
            new State("19",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Taunt("My magic can no longer sustain my mirrors. What have you done?!"),
                new Order(99, "lod Mirror Wyvern1", "Despawn"),
                new Order(99, "lod Mirror Wyvern2", "Despawn"),
                new Order(99, "lod Mirror Wyvern3", "Despawn"),
                new Order(99, "lod Mirror Wyvern4", "Despawn"),
                new MoveTo(12, 5, 4.62f),
                new TimedTransition(4000, "20")
            ),
            new State("20",
                new HpLessTransition(0.6f, "28"),
                new Shoot(10, count: 11, shootAngle: 15, fixedAngle: 15, cooldownMS: 1500),
                new State("21",
                    new MoveTo(18, 5, 4.62f),
                    new TimedTransition(2000, "22")
                ),
                new State("22",
                    new MoveTo(22, 5, 4.62f),
                    new TimedTransition(2000, "23")
                ),
                new State("23",
                    new MoveTo(12, 5, 4.62f),
                    new TimedTransition(4000, "24")
                ),
                new State("24",
                    new MoveTo(6, 5, 4.62f),
                    new TimedTransition(2000, "25")
                ),
                new State("25",
                    new MoveTo(2, 5, 4.62f),
                    new TimedTransition(2000, "26")
                ),
                new State("26",
                    new MoveTo(12, 5, 4.62f),
                    new TimedTransition(4000, "21")
                )
            ),
            new State("28",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new ReturnToSpawn(6.29f, 0),
                new TimedTransition(5000, "29")
            ),
            new State("29",
                new TossObject("lod Red Soul Flame", 4, 0, cooldownMS: 20000),
                new TossObject("lod Blue Soul Flame", 8, 180, cooldownMS: 20000),
                new TossObject("lod Green Soul Flame", 4, 180, cooldownMS: 20000),
                new TossObject("lod Black Soul Flame", 8, 0, cooldownMS: 20000),
                new EntityWithinTransition("30", "lod Red Soul Flame", 20)
            ),
            new State("30",
                new EntitiesNotWithinTransition(20, "31", "lod Red Soul Flame", "lod Blue Soul Flame",
                    "lod Green Soul Flame", "lod Black Soul Flame")
            ),
            new State("31",
                new Taunt("So you wish to fight your fate? Alright then, I will not hold back any longer."),
                new MoveTo(12.5f, 17.5f, 4.62f),
                new TimedTransition(6000, "33")
            ),
            new State("33",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 0),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: -36, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: 54, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: 144, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: 234, cooldownMS: 1000),
                new TimedTransition(500, "34")
            ),
            new State("34",
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: 54, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: 144, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: 234, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: -36, cooldownMS: 1000),
                new TimedTransition(500, "35")
            ),
            new State("35",
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: 144, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: 234, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: -36, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: 54, cooldownMS: 1000),
                new TimedTransition(500, "36")
            ),
            new State("36",
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: 234, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: -36, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: 54, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: 144, cooldownMS: 1000),
                new TimedTransition(500, "37")
            ),
            new State("37",
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: -36, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: 54, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: 144, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: 234, cooldownMS: 1000),
                new TimedTransition(500, "38")
            ),
            new State("38",
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: 54, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: 144, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: 234, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: -36, cooldownMS: 1000),
                new TimedTransition(500, "39")
            ),
            new State("39",
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: 144, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: 234, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: -36, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: 54, cooldownMS: 1000),
                new TimedTransition(500, "40")
            ),
            new State("40",
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: 234, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: -36, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: 54, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: 144, cooldownMS: 1000),
                new TimedTransition(500, "41")
            ),
            new State("41",
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 1, fixedAngle: -36, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 2, fixedAngle: 54, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 3, fixedAngle: 144, cooldownMS: 1000),
                new Shoot(10, count: 5, shootAngle: 18, projectilePropsId: 4, fixedAngle: 234, cooldownMS: 1000),
                new TimedTransition(500, "42")
            ),
            new State("42",
                new TossObject("lod White Dragon Orb", 10, 45, cooldownMS: 9999),
                new TossObject("lod White Dragon Orb", 10, 135, cooldownMS: 9999),
                new TossObject("lod White Dragon Orb", 10, 225, cooldownMS: 9999),
                new TossObject("lod White Dragon Orb", 10, 315, cooldownMS: 9999),
                new TimedTransition(500, "43")
            ),
            new State("43",
                new HpLessTransition(0.4f, "44"),
                new Shoot(20, projectilePropsId: 1, cooldownMS: 500, targeted: true)
            ),
            new State("44",
                new Follow(3.51f, 0, 10, cooldownMS: 0, followTimeMS: 6000, restTimeMS: 3000),
                new Shoot(20, count: 15, shootAngle: 12, cooldownMS: 2000, targeted: true),
                new Shoot(20, projectilePropsId: 1, cooldownMS: 3000, targeted: true)
            ),
            new State("45",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Taunt(
                    "You may have beaten me this time, but i will find a way to leave this place! And on that day, you will suffer greatly...",
                    range: 15),
                new Decay(4000)
            )
        );

    [CharacterBehavior("lod Mirror Wyvern1")]
    public static State LodMirrorWyvern1 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("Shoot1",
                new Shoot(20, cooldownMS: 200, targeted: true),
                new TimedTransition(1600, "Order1")
            ),
            new State("Order1",
                new Order(99, "lod Mirror Wyvern2", "1")
            ),
            new State("1",
                new TimedTransition(2000, "Shoot1")
            ),
            new State("Despawn",
                new Decay(1000)
            )
        );

    [CharacterBehavior("lod Mirror Wyvern2")]
    public static State LodMirrorWyvern2 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("Waiting"),
            new State("1",
                new TimedTransition(2000, "Shoot1")
            ),
            new State("Shoot1",
                new Shoot(20, cooldownMS: 200, targeted: true),
                new TimedTransition(1600, "Order1")
            ),
            new State("Order1",
                new Order(99, "lod Mirror Wyvern1", "1")
            ),
            new State("Despawn",
                new Decay(1000)
            )
        );

    [CharacterBehavior("lod Mirror Wyvern3")]
    public static State LodMirrorWyvern3 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("Shoot1",
                new Shoot(20, cooldownMS: 200, targeted: true),
                new TimedTransition(1600, "Order1")
            ),
            new State("Order1",
                new Order(99, "lod Mirror Wyvern4", "1")
            ),
            new State("1",
                new TimedTransition(2000, "Shoot1")
            ),
            new State("Despawn",
                new Decay(1000)
            )
        );

    [CharacterBehavior("lod Mirror Wyvern4")]
    public static State LodMirrorWyvern4 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("Waiting"),
            new State("1",
                new TimedTransition(2000, "Shoot1")
            ),
            new State("Shoot1",
                new Shoot(20, cooldownMS: 200, targeted: true),
                new TimedTransition(1600, "Order1")
            ),
            new State("Order1",
                new Order(99, "lod Mirror Wyvern3", "1")
            ),
            new State("Despawn",
                new Decay(1000)
            )
        );

    [CharacterBehavior("lod Red Soul Flame")]
    public static State LodRedSoulFlame =>
        new(
            new State("Taunt",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(5000, "Start_Shoot")
            ),
            new State("Start_Shoot",
                new Shoot(8, count: 6, shootAngle: 30, cooldownMS: 500, targeted: true),
                new SetAltTexture(0, 3, 500, loop: true)
            )
        );

    [CharacterBehavior("lod Blue Soul Flame")]
    public static State LodBlueSoulFlame =>
        new(
            new State("Taunt",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(5000, "Start_Shoot")
            ),
            new State("Start_Shoot",
                new Shoot(8, count: 6, shootAngle: 30, cooldownMS: 500, targeted: true),
                new SetAltTexture(0, 3, 500, loop: true)
            )
        );

    [CharacterBehavior("lod Green Soul Flame")]
    public static State LodGreenSoulFlame =>
        new(
            new State("Taunt",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(5000, "Start_Shoot")
            ),
            new State("Start_Shoot",
                new Shoot(8, count: 6, shootAngle: 30, cooldownMS: 500, targeted: true),
                new SetAltTexture(0, 3, 500, loop: true)
            )
        );

    [CharacterBehavior("lod Black Soul Flame")]
    public static State LodBlackSoulFlame =>
        new(
            new State("Taunt",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(5000, "Start_Shoot")
            ),
            new State("Start_Shoot",
                new Shoot(8, count: 6, shootAngle: 30, cooldownMS: 500, targeted: true),
                new SetAltTexture(0, 3, 500, loop: true)
            )
        );

    [CharacterBehavior("lod White Dragon Orb")]
    public static State LodWhiteDragonOrb =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new EntityNotWithinTransition("despawn", "lod Ivory Wyvern", 30),
            new State("shoot1",
                new Shoot(10, count: 12, shootAngle: 30, fixedAngle: 15, rotateAngle: 45, cooldownMS: 750)
            ),
            new State("despawn",
                new Decay(1000)
            )
        );

    [CharacterBehavior("lod Ivory Loot")]
    public static State LodIvoryLoot =>
        new(
            new DropPortalOnDeath("Realm Portal"),
            new LootDrop(
                new TierLoot(4, ItemType.Ability, 0.125f, 0.01f),
                new TierLoot(12, ItemType.Weapon, 0.0312f, 0.01f),
                new TierLoot(13, ItemType.Armor, 0.0312f, 0.01f),
                new ItemLoot("Large Ivory Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Small Ivory Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Wine Cellar Incantation", 0.05f, 0.01f),
                new TierLoot(2, ItemType.Potion, 1, 0.01f)
            ),
            new ScaleHP(15),
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 5000)
        );
}
