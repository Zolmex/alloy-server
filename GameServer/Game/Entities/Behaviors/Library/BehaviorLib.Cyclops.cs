using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Cyclops God")]
    public static State CyclopsGod =>
        new(
            new LootDrop(
                LootTemplates.HeroDrop(0.01f)
            ),
            new DropPortalOnDeath("Spider Den Portal", 0.1f),
            new State("idle",
                new EntityWithinTransition("blade_attack", radius: 11),
                new HpLessTransition(0.8f, "blade_attack")
            ),
            new State("blade_attack",
                new Prioritize(
                    new Follow(2.96f, 7, 10, cooldownMS: 0),
                    new Wander(2.96f)
                ),
                new Shoot(10, projectilePropsId: 10, predictive: 0.5f, cooldownMS: 100000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 10, projectilePropsId: 10, predictive: 0.5f, coolDownOffset: 700,
                    cooldownMS: 100000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 8.5f, projectilePropsId: 10, predictive: 0.5f, coolDownOffset: 1400,
                    cooldownMS: 100000, targeted: true),
                new Shoot(10, count: 4, shootAngle: 7, projectilePropsId: 10, predictive: 0.5f, coolDownOffset: 2100,
                    cooldownMS: 100000, targeted: true),
                new TimedTransition(4000, "if_cloaked1")
            ),
            new State("if_cloaked1",
                new Shoot(10, count: 15, shootAngle: 24, projectilePropsId: 10, fixedAngle: 8, coolDownOffset: 400,
                    cooldownMS: 1500),
                new TimedTransition(10000, "wave_attack"),
                new EntityWithinTransition("wave_attack", radius: 10.5f)
            ),
            new State("wave_attack",
                new Prioritize(
                    new Follow(4.07f, 5, 10, cooldownMS: 0),
                    new Wander(4.07f)
                ),
                new Shoot(9, coolDownOffset: 700, cooldownMS: 700, targeted: true),
                new Shoot(9, projectilePropsId: 1, coolDownOffset: 700, cooldownMS: 700, targeted: true),
                new Shoot(9, projectilePropsId: 2, coolDownOffset: 700, cooldownMS: 700, targeted: true),
                new Shoot(9, projectilePropsId: 3, coolDownOffset: 700, cooldownMS: 700, targeted: true),
                new TimedTransition(3800, "if_cloaked2")
            ),
            new State("if_cloaked2",
                new Shoot(10, count: 15, shootAngle: 24, projectilePropsId: 10, fixedAngle: 8, coolDownOffset: 400,
                    cooldownMS: 1500),
                new TimedTransition(10000, "idle"),
                new EntityWithinTransition("idle", radius: 10.5f)
            ),
            new Taunt(
                "I will floss with your tendons!||I smell the blood of an Englishman!||I will suck the marrow from your bones!||You will be my food, {PLAYER}!||Blargh!!||Leave my castle!||More wine!",
                coolDownMS: 10000, probability: 0.7f, range: 15),
            new StayCloseToSpawn(7.4f),
            new Spawn("Cyclops", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
            new Spawn("Cyclops", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 1),
            new Spawn("Cyclops Warrior", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
            new Spawn("Cyclops Warrior", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 1),
            new Spawn("Cyclops Noble", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
            new Spawn("Cyclops Noble", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 1),
            new Spawn("Cyclops Prince", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
            new Spawn("Cyclops Prince", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 1),
            new Spawn("Cyclops King", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
            new Spawn("Cyclops King", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 1)
        );

    [CharacterBehavior("Cyclops")]
    public static State Cyclops =>
        new(
            new LootDrop(
                new ItemLoot("Golden Sword", 0.02f),
                new ItemLoot("Studded Leather Armor", 0.02f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Prioritize(
                new StayCloseToSpawn(7.4f),
                new Follow(7.4f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(3, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Cyclops Warrior")]
    public static State CyclopsWarrior =>
        new(
            new LootDrop(
                new ItemLoot("Golden Sword", 0.03f),
                new ItemLoot("Golden Shield", 0.02f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Prioritize(
                new StayCloseToSpawn(7.4f),
                new Follow(7.4f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(3, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Cyclops Noble")]
    public static State CyclopsNoble =>
        new(
            new LootDrop(
                new ItemLoot("Golden Dagger", 0.02f),
                new ItemLoot("Studded Leather Armor", 0.02f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Prioritize(
                new StayCloseToSpawn(7.4f),
                new Follow(7.4f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(3, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Cyclops Prince")]
    public static State CyclopsPrince =>
        new(
            new LootDrop(
                new ItemLoot("Mithril Dagger", 0.02f),
                new ItemLoot("Plate Mail", 0.02f),
                new ItemLoot("Seal of the Divine", 0.01f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Prioritize(
                new StayCloseToSpawn(7.4f),
                new Follow(7.4f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(3, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Cyclops King")]
    public static State CyclopsKing =>
        new(
            new LootDrop(
                new ItemLoot("Golden Sword", 0.02f),
                new ItemLoot("Mithril Armor", 0.02f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Prioritize(
                new StayCloseToSpawn(7.4f),
                new Follow(7.4f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(3, cooldownMS: 1000, targeted: true)
        );
}
