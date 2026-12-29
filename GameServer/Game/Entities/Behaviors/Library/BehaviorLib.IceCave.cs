using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Big Yeti")]
    public static State BigYeti =>
        new(
            new State("geticey",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("leggo", radius: 8)
            ),
            new State("leggo",
                new Follow(2.4f, 1, 8, cooldownMS: 0),
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Taunt("MRRRRRRTTTTTT!", probability: 0.5f, range: 15),
                new Taunt("Mwruuuu!", probability: 0.25f, range: 15),
                new Flash(0xFF0000, 2, 18),
                new Spawn("Mini Yeti", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4)
            )
        );

    [CharacterBehavior("Mini Yeti")]
    public static State MiniYeti =>
        new(
            new Flash(0xFF0000, 2, 6),
            new Orbit(2.4f, 3, 20, target: "Big Yeti", speedVariance: 0.56f, radiusVariance: 0.03f),
            new Shoot(8.4f, predictive: 1, cooldownMS: 1750, targeted: true),
            new Shoot(8.4f, cooldownMS: 1200, targeted: true)
        );

    [CharacterBehavior("Snow Bat Mama")]
    public static State SnowBatMama =>
        new(
            new State("geticey",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("leggo", radius: 8)
            ),
            new State("leggo",
                new Follow(2.96f, 1, 8, cooldownMS: 0),
                new Shoot(8.4f, predictive: 1, cooldownMS: 2750, targeted: true),
                new Shoot(8.4f, projectilePropsId: 1, cooldownMS: 2300, targeted: true),
                new Shoot(8.4f, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(8.4f, projectilePropsId: 3, cooldownMS: 1250, targeted: true),
                new Spawn("Snow Bat", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4)
            )
        );

    [CharacterBehavior("Snow Bat")]
    public static State SnowBat =>
        new(
            new Wander(2.96f),
            new Shoot(8.4f, cooldownMS: 400, targeted: true) // They don't move, so it leaves a trail
        );

    [CharacterBehavior("ic boss spawner live")]
    public static State IcBossSpawnerLive =>
        new(
            new DropPortalOnDeath("Inner Sanctum Portal"),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("waiting",
                new EntityWithinTransition("awake", radius: 1000)
            ),
            new State("awake",
                new Taunt("..kill the large ones....open the way....they are meaningless....", range: 15),
                new EntitiesNotWithinTransition(1000, "suicide", "Big Yeti", "Snow Bat Mama")
            ),
            new State("suicide",
                new Taunt("Innocent souls. So delicious. You have sated me. Now come, I shall give you your reward.",
                    range: 15),
                new TimedTransition(0, "suicide2")
            ),
            new State("suicide2",
                new Suicide()
            )
        );

    [CharacterBehavior("ic boss manager")]
    public static State IcBossManager =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
        );

    [CharacterBehavior("ic Esben the Unwilling")]
    public static State IcEsbenTheUnwilling =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Potion of Dexterity", 1, 0.005f),
                new ItemLoot("Potion of Wisdom", 0.5f, 0.005f),
                new ItemLoot("Staff of Esben", 0.005f, 0.01f),
                new ItemLoot("Skullish Remains of Esben", 0.005f, 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new ScaleHP(20),
            new HpLessTransition(0.1f, "die"),
            new State("start",
                new EntityWithinTransition("idle", radius: 50)
            ),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Order(100, "ic boss purifier generator", "spawn crosses"),
                new TimedTransition(0, "guarded")
            ),
            new State("guarded",
                new Taunt("Ah fresh meat. I must thank you for the souls...", range: 15),
                new Taunt("Icicles, rend their flesh!", range: 15),
                new SetAltTexture(0),
                new Orbit(1.29f, 1, 10, target: "ic boss manager", speedVariance: 0.06f, radiusVariance: 0.01f),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntitiesNotWithinTransition(20, "cross lost", "ic boss purifier"),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: -30, coolDownOffset: 3000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 60, coolDownOffset: 3000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 150, coolDownOffset: 3000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 240, coolDownOffset: 3000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 15, coolDownOffset: 4000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 105, coolDownOffset: 4000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 195, coolDownOffset: 4000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 285, coolDownOffset: 4000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: -30, coolDownOffset: 5000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 60, coolDownOffset: 5000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 150, coolDownOffset: 5000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 240, coolDownOffset: 5000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 15, coolDownOffset: 6000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 105, coolDownOffset: 6000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 195, coolDownOffset: 6000,
                    cooldownMS: 15000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 285, coolDownOffset: 6000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: -5, coolDownOffset: 8000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 85, coolDownOffset: 8000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 175, coolDownOffset: 8000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 265, coolDownOffset: 8000,
                    cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 330, coolDownOffset: 8000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 30, coolDownOffset: 8000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 60, coolDownOffset: 8000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 120, coolDownOffset: 8000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 150, coolDownOffset: 8000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 210, coolDownOffset: 8000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 240, coolDownOffset: 8000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 300, coolDownOffset: 8000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, coolDownOffset: 9000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 90, coolDownOffset: 9000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 180, coolDownOffset: 9000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 270, coolDownOffset: 9000, cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 325, coolDownOffset: 9000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 25, coolDownOffset: 9000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 55, coolDownOffset: 9000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 115, coolDownOffset: 9000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 145, coolDownOffset: 9000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 205, coolDownOffset: 9000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 235, coolDownOffset: 9000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 295, coolDownOffset: 9000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: -5, coolDownOffset: 11000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 85, coolDownOffset: 11000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 175, coolDownOffset: 11000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 265, coolDownOffset: 11000,
                    cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 330, coolDownOffset: 11000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 30, coolDownOffset: 11000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 60, coolDownOffset: 11000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 120, coolDownOffset: 11000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 150, coolDownOffset: 11000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 210, coolDownOffset: 11000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 240, coolDownOffset: 11000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 300, coolDownOffset: 11000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, coolDownOffset: 12000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 90, coolDownOffset: 12000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 180, coolDownOffset: 12000, cooldownMS: 15000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 270, coolDownOffset: 12000, cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 325, coolDownOffset: 12000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 25, coolDownOffset: 12000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 55, coolDownOffset: 12000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 115, coolDownOffset: 12000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 145, coolDownOffset: 12000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 205, coolDownOffset: 12000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 235, coolDownOffset: 12000,
                    cooldownMS: 15000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 295, coolDownOffset: 12000,
                    cooldownMS: 15000)
            ),
            new State("cross lost",
                new Taunt("LOSING....CONTROL....NOOOO", range: 15),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "A")
            ),
            new State("A",
                new SetAltTexture(2),
                new TimedTransition(250, "B")
            ),
            new State("B",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "C")
            ),
            new State("C",
                new SetAltTexture(2),
                new TimedTransition(250, "D")
            ),
            new State("D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "E")
            ),
            new State("E",
                new SetAltTexture(2),
                new TimedTransition(250, "F")
            ),
            new State("F",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "G")
            ),
            new State("G",
                new SetAltTexture(2),
                new TimedTransition(250, "H")
            ),
            new State("H",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "I")
            ),
            new State("I",
                new SetAltTexture(2),
                new TimedTransition(250, "J")
            ),
            new State("J",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "K")
            ),
            new State("K",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new SetAltTexture(1),
                new Shoot(20, count: 8, shootAngle: 45, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 6000),
                new Shoot(20, count: 10, shootAngle: 36, projectilePropsId: 1, fixedAngle: 4.5f, coolDownOffset: 2000,
                    cooldownMS: 6000),
                new Shoot(20, count: 12, shootAngle: 30, projectilePropsId: 1, fixedAngle: 7.5f, coolDownOffset: 3000,
                    cooldownMS: 6000),
                new Shoot(20, count: 14, shootAngle: 25.7143f, projectilePropsId: 1, fixedAngle: 9.6429f,
                    coolDownOffset: 4000, cooldownMS: 6000),
                new Shoot(20, count: 16, shootAngle: 22.5f, projectilePropsId: 1, fixedAngle: 11.25f,
                    coolDownOffset: 5000, cooldownMS: 6000),
                new Shoot(20, count: 18, shootAngle: 20, projectilePropsId: 1, fixedAngle: 12.5f, coolDownOffset: 6000,
                    cooldownMS: 6000),
                new Shoot(20, count: 20, shootAngle: 18, projectilePropsId: 1, fixedAngle: 13.5f, coolDownOffset: 7000,
                    cooldownMS: 6000),
                new TimedTransition(7000, "spawn minions")
            ),
            new State("spawn minions",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Order(30, "ic boss purifier generator", "spawn minion", repeat: true),
                new SetAltTexture(1),
                new TimedTransition(100, "spawn minions2")
            ),
            new State("spawn minions2",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new SetAltTexture(1),
                new EntityNotWithinTransition("exposed", "ic shielded king", 30)
            ),
            new State("exposed",
                new Orbit(2, 1, 10, target: "ic boss manager", speedVariance: 0.2f, radiusVariance: 0.2f),
                new SetAltTexture(2),
                new TimedTransition(12000, "recover")
            ),
            new State("recover",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "AA")
            ),
            new State("AA",
                new SetAltTexture(2),
                new TimedTransition(250, "BB")
            ),
            new State("BB",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "CC")
            ),
            new State("CC",
                new SetAltTexture(2),
                new TimedTransition(250, "DD")
            ),
            new State("DD",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(0),
                new TimedTransition(250, "EE")
            ),
            new State("EE",
                new SetAltTexture(2),
                new Order(30, "ic boss purifier generator", "spawn crosses", repeat: true),
                new TimedTransition(250, "FF")
            ),
            new State("FF",
                new SetAltTexture(0),
                new Orbit(1.29f, 1, 10, target: "ic boss manager", speedVariance: 0.06f, radiusVariance: 0.01f),
                new Taunt("I can barely hold on. Please. Do it.", range: 15),
                new Taunt("HAHAHAHA", range: 15),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntitiesNotWithinTransition(20, "cross lost", "ic boss purifier"),
                new Shoot(20, projectilePropsId: 1, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 10, coolDownOffset: 200, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 20, coolDownOffset: 400, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 30, coolDownOffset: 600, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 40, coolDownOffset: 800, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 50, coolDownOffset: 1000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 60, coolDownOffset: 1200, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 70, coolDownOffset: 1400, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 80, coolDownOffset: 1600, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 90, coolDownOffset: 1800, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 100, coolDownOffset: 2000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 110, coolDownOffset: 2200, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 120, coolDownOffset: 2400, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 130, coolDownOffset: 2600, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 140, coolDownOffset: 2800, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 150, coolDownOffset: 3000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 160, coolDownOffset: 3200, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 170, coolDownOffset: 3400, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 180, coolDownOffset: 3600, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 190, coolDownOffset: 3800, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 200, coolDownOffset: 4000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 210, coolDownOffset: 4200, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 220, coolDownOffset: 4400, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 230, coolDownOffset: 4600, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 240, coolDownOffset: 4800, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 250, coolDownOffset: 5000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 260, coolDownOffset: 5200, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 270, coolDownOffset: 5400, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 280, coolDownOffset: 5600, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 290, coolDownOffset: 5800, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 300, coolDownOffset: 6000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 310, coolDownOffset: 6200, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 320, coolDownOffset: 6400, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 330, coolDownOffset: 6600, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 340, coolDownOffset: 6800, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 1, fixedAngle: 350, coolDownOffset: 7000, cooldownMS: 14000),
                new Shoot(20, count: 100, shootAngle: 3.6f, fixedAngle: 2.7f, coolDownOffset: 3500, cooldownMS: 14000),
                new Taunt("Icicles, rend their flesh!", range: 15),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: -30, coolDownOffset: 8000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 60, coolDownOffset: 8000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 150, coolDownOffset: 8000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 240, coolDownOffset: 8000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 15, coolDownOffset: 9000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 105, coolDownOffset: 9000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 195, coolDownOffset: 9000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 285, coolDownOffset: 9000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: -30, coolDownOffset: 10000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 60, coolDownOffset: 10000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 150, coolDownOffset: 10000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 240, coolDownOffset: 10000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 15, coolDownOffset: 11000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 105, coolDownOffset: 11000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 195, coolDownOffset: 11000,
                    cooldownMS: 14000),
                new Shoot(20, count: 7, shootAngle: 10, projectilePropsId: 3, fixedAngle: 285, coolDownOffset: 11000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: -5, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 85, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 175, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 265, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 330, coolDownOffset: 10000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 30, coolDownOffset: 10000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 60, coolDownOffset: 10000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 120, coolDownOffset: 10000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 150, coolDownOffset: 10000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 210, coolDownOffset: 10000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 240, coolDownOffset: 10000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 300, coolDownOffset: 10000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, coolDownOffset: 11000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 90, coolDownOffset: 11000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 180, coolDownOffset: 11000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 270, coolDownOffset: 11000, cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 325, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 25, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 55, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 115, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 145, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 205, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 235, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 295, coolDownOffset: 12000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: -5, coolDownOffset: 13000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 85, coolDownOffset: 13000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 175, coolDownOffset: 13000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 265, coolDownOffset: 13000,
                    cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 330, coolDownOffset: 13000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 30, coolDownOffset: 13000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 60, coolDownOffset: 13000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 120, coolDownOffset: 13000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 150, coolDownOffset: 13000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 210, coolDownOffset: 13000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 240, coolDownOffset: 13000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 300, coolDownOffset: 13000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, coolDownOffset: 14000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 90, coolDownOffset: 14000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 180, coolDownOffset: 14000, cooldownMS: 14000),
                new Shoot(20, projectilePropsId: 2, fixedAngle: 270, coolDownOffset: 14000, cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 325, coolDownOffset: 14000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 25, coolDownOffset: 14000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 55, coolDownOffset: 14000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 115, coolDownOffset: 14000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 145, coolDownOffset: 14000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 205, coolDownOffset: 14000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 235, coolDownOffset: 14000,
                    cooldownMS: 14000),
                new Shoot(20, count: 2, shootAngle: 10, projectilePropsId: 2, fixedAngle: 295, coolDownOffset: 14000,
                    cooldownMS: 14000)
            ),
            new State("die",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 2000),
                new Taunt("You must destroy me. It is the only way to banish him.", range: 15),
                new Taunt("Noooo! Shades, come to me. Protect the cornus.", range: 15),
                new Order(100, "ic boss purifier generator", "die"),
                new SetAltTexture(3),
                new Wander(9.06f)
            )
        );

    [CharacterBehavior("ic boss purifier")]
    public static State IcBossPurifier =>
        new(
            new State(":P",
                new EntityWithinTransition(":D", radius: 5)
            ),
            new State(":D",
                new Spawn("ic Whirlwind", maxSpawnsPerReset: 1),
                new Shoot(5, predictive: 1, cooldownMS: 5000, targeted: true)
            )
        );

    [CharacterBehavior("ic Whirlwind")]
    public static State IcWhirlwind =>
        new(
            new Follow(3.51f, 1, 6, cooldownMS: 0),
            new State("shoot1",
                new Shoot(5, count: 7, shootAngle: 51.4286f, fixedAngle: 22.5f, cooldownMS: 2000),
                new TimedTransition(4000, "shoot2")
            ),
            new State("shoot2",
                new Shoot(5, count: 7, shootAngle: 51.4286f, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 2000),
                new TimedTransition(4000, "shoot1")
            )
        );

    [CharacterBehavior("ic shielded king")]
    public static State IcShieldedKing =>
        new(
            new State("idle",
                new Taunt("SKREEEEE", probability: 0.3f, range: 15),
                new Taunt("SSSSSsssSsssssss", probability: 0.3f, range: 15),
                new Follow(6.29f, 4, 10, cooldownMS: 0),
                new Shoot(20, cooldownMS: 500, targeted: true)
            )
        );

    [CharacterBehavior("ic CreepyTime")]
    public static State IcCreepyTime =>
        new(
            new Prioritize(
                new Protect(6.29f, "ic Esben the Unwilling", acquireRange: 15, protectionRange: 5),
                new Wander(6.29f)
            )
        );

    [CharacterBehavior("ic boss purifier generator")]
    public static State IcBossPurifierGenerator =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("spawn crosses",
                new Spawn("ic boss purifier", maxSpawnsPerReset: 1)
            ),
            new State("spawn minion",
                new Spawn("ic shielded king", maxSpawnsPerReset: 1)
            ),
            new State("die",
                new Spawn("ic CreepyTime", maxSpawnsPerReset: 1),
                new Decay(1000)
            )
        );
}
