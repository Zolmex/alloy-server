using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("NM Altar of Draconis")]
    public static State NMAltarOfDraconis =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("Idle",
                new TimedTransition(3000, "Idle2")
            ),
            new State("Idle2",
                new Taunt("Choose the Dragon Soul you wish to commune with!"),
                new TimedTransition(1000, "1")
            ),
            new State("1",
                new EntitiesNotWithinTransition(100, "dead", "NM Blue Dragon Spawner", "NM Red Dragon Spawner",
                    "NM Black Dragon Spawner", "NM Green Dragon Spawner"),
                new PlayerTextTransition("2", "blue"),
                new PlayerTextTransition("6", "red"),
                new PlayerTextTransition("9", "black"),
                new PlayerTextTransition("12", "green")
            ),
            new State("dead",
                new TossObject("Ivory Wyvern Portal", 3, 0, cooldownMS: 10000),
                new Decay(1500)
            ),
            new State("2",
                new EntityWithinTransition("1", "NM Blue Dragon Dead", 100),
                new EntityWithinTransition("3", "NM Blue Dragon Spawner", 100)
            ),
            new State("3",
                new Taunt("Do not let the tranquil surroundings fool you!"),
                new TossObject("NM Blue Dragon Soul", 4, 270, cooldownMS: 10000),
                new TimedTransition(1000, "5")
            ),
            new State("5",
                new Order(100, "NM Blue Dragon Spawner", "2"),
                new EntityWithinTransition("1", "NM Blue Dragon Dead", 100)
            ),
            new State("6",
                new EntityWithinTransition("1", "NM Red Dragon Dead", 100),
                new EntityWithinTransition("7", "NM Red Dragon Spawner", 100)
            ),
            new State("7",
                new Taunt("Burns!!! Pyyr will rend your flesh and char your bones!"),
                new TossObject("NM Red Dragon Soul", 4, 180, cooldownMS: 10000),
                new TimedTransition(1000, "8")
            ),
            new State("8",
                new Order(100, "NM Red Dragon Spawner", "2"),
                new EntityWithinTransition("1", "NM Red Dragon Dead", 100)
            ),
            new State("9",
                new EntityWithinTransition("1", "NM Black Dragon Dead", 100),
                new EntityWithinTransition("10", "NM Black Dragon Spawner", 100)
            ),
            new State("10",
                new Taunt("Gaze into the darkness... Feargus will consume you!"),
                new TossObject("NM Black Dragon Soul", 4, 90, cooldownMS: 10000),
                new TimedTransition(1000, "11")
            ),
            new State("11",
                new Order(100, "NM Black Dragon Spawner", "2"),
                new EntityWithinTransition("1", "NM Black Dragon Dead", 100)
            ),
            new State("12",
                new EntityWithinTransition("1", "NM Green Dragon Dead", 100),
                new EntityWithinTransition("13", "NM Green Dragon Spawner", 100)
            ),
            new State("13",
                new Taunt("Limoz is the nicest of the lot, but he still hates all sub creatures!"),
                new TossObject("NM Green Dragon Soul", 4, 0, cooldownMS: 10000),
                new TimedTransition(1000, "14")
            ),
            new State("14",
                new Order(100, "NM Green Dragon Spawner", "2"),
                new EntityWithinTransition("1", "NM Green Dragon Dead", 100)
            )
        );

    [CharacterBehavior("NM Blue Dragon Soul")]
    public static State NMBlueDragonSoul =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1",
                new TeleportPlayer(0.5f, 0, -28)
            ),
            new State("2",
                new TeleportPlayer(0.5f, 0, -28),
                new Decay(30000),
                new EntityWithinTransition("3", "NM Blue Dragon Dead", 100)
            ),
            new State("3",
                new Decay(1000)
            )
        );

    [CharacterBehavior("NM Blue Dragon Dead")]
    public static State NMBlueDragonDead =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1")
        );

    [CharacterBehavior("NM Blue Dragon Spawner")]
    public static State NMBlueDragonSpawner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1"),
            new State("2",
                new Spawn("NM Blue Dragon God", maxSpawnsPerReset: 1),
                new EntityWithinTransition("3", "NM Blue Dragon Dead", 100)
            ),
            new State("3",
                new Decay(0)
            )
        );

    [CharacterBehavior("NM Blue Open Wall")]
    public static State NMBlueOpenWall =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1"),
            new State("2",
                new RemoveEntity(5, "Dragon Wall Blue"),
                new RemoveEntity(5, "Dragon Wall Gold")
            )
        );

    [CharacterBehavior("lod Blue Loot Balloon")]
    public static State LodBlueLootBalloon =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Large Blue Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Small Blue Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Water Dragon Silk Robe", 0.004f, 0.01f),
                new ItemLoot("Potion of Wisdom", 1, 0.01f)
            ),
            new ScaleHP(15),
            new TransformOnDeath("NM Blue Dragon Dead"),
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 5000),
            new Flash(0xFFFFFF, 0.5, 1),
            new OrderOnDeath(100, "NM Blue Open Wall", "2")
        );

    [CharacterBehavior("NM Blue Dragon God")]
    public static State NMBlueDragonGod =>
        new(
            new ScaleHP(15),
            new StayCloseToSpawn(3.51f, 24),
            new TransformOnDeath("lod Blue Loot Balloon"),
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(1),
                new EntityWithinTransition("2", radius: 3)
            ),
            new State("2",
                new Order(100, "NM Blue Dragon Soul", "2"),
                new Flash(0xFFFFFF, 0.2, 12),
                new TimedTransition(3000, "3")
            ),
            new State("3",
                new SetAltTexture(0),
                new Order(99, "NM Blue Minion Spawner", "spawn"),
                new TimedTransition(1500, "4")
            ),
            new State("4",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new HpLessTransition(0.75f, "9"),
                new Shoot(10, count: 4, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 2000),
                new Shoot(10, count: 4, shootAngle: 15, projectilePropsId: 2, fixedAngle: 67.5f, cooldownMS: 2000),
                new Shoot(10, count: 6, shootAngle: 30, projectilePropsId: 6, fixedAngle: 240, cooldownMS: 2500),
                new Shoot(10, count: 6, shootAngle: 25, projectilePropsId: 3, fixedAngle: -62.5f, coolDownOffset: 1500,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 277.5f, coolDownOffset: 1500,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 25, projectilePropsId: 3, fixedAngle: 27.5f, coolDownOffset: 3000,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 232.5f, coolDownOffset: 3000,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 187.5f, coolDownOffset: 4500,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 97.5f, coolDownOffset: 4500,
                    cooldownMS: 4500),
                new State("5",
                    new TimedTransition(500, TransitionType.Random, "6", "7", "8")
                ),
                new State("6",
                    new Orbit(2.96f, 5, 24, target: "NM Blue Dragon Spawner", speedVariance: 0.22f,
                        radiusVariance: 0.04f),
                    new TimedTransition(4000, "5")
                ),
                new State("7",
                    new Orbit(2.96f, 5, 24, target: "NM Blue Dragon Spawner", speedVariance: 0.22f,
                        radiusVariance: 0.04f, orbitClockwise: true),
                    new TimedTransition(4000, "5")
                ),
                new State("8",
                    new Follow(2.96f, 1, 20, cooldownMS: 0),
                    new TimedTransition(4000, "5")
                )
            ),
            new State("9",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 2000),
                new HpLessTransition(0.25f, "15"),
                new Flash(0xFFFFFF, 0.2, 12),
                new Shoot(10, count: 4, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 2000),
                new Shoot(10, count: 4, shootAngle: 15, projectilePropsId: 2, fixedAngle: 67.5f, cooldownMS: 2000),
                new Shoot(10, count: 6, shootAngle: 30, projectilePropsId: 6, fixedAngle: 240, cooldownMS: 2500),
                new Shoot(24, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 6, shootAngle: 25, projectilePropsId: 3, fixedAngle: -62.5f, coolDownOffset: 1500,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 277.5f, coolDownOffset: 1500,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 25, projectilePropsId: 3, fixedAngle: 27.5f, coolDownOffset: 3000,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 232.5f, coolDownOffset: 3000,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 187.5f, coolDownOffset: 4500,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 97.5f, coolDownOffset: 4500,
                    cooldownMS: 4500),
                new State("10",
                    new ReturnToSpawn(4.62f, 0.5f),
                    new HpLessTransition(0.5f, "11")
                ),
                new State("11",
                    new TimedTransition(500, TransitionType.Random, "12", "13", "14")
                ),
                new State("12",
                    new Orbit(3.51f, 5, 24, target: "NM Blue Dragon Spawner", speedVariance: 0.28f,
                        radiusVariance: 0.05f),
                    new TimedTransition(4000, "11")
                ),
                new State("13",
                    new Orbit(3.51f, 5, 24, target: "NM Blue Dragon Spawner", speedVariance: 0.28f,
                        radiusVariance: 0.05f, orbitClockwise: true),
                    new TimedTransition(4000, "11")
                ),
                new State("14",
                    new Follow(3.51f, 1, 20, cooldownMS: 0),
                    new TimedTransition(4000, "11")
                )
            ),
            new State("15",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 2000),
                new HpLessTransition(0.05f, "16"),
                new Wander(4.07f),
                new Shoot(10, count: 4, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 2000),
                new Shoot(10, count: 4, shootAngle: 15, projectilePropsId: 2, fixedAngle: 67.5f, cooldownMS: 2000),
                new Shoot(10, count: 6, shootAngle: 30, projectilePropsId: 6, fixedAngle: 240, cooldownMS: 2500),
                new Shoot(24, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 277.5f, coolDownOffset: 1500,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 232.5f, coolDownOffset: 3000,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 187.5f, coolDownOffset: 4500,
                    cooldownMS: 4500),
                new Shoot(10, count: 6, shootAngle: 15, projectilePropsId: 5, fixedAngle: 97.5f, coolDownOffset: 4500,
                    cooldownMS: 4500),
                new Shoot(10, count: 24, shootAngle: 15, projectilePropsId: 3, fixedAngle: 7.5f, cooldownMS: 2000)
            ),
            new State("16",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ReturnToSpawn(4.07f, 1),
                new Decay(3000)
            )
        );

    [CharacterBehavior("NM Blue Minion Spawner")]
    public static State NMBlueMinionSpawner =>
        new(
            new State("Waiting"),
            new State("spawn",
                new Spawn("NM Blue Dragon Minion", maxSpawnsPerReset: 1),
                new TimedTransition(1000, "Waiting")
            )
        );

    [CharacterBehavior("NM Blue Dragon Minion")]
    public static State NMBlueDragonMinion =>
        new(
            new Wander(1.85f),
            new Shoot(10, projectilePropsId: 2, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("NM Red Dragon Soul")]
    public static State NMRedDragonSoul =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1",
                new TeleportPlayer(0.5f, -28, 0)
            ),
            new State("2",
                new TeleportPlayer(0.5f, -28, 0),
                new Decay(30000),
                new EntityWithinTransition("3", "NM Red Dragon Dead", 100)
            ),
            new State("3",
                new Decay(1000)
            )
        );

    [CharacterBehavior("NM Red Dragon Dead")]
    public static State NMRedDragonDead =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1")
        );

    [CharacterBehavior("NM Red Dragon Spawner")]
    public static State NMRedDragonSpawner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1"),
            new State("2",
                new Spawn("NM Red Dragon God", maxSpawnsPerReset: 1),
                new EntityWithinTransition("3", "NM Red Dragon Dead", 100)
            ),
            new State("3",
                new Decay(0)
            )
        );

    [CharacterBehavior("NM Red Open Wall")]
    public static State NMRedOpenWall =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1"),
            new State("2",
                new RemoveEntity(5, "Dragon Wall Red"),
                new RemoveEntity(5, "Dragon Wall Gold")
            )
        );

    [CharacterBehavior("lod Red Loot Balloon")]
    public static State LodRedLootBalloon =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Large Red Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Small Red Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Fire Dragon Battle Armor", 0.004f, 0.01f),
                new ItemLoot("Potion of Attack", 1, 0.01f),
                new ItemLoot("Potion of Defense", 1, 0.01f)
            ),
            new ScaleHP(15),
            new TransformOnDeath("NM Red Dragon Dead"),
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 5000),
            new Flash(0xFFFFFF, 0.5, 1),
            new OrderOnDeath(100, "NM Red Open Wall", "2")
        );

    [CharacterBehavior("NM Red Dragon God")]
    public static State NMRedDragonGod =>
        new(
            new ScaleHP(15),
            new StayCloseToSpawn(3.51f, 24),
            new TransformOnDeath("lod Red Loot Balloon"),
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(1),
                new EntityWithinTransition("2", radius: 3)
            ),
            new State("2",
                new Order(100, "NM Red Dragon Soul", "2"),
                new Flash(0xFFFFFF, 0.2, 12),
                new TimedTransition(2500, "3")
            ),
            new State("3",
                new SetAltTexture(0),
                new TimedTransition(1000, "4")
            ),
            new State("4",
                new Order(99, "NM Red Minion Spawner", "1"),
                new Order(99, "NM Red Fake Egg", "1"),
                new TossObject("NM Red Dragon Lava Bomb", 2, 0, cooldownMS: 1000),
                new TossObject("NM Red Dragon Lava Bomb", 2, 90, cooldownMS: 1000),
                new TossObject("NM Red Dragon Lava Bomb", 2, 180, cooldownMS: 1000),
                new TossObject("NM Red Dragon Lava Bomb", 2, 270, cooldownMS: 1000),
                new TimedTransition(200, "5")
            ),
            new State("5",
                new EntityWithinTransition("6", "NM Red Dragon Minion", 100)
            ),
            new State("6",
                new EntitiesNotWithinTransition(100, "7", "NM Red Dragon Minion"),
                new Shoot(20, count: 6, shootAngle: 15, projectilePropsId: 4, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 10, shootAngle: 36, projectilePropsId: 5, fixedAngle: 28, cooldownMS: 2000),
                new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 45, coolDownOffset: 1000, cooldownMS: 2000),
                new Shoot(10, count: 4, shootAngle: 90, coolDownOffset: 2000, cooldownMS: 2000)
            ),
            new State("7",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new Order(100, "NM Red Dragon Lava Trigger", "6"),
                new HpLessTransition(0.5f, "8"),
                new Follow(3.51f, 1, 20, cooldownMS: 0, followTimeMS: 6000, restTimeMS: 6000),
                new Shoot(20, count: 6, shootAngle: 15, projectilePropsId: 4, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 10, shootAngle: 36, projectilePropsId: 5, fixedAngle: 28, cooldownMS: 2000),
                new Shoot(10, count: 6, shootAngle: 10, projectilePropsId: 2, fixedAngle: -25, cooldownMS: 2500),
                new Shoot(10, count: 6, shootAngle: 10, projectilePropsId: 2, fixedAngle: 65, cooldownMS: 2500),
                new Shoot(10, count: 6, shootAngle: 10, projectilePropsId: 2, fixedAngle: 155, cooldownMS: 2500),
                new Shoot(10, count: 6, shootAngle: 10, projectilePropsId: 2, fixedAngle: 245, cooldownMS: 2500),
                new Shoot(20, count: 3, shootAngle: 25, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(20, projectilePropsId: 6, cooldownMS: 1000, targeted: true),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, coolDownOffset: 200,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 400,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 600,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 800,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 85, coolDownOffset: 1000,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 85, coolDownOffset: 1200,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 1400,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 1600,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 1800,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, coolDownOffset: 2000,
                    cooldownMS: 2000)
            ),
            new State("8",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new ReturnToSpawn(6.29f, 0),
                new TimedTransition(4000, "9")
            ),
            new State("9",
                new Order(99, "NM Red Minion Spawner", "1"),
                new Order(99, "NM Red Fake Egg", "1"),
                new TossObject("NM Red Dragon Lava Bomb", 2, 0, cooldownMS: 1000),
                new TossObject("NM Red Dragon Lava Bomb", 2, 90, cooldownMS: 1000),
                new TossObject("NM Red Dragon Lava Bomb", 2, 180, cooldownMS: 1000),
                new TossObject("NM Red Dragon Lava Bomb", 2, 270, cooldownMS: 1000),
                new TimedTransition(200, "10")
            ),
            new State("10",
                new EntityWithinTransition("13", "NM Red Dragon Minion", 100)
            ),
            new State("13",
                new EntitiesNotWithinTransition(100, "11", "NM Red Dragon Minion"),
                new Shoot(20, count: 6, shootAngle: 15, projectilePropsId: 4, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 10, shootAngle: 36, projectilePropsId: 5, fixedAngle: 28, cooldownMS: 2000),
                new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 45, coolDownOffset: 1000, cooldownMS: 2000),
                new Shoot(10, count: 4, shootAngle: 90, coolDownOffset: 2000, cooldownMS: 2000)
            ),
            new State("11",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new Order(100, "NM Red Dragon Lava Trigger", "6"),
                new HpLessTransition(0.05f, "12"),
                new Follow(3.51f, 1, 20, cooldownMS: 0, followTimeMS: 6000, restTimeMS: 6000),
                new Shoot(20, count: 6, shootAngle: 15, projectilePropsId: 4, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 10, shootAngle: 36, projectilePropsId: 5, fixedAngle: 28, cooldownMS: 2000),
                new Shoot(10, count: 6, shootAngle: 10, projectilePropsId: 2, fixedAngle: -25, cooldownMS: 2500),
                new Shoot(10, count: 6, shootAngle: 10, projectilePropsId: 2, fixedAngle: 65, cooldownMS: 2500),
                new Shoot(10, count: 6, shootAngle: 10, projectilePropsId: 2, fixedAngle: 155, cooldownMS: 2500),
                new Shoot(10, count: 6, shootAngle: 10, projectilePropsId: 2, fixedAngle: 245, cooldownMS: 2500),
                new Shoot(20, count: 3, shootAngle: 25, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(20, projectilePropsId: 6, cooldownMS: 1000, targeted: true),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, coolDownOffset: 200,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 400,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 600,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 800,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 85, coolDownOffset: 1000,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 85, coolDownOffset: 1200,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 1400,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 1600,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 1800,
                    cooldownMS: 2000),
                new Shoot(99, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, coolDownOffset: 2000,
                    cooldownMS: 2000)
            ),
            new State("12",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ReturnToSpawn(4.62f, 1),
                new Decay(3000)
            )
        );

    [CharacterBehavior("NM Red Dragon Lava Bomb")]
    public static State NMRedDragonLavaBomb =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("1",
                new TimedTransition(1000, "2")
            ),
            new State("2",
                new Order(100, "NM Red Dragon Lava Trigger", "2"),
                new Decay(0)
            )
        );

    [CharacterBehavior("NM Red Dragon Lava Trigger")]
    public static State NMRedDragonLavaTrigger =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("1"),
            new State("2",
                new GroundTransform("Lava"),
                new TimedTransition(2000, "3")
            ),
            new State("3",
                new GroundTransform("Lava", 1),
                new TimedTransition(2000, "4")
            ),
            new State("4",
                new GroundTransform("Lava", 2),
                new TimedTransition(2000, "5")
            ),
            new State("5",
                new GroundTransform("Lava", 3)
            ),
            new State("6",
                new GroundTransform("Dragon Tile Red", 3)
            )
        );

    [CharacterBehavior("NM Red Fake Egg")]
    public static State NMRedFakeEgg =>
        new(
            new State("nothin"),
            new State("1",
                new Flash(0xFFFFFF, 0.2, 12),
                new TimedTransition(2500, "nothin")
            )
        );

    [CharacterBehavior("NM Red Minion Spawner")]
    public static State NMRedMinionSpawner =>
        new(
            new State("nothin"),
            new State("1",
                new Flash(0xFFFFFF, 0.2, 12),
                new TimedTransition(2500, "2")
            ),
            new State("2",
                new Spawn("NM Red Dragon Minion", maxSpawnsPerReset: 1),
                new TimedTransition(100, "nothin")
            )
        );

    [CharacterBehavior("NM Red Dragon Minion")]
    public static State NMRedDragonMinion =>
        new(
            new Prioritize(
                new Orbit(2.4f, 4, 8, speedVariance: 0.17f, radiusVariance: 0.03f),
                new Wander(2.4f)
            ),
            new Shoot(8, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("NM Black Dragon Soul")]
    public static State NMBlackDragonSoul =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1",
                new TeleportPlayer(0.5f, 0, 28)
            ),
            new State("2",
                new TeleportPlayer(0.5f, 0, 28),
                new Decay(30000),
                new EntityWithinTransition("3", "NM Black Dragon Dead", 100)
            ),
            new State("3",
                new Decay(1000)
            )
        );

    [CharacterBehavior("NM Black Dragon Dead")]
    public static State NMBlackDragonDead =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1")
        );

    [CharacterBehavior("NM Black Dragon Spawner")]
    public static State NMBlackDragonSpawner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1"),
            new State("2",
                new Spawn("NM Black Dragon God", maxSpawnsPerReset: 1),
                new EntityWithinTransition("3", "NM Black Dragon Dead", 100)
            ),
            new State("3",
                new Decay(0)
            )
        );

    [CharacterBehavior("NM Black Open Wall")]
    public static State NMBlackOpenWall =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1"),
            new State("2",
                new RemoveEntity(5, "Dragon Wall Purple"),
                new RemoveEntity(5, "Dragon Wall Gold")
            )
        );

    [CharacterBehavior("NM Black Dragon Minion")]
    public static State NMBlackDragonMinion =>
        new(
            new State("2",
                new SetAltTexture(0),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new EntityWithinTransition("3", radius: 1)
            ),
            new State("3",
                new SetAltTexture(1),
                new Wander(2.4f),
                new Shoot(10, cooldownMS: 500, targeted: true),
                new EntityNotWithinTransition("2", radius: 1)
            )
        );

    [CharacterBehavior("lod Black Loot Balloon")]
    public static State LodBlackLootBalloon =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Large Midnight Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Small Midnight Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Potion of Vitality", 1, 0.01f)
            ),
            new ScaleHP(15),
            new TransformOnDeath("NM Black Dragon Dead"),
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 5000),
            new Flash(0xFFFFFF, 0.5, 1),
            new OrderOnDeath(100, "NM Black Open Wall", "2")
        );

    [CharacterBehavior("NM Black Dragon God")]
    public static State NMBlackDragonGod =>
        new(
            new ScaleHP(15),
            new StayCloseToSpawn(3.51f, 24),
            new TransformOnDeath("lod Black Loot Balloon"),
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(1),
                new EntityWithinTransition("2", radius: 3)
            ),
            new State("2",
                new Order(100, "NM Black Dragon Soul", "2"),
                new Flash(0xFFFFFF, 0.2, 12),
                new TimedTransition(2500, "3")
            ),
            new State("3",
                new SetAltTexture(0),
                new TimedTransition(1000, "4")
            ),
            new State("4",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                new HpLessTransition(0.05f, "9"),
                new Shoot(12, count: 5, shootAngle: 36, cooldownMS: 1000, targeted: true),
                new Shoot(12, projectilePropsId: 1, cooldownMS: 500, targeted: true),
                new Shoot(12, count: 5, shootAngle: 36, projectilePropsId: 2, predictive: 1, cooldownMS: 1000,
                    targeted: true),
                new Shoot(22, count: 2, shootAngle: 45, projectilePropsId: 3, cooldownMS: 1000, targeted: true),
                new Shoot(12, count: 5, shootAngle: 36, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(10, count: 5, shootAngle: 25, projectilePropsId: 7, fixedAngle: 220, cooldownMS: 1000),
                new AOE(4, 100, 7000, 14),
                new State("5",
                    new TimedTransition(1000, TransitionType.Random, "6", "7", "8")
                ),
                new State("6",
                    new Follow(2.96f, 3, 10, cooldownMS: 0),
                    new TimedTransition(4000, "4")
                ),
                new State("7",
                    new Orbit(2.96f, 12, 24, target: "NM Black Dragon Spawner", speedVariance: 0.22f,
                        radiusVariance: 0.04f),
                    new TimedTransition(4000, "4")
                ),
                new State("8",
                    new Orbit(2.96f, 12, 24, target: "NM Black Dragon Spawner", speedVariance: 0.22f,
                        radiusVariance: 0.04f, orbitClockwise: true),
                    new TimedTransition(4000, "4")
                )
            ),
            new State("9",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new ReturnToSpawn(4.62f, 1),
                new Decay(3000)
            )
        );

    [CharacterBehavior("NM Green Dragon Soul")]
    public static State NMGreenDragonSoul =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1",
                new TeleportPlayer(0.5f, 28, 0)
            ),
            new State("2",
                new TeleportPlayer(0.5f, 28, 0),
                new Decay(30000),
                new EntityWithinTransition("3", "NM Green Dragon Dead", 100)
            ),
            new State("3",
                new Decay(1000)
            )
        );

    [CharacterBehavior("NM Green Dragon Dead")]
    public static State NMGreenDragonDead =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1")
        );

    [CharacterBehavior("NM Green Dragon Spawner")]
    public static State NMGreenDragonSpawner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1"),
            new State("2",
                new Spawn("NM Green Dragon God", maxSpawnsPerReset: 1),
                new EntityWithinTransition("3", "NM Green Dragon Dead", 100)
            ),
            new State("3",
                new Decay(0)
            )
        );

    [CharacterBehavior("NM Green Dragon Minion")]
    public static State NMGreenDragonMinion =>
        new(
            new Prioritize(
                new Protect(3.51f, "NM Green Dragon God", acquireRange: 10, protectionRange: 7),
                new Wander(2.4f)
            ),
            new Shoot(10, projectilePropsId: 3, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("NM Green Open Wall")]
    public static State NMGreenOpenWall =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("1"),
            new State("2",
                new RemoveEntity(5, "Dragon Wall Green"),
                new RemoveEntity(5, "Dragon Wall Gold")
            )
        );

    [CharacterBehavior("NM Green Dragon Shield")]
    public static State NMGreenDragonShield =>
        new(
            new Orbit(2.96f, 3, 10, target: "NM Green Dragon God", speedVariance: 0.22f, radiusVariance: 0.04f)
        );

    [CharacterBehavior("lod Green Loot Balloon")]
    public static State LodGreenLootBalloon =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Large Green Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Small Green Dragon Scale Cloth", 0.4f, 0.01f),
                new ItemLoot("Leaf Dragon Hide Armor", 0.004f, 0.01f),
                new ItemLoot("Potion of Speed", 1, 0.01f),
                new ItemLoot("Potion of Vitality", 1, 0.01f)
            ),
            new ScaleHP(15),
            new TransformOnDeath("NM Green Dragon Dead"),
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 5000),
            new Flash(0xFFFFFF, 0.5, 1),
            new OrderOnDeath(100, "NM Green Open Wall", "2")
        );

    [CharacterBehavior("NM Green Dragon God")]
    public static State NMGreenDragonGod =>
        new(
            new ScaleHP(15),
            new StayCloseToSpawn(3.51f, 24),
            new TransformOnDeath("lod Green Loot Balloon"),
            new State("1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new SetAltTexture(1),
                new EntityWithinTransition("2", radius: 3)
            ),
            new State("2",
                new Order(100, "NM Green Dragon Soul", "2"),
                new Flash(0xFFFFFF, 0.2, 12),
                new TimedTransition(2500, "3")
            ),
            new State("3",
                new SetAltTexture(0),
                new TimedTransition(1000, "4")
            ),
            new State("4",
                new TossObject("NM Green Dragon Shield", 3, 0, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 45, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 90, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 135, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 180, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 225, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 270, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 315, cooldownMS: 1000),
                new TimedTransition(100, "5")
            ),
            new State("5",
                new EntityWithinTransition("6", "NM Green Dragon Shield", 20)
            ),
            new State("6",
                new HpLessTransition(0.5f, "9"),
                new Shoot(10, count: 12, shootAngle: 30, cooldownMS: 1500),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 6, fixedAngle: -7.5f, cooldownMS: 1000),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 6, fixedAngle: 82.5f, cooldownMS: 1000),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 6, fixedAngle: 172.5f, cooldownMS: 1000),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 6, fixedAngle: 262.5f, cooldownMS: 1000),
                new Shoot(10, count: 10, shootAngle: 36, projectilePropsId: 5, fixedAngle: 28, cooldownMS: 2000),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 4, cooldownMS: 1000, targeted: true),
                new State("7",
                    new EntitiesNotWithinTransition(30, "8", "NM Green Dragon Shield")
                ),
                new State("8",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                    new Follow(2.96f, 1, 20, cooldownMS: 0),
                    new Spawn("NM Green Dragon Minion", maxSpawnsPerReset: 5, minSpawnCount: 5, maxSpawnCount: 5)
                )
            ),
            new State("9",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new ReturnToSpawn(6.29f, 0),
                new Flash(0xFFFFFF, 0.2, 12),
                new TimedTransition(4000, "10")
            ),
            new State("10",
                new TossObject("NM Green Dragon Shield", 3, 0, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 45, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 90, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 135, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 180, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 225, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 270, cooldownMS: 1000),
                new TossObject("NM Green Dragon Shield", 3, 315, cooldownMS: 1000),
                new TimedTransition(100, "11")
            ),
            new State("11",
                new EntityWithinTransition("12", "NM Green Dragon Shield", 20)
            ),
            new State("12",
                new HpLessTransition(0.05f, "15"),
                new Shoot(10, count: 12, shootAngle: 30, cooldownMS: 1500),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 6, fixedAngle: -7.5f, cooldownMS: 1000),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 6, fixedAngle: 82.5f, cooldownMS: 1000),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 6, fixedAngle: 172.5f, cooldownMS: 1000),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 6, fixedAngle: 262.5f, cooldownMS: 1000),
                new Shoot(10, count: 10, shootAngle: 36, projectilePropsId: 5, fixedAngle: 28, cooldownMS: 2000),
                new Shoot(10, count: 2, shootAngle: 15, projectilePropsId: 4, cooldownMS: 1000, targeted: true),
                new State("13",
                    new EntitiesNotWithinTransition(30, "14", "NM Green Dragon Shield")
                ),
                new State("14",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible, 0),
                    new Follow(2.96f, 1, 20, cooldownMS: 0),
                    new Spawn("NM Green Dragon Minion", maxSpawnsPerReset: 5, minSpawnCount: 5, maxSpawnCount: 5)
                )
            ),
            new State("15",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new ReturnToSpawn(4.62f, 1),
                new Decay(3000)
            )
        );
}
