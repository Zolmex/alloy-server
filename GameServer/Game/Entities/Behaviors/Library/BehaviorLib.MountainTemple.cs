using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Daichi the Fallen")]
    public static State DaichiTheFallen =>
        new(
            new DropPortalOnDeath("Realm Portal"),
            new LootDrop(
                new ItemLoot("Wand of the Fallen", 0.003f, 0.01f),
                new ItemLoot("Orb of Aether", 0.003f, 0.01f),
                new ItemLoot("Jade Storm", 0.003f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new EntityWithinTransition("moveCenter", radius: 6)
            ),
            new State("moveCenter",
                new Taunt("Ha ha, you are too late. Lord Xil will soon arrive in this realm.", range: 15),
                new MoveTo(161.5f, 15.5f, 3.51f),
                new TimedTransition(4000, "moveTR")
            ),
            new State("moveTR",
                new MoveTo(167.5f, 10.5f, 1000),
                new TimedTransition(1500, "spawnTR")
            ),
            new State("spawnTR",
                new Spawn("Fire Power", maxSpawnsPerReset: 1),
                new TimedTransition(250, "moveBR")
            ),
            new State("moveBR",
                new MoveTo(167.5f, 21.5f, 1000),
                new TimedTransition(1500, "spawnBR")
            ),
            new State("spawnBR",
                new Spawn("Earth Power", maxSpawnsPerReset: 1),
                new TimedTransition(250, "moveBL")
            ),
            new State("moveBL",
                new MoveTo(156.5f, 21.5f, 1000),
                new TimedTransition(1500, "spawnBL")
            ),
            new State("spawnBL",
                new Spawn("Water Power", maxSpawnsPerReset: 1),
                new TimedTransition(250, "moveTL")
            ),
            new State("moveTL",
                new MoveTo(156.5f, 10.5f, 1000),
                new TimedTransition(1500, "spawnTL")
            ),
            new State("spawnTL",
                new Spawn("Air Power", maxSpawnsPerReset: 1),
                new TimedTransition(250, "backToCenter")
            ),
            new State("backToCenter",
                new MoveTo(161.5f, 15.5f, 3.51f),
                new TimedTransition(4000, "fight")
            ),
            new State("fight",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new HpLessTransition(0.67f, "initiateAngy"),
                new Shoot(15, count: 16, shootAngle: 22.5f, cooldownMS: 5000, targeted: true),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 55, coolDownOffset: 200,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 65, coolDownOffset: 400,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 75, coolDownOffset: 600,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 85, coolDownOffset: 800,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 5, coolDownOffset: 1000,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 15, coolDownOffset: 1200,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 25, coolDownOffset: 1400,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 35, coolDownOffset: 1600,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 25, coolDownOffset: 1800,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 15, coolDownOffset: 2000,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 5, coolDownOffset: 2200,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 85, coolDownOffset: 2400,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 75, coolDownOffset: 2600,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 65, coolDownOffset: 2800,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 55, coolDownOffset: 3000,
                    cooldownMS: 3200),
                new TimedTransition(6400, "attackTR")
            ),
            new State("attackTR",
                new MoveTo(167.5f, 10.5f, 1000),
                new HpLessTransition(0.6f, "skipToAngy"),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -157.5f, coolDownOffset: 500,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -127.5f,
                    coolDownOffset: 1700, cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -97.5f, coolDownOffset: 2900,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -67.5f, coolDownOffset: 4100,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -37.5f, coolDownOffset: 5300,
                    cooldownMS: 9999),
                new TimedTransition(6000, "attackBL")
            ),
            new State("attackBL",
                new MoveTo(156.5f, 21.5f, 1000),
                new HpLessTransition(0.6f, "skipToAngy"),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -157.5f, coolDownOffset: 500,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -127.5f,
                    coolDownOffset: 1700, cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -97.5f, coolDownOffset: 2900,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -67.5f, coolDownOffset: 4100,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -37.5f, coolDownOffset: 5300,
                    cooldownMS: 9999),
                new TimedTransition(6000, "attackTL")
            ),
            new State("attackTL",
                new MoveTo(156.5f, 10.5f, 1000),
                new HpLessTransition(0.6f, "skipToAngy"),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -157.5f, coolDownOffset: 500,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -127.5f,
                    coolDownOffset: 1700, cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -97.5f, coolDownOffset: 2900,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -67.5f, coolDownOffset: 4100,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -37.5f, coolDownOffset: 5300,
                    cooldownMS: 9999),
                new TimedTransition(6000, "attackBR")
            ),
            new State("attackBR",
                new MoveTo(167.5f, 21.5f, 1000),
                new HpLessTransition(0.6f, "skipToAngy"),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -157.5f, coolDownOffset: 500,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -127.5f,
                    coolDownOffset: 1700, cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -97.5f, coolDownOffset: 2900,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -67.5f, coolDownOffset: 4100,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -37.5f, coolDownOffset: 5300,
                    cooldownMS: 9999),
                new TimedTransition(6000, "backToCenter")
            ),
            new State("skipToAngy",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new MoveTo(161.5f, 15.5f, 3.51f),
                new TimedTransition(3500, "initiateAngy")
            ),
            new State("initiateAngy",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Flash(0x0000FF, 0.66, 3),
                new Taunt("Fear my wrath!", range: 15),
                new Shoot(15, count: 16, shootAngle: 22.5f, cooldownMS: 5000, targeted: true),
                new TimedTransition(2000, "angy")
            ),
            new State("angy",
                new Shoot(15, count: 16, shootAngle: 22.5f, cooldownMS: 4000, targeted: true),
                new Shoot(15, count: 3, shootAngle: 10, projectilePropsId: 7, cooldownMS: 4000, targeted: true),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: -6, cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: -6, coolDownOffset: 200,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 174, coolDownOffset: 200,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 114, coolDownOffset: 400,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 314, coolDownOffset: 400,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 31.5f, coolDownOffset: 600,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 211.5f, coolDownOffset: 600,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: -6, coolDownOffset: 800,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 174, coolDownOffset: 800,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 94, coolDownOffset: 1000,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 274, coolDownOffset: 1000,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 14, coolDownOffset: 1200,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 194, coolDownOffset: 1200,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 54, coolDownOffset: 1400,
                    cooldownMS: 1600),
                new Shoot(15, count: 2, shootAngle: 12, projectilePropsId: 6, fixedAngle: 234, coolDownOffset: 1400,
                    cooldownMS: 1600),
                new HpLessTransition(0.4f, "elements"),
                new TimedTransition(4800, "order")
            ),
            new State("order",
                new Taunt("Fear my elements!", range: 15),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Order(15, "Fire Power", "initiate", repeat: true),
                new Order(15, "Air Power", "initiate", repeat: true),
                new Order(15, "Water Power", "initiate", repeat: true),
                new Order(15, "Earth Power", "initiate", repeat: true),
                new TimedTransition(8000, "orderAgain")
            ),
            new State("orderAgain",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Order(15, "Fire Power", "sleepy", repeat: true),
                new Order(15, "Air Power", "sleepy", repeat: true),
                new Order(15, "Water Power", "sleepy", repeat: true),
                new Order(15, "Earth Power", "sleepy", repeat: true),
                new TimedTransition(2000, "angy")
            ),
            new State("elements",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Order(15, "Fire Power", "spawn", repeat: true),
                new Order(15, "Air Power", "spawn", repeat: true),
                new Order(15, "Water Power", "spawn", repeat: true),
                new Order(15, "Earth Power", "spawn", repeat: true)
            ),
            new State("increaseSize",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ChangeSize(20, 200)
            ),
            new State("noBreak",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Order(15, "Fire Power", "sleepy", repeat: true),
                new Order(15, "Air Power", "sleepy", repeat: true),
                new Order(15, "Water Power", "sleepy", repeat: true),
                new Order(15, "Earth Power", "sleepy", repeat: true),
                new TimedTransition(250, "fightAgain")
            ),
            new State("fightAgain",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new Spawn("chasingHorror", cooldownMs: 2000, cooldownOffsetMs: 2000, maxSpawnsPerReset: 1),
                new Shoot(15, count: 16, shootAngle: 22.5f, cooldownMS: 5000, targeted: true),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 55, coolDownOffset: 200,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 65, coolDownOffset: 400,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 75, coolDownOffset: 600,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 85, coolDownOffset: 800,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 5, coolDownOffset: 1000,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 15, coolDownOffset: 1200,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 25, coolDownOffset: 1400,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 35, coolDownOffset: 1600,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 25, coolDownOffset: 1800,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 15, coolDownOffset: 2000,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 5, coolDownOffset: 2200,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 85, coolDownOffset: 2400,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 75, coolDownOffset: 2600,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 65, coolDownOffset: 2800,
                    cooldownMS: 3200),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 55, coolDownOffset: 3000,
                    cooldownMS: 3200),
                new TimedTransition(6400, "attackTRTwo")
            ),
            new State("attackTRTwo",
                new MoveTo(167.5f, 10.5f, 1000),
                new HpLessTransition(0.1f, "backToCenterTwo"),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -157.5f, coolDownOffset: 500,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -127.5f,
                    coolDownOffset: 1700, cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -97.5f, coolDownOffset: 2900,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -67.5f, coolDownOffset: 4100,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 2, fixedAngle: -37.5f, coolDownOffset: 5300,
                    cooldownMS: 9999),
                new TimedTransition(6000, "attackBLTwo")
            ),
            new State("attackBLTwo",
                new MoveTo(156.5f, 21.5f, 1000),
                new HpLessTransition(0.1f, "backToCenterTwo"),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -157.5f, coolDownOffset: 500,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -127.5f,
                    coolDownOffset: 1700, cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -97.5f, coolDownOffset: 2900,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -67.5f, coolDownOffset: 4100,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 4, fixedAngle: -37.5f, coolDownOffset: 5300,
                    cooldownMS: 9999),
                new TimedTransition(6000, "attackTLTwo")
            ),
            new State("attackTLTwo",
                new MoveTo(156.5f, 10.5f, 1000),
                new HpLessTransition(0.1f, "backToCenterTwo"),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -157.5f, coolDownOffset: 500,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -127.5f,
                    coolDownOffset: 1700, cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -97.5f, coolDownOffset: 2900,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -67.5f, coolDownOffset: 4100,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 3, fixedAngle: -37.5f, coolDownOffset: 5300,
                    cooldownMS: 9999),
                new TimedTransition(6000, "attackBRTwo")
            ),
            new State("attackBRTwo",
                new MoveTo(167.5f, 21.5f, 1000),
                new HpLessTransition(0.1f, "backToCenterTwo"),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -157.5f, coolDownOffset: 500,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -127.5f,
                    coolDownOffset: 1700, cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -97.5f, coolDownOffset: 2900,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -67.5f, coolDownOffset: 4100,
                    cooldownMS: 9999),
                new Shoot(15, count: 22, shootAngle: 15, projectilePropsId: 5, fixedAngle: -37.5f, coolDownOffset: 5300,
                    cooldownMS: 9999),
                new TimedTransition(6000, "backToCenterTwo")
            ),
            new State("backToCenterTwo",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new MoveTo(161.5f, 15.5f, 3.51f),
                new TimedTransition(4000, "fightAgain")
            )
        );

    [CharacterBehavior("chasingHorror")]
    public static State ChasingHorror =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Follow(4.07f, 5, 10, cooldownMS: 0),
                new TimedTransition(1500, "shootAndDecay")
            ),
            new State("shootAndDecay",
                new Shoot(15, cooldownMS: 2000, targeted: true),
                new Decay(1)
            )
        );

    [CharacterBehavior("Fire Power")]
    public static State FirePower =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            ),
            new State("initiate",
                new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 1, rotateAngle: 10, coolDownOffset: 500,
                    cooldownMS: 800, targeted: true)
            ),
            new State("sleepy",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            ),
            new State("spawn",
                new Spawn("Fire Elemental", maxSpawnsPerReset: 1)
            )
        );

    [CharacterBehavior("Water Power")]
    public static State WaterPower =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            ),
            new State("initiate",
                new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 1, rotateAngle: 10, coolDownOffset: 500,
                    cooldownMS: 800, targeted: true)
            ),
            new State("sleepy",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            ),
            new State("spawn",
                new Spawn("Water Elemental", maxSpawnsPerReset: 1)
            )
        );

    [CharacterBehavior("Earth Power")]
    public static State EarthPower =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            ),
            new State("initiate",
                new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 1, rotateAngle: 10, coolDownOffset: 500,
                    cooldownMS: 800, targeted: true)
            ),
            new State("sleepy",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            ),
            new State("spawn",
                new Spawn("Earth Elemental", maxSpawnsPerReset: 1)
            )
        );

    [CharacterBehavior("Air Power")]
    public static State AirPower =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            ),
            new State("initiate",
                new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 1, rotateAngle: 10, coolDownOffset: 500,
                    cooldownMS: 800, targeted: true)
            ),
            new State("sleepy",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            ),
            new State("spawn",
                new Spawn("Air Elemental", maxSpawnsPerReset: 1)
            )
        );

    [CharacterBehavior("Fire Elemental")]
    public static State FireElemental =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Protect(6.29f, "Daichi the Fallen", acquireRange: 20, protectionRange: 1, reprotectRange: 1),
                new TimedTransition(4000, "buffer")
            ),
            new State("buffer",
                new Order(15, "Daichi the Fallen", "increaseSize", repeat: true),
                new TimedTransition(250, "decay")
            ),
            new State("decay",
                new Decay(1)
            )
        );

    [CharacterBehavior("Water Elemental")]
    public static State WaterElemental =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Protect(6.29f, "Daichi the Fallen", acquireRange: 20, protectionRange: 1, reprotectRange: 1),
                new TimedTransition(4000, "buffer")
            ),
            new State("buffer",
                new Order(15, "Daichi the Fallen", "increaseSize", repeat: true),
                new TimedTransition(250, "decay")
            ),
            new State("decay",
                new Decay(1)
            )
        );

    [CharacterBehavior("Air Elemental")]
    public static State AirElemental =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Protect(6.29f, "Daichi the Fallen", acquireRange: 20, protectionRange: 1, reprotectRange: 1),
                new TimedTransition(4000, "buffer")
            ),
            new State("buffer",
                new Order(15, "Daichi the Fallen", "increaseSize", repeat: true),
                new TimedTransition(250, "decay")
            ),
            new State("decay",
                new Decay(1)
            )
        );

    [CharacterBehavior("Earth Elemental")]
    public static State EarthElemental =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("init",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Protect(6.29f, "Daichi the Fallen", acquireRange: 20, protectionRange: 1, reprotectRange: 1),
                new TimedTransition(4000, "buffer")
            ),
            new State("buffer",
                new Order(15, "Daichi the Fallen", "increaseSize", repeat: true),
                new TimedTransition(250, "decay")
            ),
            new State("decay",
                new Order(10, "Daichi the Fallen", "fightAgain", repeat: true),
                new Decay(1)
            )
        );

    [CharacterBehavior("Corrupted Armor")]
    public static State CorruptedArmor =>
        new(
            new Shoot(10, predictive: 1, cooldownMS: 400, targeted: true),
            new Shoot(10, count: 8, shootAngle: 45, projectilePropsId: 1, cooldownMS: 400, targeted: true)
        );

    [CharacterBehavior("Corrupted Monk")]
    public static State CorruptedMonk =>
        new(
            new Wander(5.18f),
            new EntityWithinTransition("init", radius: 8),
            new State("init",
                new Follow(4.07f, 2, 10, cooldownMS: 0),
                new Shoot(10, count: 5, shootAngle: 10, cooldownMS: 1600, targeted: true),
                new EntityNotWithinTransition("nofollow", radius: 8)
            ),
            new State("nofollow",
                new Wander(4.07f),
                new Shoot(10, count: 5, shootAngle: 10, cooldownMS: 1600, targeted: true),
                new EntityWithinTransition("init", radius: 8)
            )
        );

    [CharacterBehavior("Corrupted Spawn")]
    public static State CorruptedSpawn =>
        new(
            new Follow(5.18f, 2, 10, cooldownMS: 0),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Shoot(10, count: 2, shootAngle: 20, coolDownOffset: 333, cooldownMS: 1000, targeted: true),
            new Shoot(10, count: 2, shootAngle: 20, coolDownOffset: 666, cooldownMS: 1000, targeted: true),
            new Shoot(10, count: 8, shootAngle: 45, coolDownOffset: 666, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Corrupted Spearman")]
    public static State CorruptedSpearman =>
        new(
            new Follow(4.07f, 2, 10, cooldownMS: 0),
            new Shoot(10, count: 3, shootAngle: 10, cooldownMS: 1000, targeted: true),
            new Shoot(10, count: 10, shootAngle: 36, projectilePropsId: 1, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Corrupted Caster")]
    public static State CorruptedCaster =>
        new(
            new Prioritize(
                new Follow(5.18f, 2, 10, cooldownMS: 0),
                new Wander(5.18f)
            ),
            new Shoot(10, cooldownMS: 1500, targeted: true),
            new Shoot(10, count: 8, shootAngle: 45, projectilePropsId: 1, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Corrupted Bowman")]
    public static State CorruptedBowman =>
        new(
            new Wander(5.18f),
            new EntityWithinTransition("charge", radius: 8),
            new State("charge",
                new Prioritize(
                    new Follow(4.07f, 2, 10, cooldownMS: 0),
                    new Wander(4.07f)
                ),
                new Shoot(10, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 15, coolDownOffset: 600, cooldownMS: 2000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 15, coolDownOffset: 1200, cooldownMS: 2000, targeted: true),
                new TimedTransition(4000, "idle")
            ),
            new State("idle",
                new Wander(5.18f),
                new TimedTransition(750, "charge")
            )
        );
}
