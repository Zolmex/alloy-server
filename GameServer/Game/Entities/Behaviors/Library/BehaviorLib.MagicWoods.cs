using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("MW Drac")]
    public static State MWDrac =>
        new(
            new State("Shoot",
                new Wander(3.51f),
                new Shoot(8, count: 5, shootAngle: 72, cooldownMS: 1500)
            )
        );

    [CharacterBehavior("MW Gharr")]
    public static State MWGharr =>
        new(
            new State("Shoot",
                new Prioritize(
                    new Follow(6.29f, 2, 10, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new Shoot(8, predictive: 1, cooldownMS: 600, targeted: true)
            )
        );

    [CharacterBehavior("MW Iatho")]
    public static State MWIatho =>
        new(
            new State("Shoot",
                new Prioritize(
                    new Follow(6.29f, 2, 10, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new AOE(2, 35, 1000, 1, color: 0x0000FF, damageColor: 0x0000FF)
            )
        );

    [CharacterBehavior("MW Issz")]
    public static State MWIssz =>
        new(
            new State("Attack",
                new Follow(6.29f, 2, 10, cooldownMS: 0),
                new Shoot(0.5f, cooldownMS: 500, targeted: true),
                new EntityWithinTransition("Utanu", "MW Utanu", 10),
                new EntityWithinTransition("Deyst", "MW Deyst", 10)
            ),
            new State("Deyst",
                new Orbit(3, 3, 10, target: "MW Deyst", speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(0.5f, cooldownMS: 500, targeted: true),
                new EntityWithinTransition("Utanu", "MW Utanu", 10),
                new EntityNotWithinTransition("Attack", "MW Utanu", 10),
                new EntityNotWithinTransition("Attack", "MW Deyst", 10)
            ),
            new State("Utanu",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(3, 3, 10, target: "MW Utanu", speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(0.5f, cooldownMS: 200, targeted: true),
                new EntityWithinTransition("Deyst", "MW Deyst", 10),
                new EntityNotWithinTransition("Attack", "MW Utanu", 10),
                new EntityNotWithinTransition("Attack", "MW Deyst", 10)
            )
        );

    [CharacterBehavior("MW Lauk")]
    public static State MWLauk =>
        new(
            new State("Shoot",
                new Prioritize(
                    new Follow(6.29f, 10, 10, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new Shoot(8, count: 3, shootAngle: 7, predictive: 2, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Lorz")]
    public static State MWLorz =>
        new(
            new State("Shoot",
                new Prioritize(
                    new Follow(6.29f, 2, 10, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new Shoot(5, predictive: 1, coolDownOffset: 1000, cooldownMS: 2000, targeted: true),
                new Shoot(5, count: 2, shootAngle: 30, predictive: 1, coolDownOffset: 2000, cooldownMS: 2000,
                    targeted: true)
            )
        );

    [CharacterBehavior("MW Orothi")]
    public static State MWOrothi =>
        new(
            new State("Shoot",
                new Prioritize(
                    new Follow(6.29f, 0.5f, 10, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new EntityWithinTransition("BOMB", radius: 1.5f)
            ),
            new State("BOMB",
                new Shoot(8, count: 6, shootAngle: 60, fixedAngle: 30, cooldownMS: 200),
                new Suicide()
            )
        );

    [CharacterBehavior("MW Radph")]
    public static State MWRadph =>
        new(
            new Orbit(3, 2, 10, target: "MW Vorv", speedVariance: 0.3f, radiusVariance: 0.3f),
            new HealGroup(8, "Unspawned Greater Fairies", 2000, 40),
            new State("Shoot",
                new Wander(11.84f),
                new Shoot(0.5f, predictive: 1, cooldownMS: 400, targeted: true)
            )
        );

    [CharacterBehavior("MW Ril")]
    public static State MWRil =>
        new(
            new State("Shoot",
                new Follow(6.29f, 4, 10, cooldownMS: 0, followTimeMS: 4000, restTimeMS: 1000),
                new Orbit(3, 2, 4, speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new TimedTransition(4000, "Stationary")
            ),
            new State("Stationary",
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 1, fixedAngle: 30, rotateAngle: 15,
                    cooldownMS: 500),
                new TimedTransition(4000, "Shoot")
            )
        );

    [CharacterBehavior("MW Sek")]
    public static State MWSek =>
        new(
            new State("STAY",
                new EntityWithinTransition("ATTACK", radius: 10)
            ),
            new State("ATTACK",
                new Follow(6.29f, 0.4f, 10, cooldownMS: 0),
                new Shoot(0.5f, cooldownMS: 200, targeted: true)
            )
        );

    [CharacterBehavior("MW Serl")]
    public static State MWSerl =>
        new(
            new State("Shoot",
                new Wander(6.29f),
                new Shoot(8, cooldownMS: 200, targeted: true)
            )
        );

    [CharacterBehavior("MW Seus")]
    public static State MWSeus =>
        new(
            new Wander(6.29f),
            new State("Chase",
                new Follow(6.29f, 2, 10, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 1000),
                new Shoot(7, coolDownOffset: 500, cooldownMS: 1000, targeted: true),
                new Shoot(7, count: 2, shootAngle: 8, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 1000,
                    targeted: true)
            )
        );

    [CharacterBehavior("MW Tal")]
    public static State MWTal =>
        new(
            new State("Shoot",
                new Swirl(4, 3, 10, false),
                new AOE(3, 30, 1000, 9, color: 0xFFFF00, damageColor: 0xFFFF00)
            )
        );

    [CharacterBehavior("MW Uoro")]
    public static State MWUoro =>
        new(
            new State("Shoot",
                new Wander(6.29f),
                new Shoot(10, count: 3, shootAngle: 7, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Zhiar")]
    public static State MWZhiar =>
        new(
            new State("Shoot",
                new StayAwayFrom(6.29f, 5, 5, cooldownMS: 0),
                new Shoot(7, count: 2, shootAngle: 15, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Deyst")]
    public static State MWDeyst =>
        new(
            new EntityWithinTransition("Utanu", "MW Utanu", 10),
            new State("Attack",
                new Follow(6.29f, 0.5f, 10, cooldownMS: 0),
                new Shoot(0.5f, cooldownMS: 200, targeted: true)
            ),
            new State("Utanu",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new EntityNotWithinTransition("Attack", "MW Utanu", 10),
                new Orbit(3, 3, 10, target: "MW Utanu", speedVariance: 0.3f, radiusVariance: 0.3f)
            )
        );

    [CharacterBehavior("MW Eango")]
    public static State MWEango =>
        new(
            new State("Orbit",
                new Orbit(3, 1.5f, 10, target: "MW Vorv", speedVariance: 0.3f, radiusVariance: 0.3f),
                new HealGroup(8, "MW Vorv", 2500, 50),
                new Shoot(0.5f, cooldownMS: 200, targeted: true),
                new EntitiesNotWithinTransition(10, "Wander", "MW Vorv")
            ),
            new State("Wander",
                new Wander(6.29f),
                new Shoot(1, cooldownMS: 200, targeted: true),
                new EntityWithinTransition("Orbit", "MW Vorv", 10)
            )
        );

    [CharacterBehavior("MW Eati")]
    public static State MWEati =>
        new(
            new Wander(6.29f),
            new State("Shoot",
                new Follow(7.4f, 2, 10, cooldownMS: 0),
                new Shoot(10, count: 2, shootAngle: 40, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 20, projectilePropsId: 1, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Ehoni")]
    public static State MWEhoni =>
        new(
            new Wander(6.29f),
            new State("Attack",
                new Shoot(10, count: 5, shootAngle: 8, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Iawa")]
    public static State MWIawa =>
        new(
            new Wander(6.29f),
            new State("Shoot",
                new Follow(6.29f, 1, 10, cooldownMS: 0),
                new Shoot(1, count: 6, shootAngle: 60, fixedAngle: 30, cooldownMS: 1000)
            )
        );

    [CharacterBehavior("MW Laen")]
    public static State MWLaen =>
        new(
            new State("Shoot",
                new Follow(6.29f, 4, 10, cooldownMS: 0, followTimeMS: 4000, restTimeMS: 1000),
                new Orbit(3, 2, 4, speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new TimedTransition(4000, "Stationary")
            ),
            new State("Stationary",
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 1, fixedAngle: 30, rotateAngle: 15,
                    cooldownMS: 500),
                new TimedTransition(4000, "Shoot")
            )
        );

    [CharacterBehavior("MW Odaru")]
    public static State MWOdaru =>
        new(
            new State("Shoot",
                new Wander(4.62f),
                new Shoot(5, count: 7, shootAngle: 51.5f, fixedAngle: -154.5f, cooldownMS: 1000)
            )
        );

    [CharacterBehavior("MW Rilr")]
    public static State MWRilr =>
        new(
            new State("Shoot",
                new StayAwayFrom(6.29f, 5, 5, cooldownMS: 0),
                new Shoot(7, count: 3, shootAngle: 9, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Risrr")]
    public static State MWRisrr =>
        new(
            new State("Shoot",
                new Prioritize(
                    new Follow(11.84f, 0.5f, 10, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new EntityWithinTransition("BOMB", radius: 1.5f)
            ),
            new State("BOMB",
                new Shoot(8, count: 8, shootAngle: 45, fixedAngle: 22.5f, cooldownMS: 200),
                new Suicide()
            )
        );

    [CharacterBehavior("MW SayIt")]
    public static State MWSayIt =>
        new(
            new State("STAY",
                new Wander(6.29f),
                new TimedTransition(3000, "ATTACK")
            ),
            new State("ATTACK",
                new Charge(9.06f, 8, 2000),
                new AOE(3, 45, 3000, 8, cooldownOffset: 1000, color: 0x0000FF, damageColor: 0x0000FF),
                new AOE(3, 45, 3000, 8, cooldownOffset: 2000, color: 0x0000FF, damageColor: 0x0000FF),
                new AOE(3, 45, 3000, 8, cooldownOffset: 3000, color: 0x0000FF, damageColor: 0x0000FF),
                new TimedTransition(3000, "STAY")
            )
        );

    [CharacterBehavior("MW Scheev")]
    public static State MWScheev =>
        new(
            new State("Chase",
                new Follow(6.29f, 3, 10, cooldownMS: 0),
                new Shoot(7.5f, cooldownMS: 1000, targeted: true),
                new TimedTransition(3000, "Circle")
            ),
            new State("Circle",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Swirl(4, 3, 10, false),
                new TimedTransition(3000, "Chase")
            )
        );

    [CharacterBehavior("MW Tiar")]
    public static State MWTiar =>
        new(
            new State("Chase",
                new Follow(6.29f, 3, 10, cooldownMS: 0),
                new Shoot(6, cooldownMS: 800, targeted: true)
            )
        );

    [CharacterBehavior("MW Vorck")]
    public static State MWVorck =>
        new(
            new State("Shoot",
                new Swirl(3, 3, 10, false),
                new AOE(3, 30, 1000, 9, color: 0xFFFF00, damageColor: 0xFFFF00)
            )
        );

    [CharacterBehavior("MW Yangu")]
    public static State MWYangu =>
        new(
            new Wander(1.85f),
            new State("Shoot",
                new Shoot(10, count: 2, shootAngle: 10, predictive: 2, cooldownMS: 1000, targeted: true),
                new TransformOnDeath("MW Lauk", min: 2, max: 3)
            )
        );

    [CharacterBehavior("MW Yimi")]
    public static State MWYimi =>
        new(
            new Wander(1.85f),
            new State("Shoot",
                new Follow(6.29f, 3, 10, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 3000),
                new Shoot(7, count: 2, shootAngle: 7, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Darq")]
    public static State MWDarq =>
        new(
            new State("Shoot",
                new Wander(4.62f),
                new Shoot(8, count: 7, shootAngle: 7, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Eashy")]
    public static State MWEashy =>
        new(
            new State("Shoot",
                new BackAndForth(3.51f, 6),
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new Spawn("MW Sek", maxSpawnsPerReset: 9, minSpawnCount: 9, maxSpawnCount: 9)
            )
        );

    [CharacterBehavior("MW Eendi")]
    public static State MWEendi =>
        new(
            new Wander(4.62f),
            new State("Shoot",
                new Charge(9.06f, 8, 2000),
                new AOE(4, 55, 3000, 8, cooldownOffset: 1000, color: 0x0000FF, damageColor: 0x0000FF),
                new AOE(4, 55, 3000, 8, cooldownOffset: 2000, color: 0x0000FF, damageColor: 0x0000FF),
                new AOE(4, 55, 3000, 8, cooldownOffset: 3000, color: 0x0000FF, damageColor: 0x0000FF)
            )
        );

    [CharacterBehavior("MW Idrae")]
    public static State MWIdrae =>
        new(
            new State("Attack",
                new Follow(2.96f, 4, 10, cooldownMS: 0),
                new Shoot(6.5f, count: 9, shootAngle: 40, cooldownMS: 1000)
            )
        );

    [CharacterBehavior("MW Iri")]
    public static State MWIri =>
        new(
            new State("Shoot",
                new Swirl(3, 3, 10, false),
                new AOE(6, 70, 1000, 6, color: 0xFFFF00, damageColor: 0xFFFF00)
            )
        );

    [CharacterBehavior("MW Itani")]
    public static State MWItani =>
        new(
            new State("Shoot",
                new Follow(2.4f, 1, 10, cooldownMS: 0),
                new Shoot(6.5f, cooldownMS: 500, targeted: true)
            )
        );

    [CharacterBehavior("MW Oalei")]
    public static State MWOalei =>
        new(
            new Follow(6.29f, 2, 10, cooldownMS: 0),
            new State("Shoot",
                new Shoot(14, cooldownMS: 700, targeted: true),
                new HpLessTransition(0.5f, "Spawn")
            ),
            new State("Spawn",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 4000),
                new Spawn("MW Yimi", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
                new Spawn("MW Seus", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
                new Shoot(14, cooldownMS: 700, targeted: true)
            )
        );

    [CharacterBehavior("MW Oeti")]
    public static State MWOeti =>
        new(
            new State("Shoot",
                new Follow(6.29f, 4, 10, cooldownMS: 0, followTimeMS: 4000, restTimeMS: 1000),
                new Orbit(3, 2, 4, speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new TimedTransition(4000, "Stationary")
            ),
            new State("Stationary",
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 1, fixedAngle: 30, rotateAngle: 15,
                    cooldownMS: 500),
                new TimedTransition(4000, "Shoot")
            )
        );

    [CharacterBehavior("MW Oshyu")]
    public static State MWOshyu =>
        new(
            new State("Shoot",
                new Follow(6.29f, 4, 10, cooldownMS: 0),
                new Orbit(3, 3, 5, speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(10, count: 5, shootAngle: 72, cooldownMS: 1000)
            )
        );

    [CharacterBehavior("MW Queq")]
    public static State MWQueq =>
        new(
            new State("DAMN",
                new StayAwayFrom(11.84f, 5, 5, cooldownMS: 0),
                new Shoot(7, count: 4, shootAngle: 8, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Rayr")]
    public static State MWRayr =>
        new(
            new State("Shoot",
                new Follow(6.29f, 1, 10, cooldownMS: 0),
                new EntityWithinTransition("EXPLODE", radius: 1.5f)
            ),
            new State("EXPLODE",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, persist: true),
                new Flash(0xFFFFFF, 1, 1),
                new Shoot(8, count: 8, shootAngle: 45, fixedAngle: 22.5f, cooldownMS: 1000),
                new Suicide()
            )
        );

    [CharacterBehavior("MW Urake")]
    public static State MWUrake =>
        new(
            new Wander(1.85f),
            new State("STAY",
                new Shoot(8, predictive: 2, cooldownMS: 800, targeted: true),
                new TransformOnDeath("MW Yangu", min: 3, max: 4)
            )
        );

    [CharacterBehavior("MW Utanu")]
    public static State MWUtanu =>
        new(
            new Wander(1.29f),
            new State("Shoot",
                new StayAwayFrom(11.84f, 3, 3, cooldownMS: 0),
                new Shoot(4, count: 5, shootAngle: 8, cooldownMS: 800, targeted: true)
            )
        );

    [CharacterBehavior("MW Vorv")]
    public static State MWVorv =>
        new(
            new State("Shoot",
                new Follow(6.29f, 1, 10, cooldownMS: 0),
                new Shoot(8, count: 2, shootAngle: 45, cooldownMS: 1000, targeted: true),
                new Shoot(8, count: 2, shootAngle: 20, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("MW Fountain Spirit")]
    public static State MWFountainSpirit =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Potion of Mana", 0.5f, 0.005f),
                new ItemLoot("Potion of Vitality", 1, 0.005f),
                new ItemLoot("Potion of Wisdom", 0.5f, 0.005f),
                new ItemLoot("Magic Woods Key", 0.01f, 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new ScaleHP(20),
            new StayCloseToSpawn(4.07f, 20),
            new State("Missing Healing Weirdo",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 5000),
                new HealSelf(1500, 1000),
                new ReturnToSpawn(11.84f, 1),
                new Flash(0x00D0E2, 1, 1000),
                new ChangeSize(20, 100),
                new TimedTransition(5000, TransitionType.Random, "P1", "P2", "P3", "P4", "P5")
            ),
            new State("Random",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 5000),
                new TimedTransition(5000, TransitionType.Random, "P1", "P2", "P3", "P4", "P5")
            ),
            new State("P1",
                new Prioritize(
                    new Follow(3.51f, 3, 12, cooldownMS: 0),
                    new Wander(4.62f)
                ),
                new Shoot(17, count: 3, shootAngle: 10, predictive: 2, cooldownMS: 1000, targeted: true),
                new TimedTransition(12000, "Random")
            ),
            new State("P2",
                new Orbit(3, 3.4f, 16, speedVariance: 0.3f, radiusVariance: 0.3f),
                new Shoot(16, count: 7, shootAngle: 12, projectilePropsId: 10, cooldownMS: 1000, targeted: true),
                new Shoot(16, count: 2, shootAngle: 24, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                new TimedTransition(12000, "Random")
            ),
            new State("P3",
                new Shoot(16, count: 8, shootAngle: 45, projectilePropsId: 2, fixedAngle: 22.5f, rotateAngle: 8,
                    cooldownMS: 500),
                new Shoot(16, projectilePropsId: 3, predictive: 0.5f, cooldownMS: 1000, targeted: true),
                new TimedTransition(12000, "Random")
            ),
            new State("P4",
                new Shoot(16, count: 9, shootAngle: 40, projectilePropsId: 8, cooldownMS: 1000),
                new Shoot(16, count: 4, shootAngle: 18, projectilePropsId: 7, predictive: 2, cooldownMS: 1000,
                    targeted: true),
                new TimedTransition(12000, "Random")
            ),
            new State("P5",
                new Shoot(5.5f, count: 5, shootAngle: 4, projectilePropsId: 9, cooldownMS: 1000, targeted: true),
                new Shoot(16, projectilePropsId: 4, cooldownMS: 500, targeted: true),
                new Shoot(16, projectilePropsId: 5, cooldownMS: 500, targeted: true),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 500, targeted: true),
                new TimedTransition(12000, "Random")
            )
        );

    [CharacterBehavior("MW Big Fountain Top")]
    public static State MWBigFountainTop =>
        new(
            new State("Waiting",
                new EntityWithinTransition("Greeting", radius: 16)
            ),
            new State("Greeting",
                new Taunt(
                    "Ah, so you must be the guest I have felt the presence of! Strike my flowing waters and I shall richly reward you!",
                    range: 15),
                new TimedTransition(6000, "Open")
            ),
            new State("Open",
                new Spawn("MW Fountain Spirit", maxSpawnsPerReset: 1),
                new RemoveEntity(4, "MW Fountain Inner Left"),
                new RemoveEntity(4, "MW Fountain Inner Right"),
                new RemoveEntity(4, "MW Fountain Inner Top"),
                new RemoveEntity(4, "MW Fountain Inner Bottom"),
                new RemoveEntity(4, "MW Fountain Inner Bottom Left"),
                new RemoveEntity(4, "MW Fountain Inner Bottom Right"),
                new RemoveEntity(4, "MW Fountain Inner Top Left"),
                new RemoveEntity(4, "MW Fountain Inner Top Right"),
                new Suicide()
            )
        );
}
