using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Davy Jones")]
    public static State DavyJones =>
        new(
            new LootDrop(
                new ItemLoot("Spirit Dagger", 0.003f, 0.03f),
                new ItemLoot("Spectral Cloth Armor", 0.01f, 0.03f),
                new ItemLoot("Captain's Ring", 0.01f, 0.03f),
                new ItemLoot("Ghostly Prism", 0.01f, 0.03f),
                LootTemplates.BasicDrop(0.005f),
                new ItemLoot("Potion of Wisdom", 1, 0.005f),
                new ItemLoot("Potion of Attack", 1, 0.005f),
                new ItemLoot("Davy's Key", 0.009f, 0.005f),
                new ItemLoot("Ruby Gemstone", 0.02f, 0.005f),
                new ItemLoot("Golden Chalice", 0.025f, 0.005f),
                new ItemLoot("Pearl Necklace", 0.035f, 0.005f)
            ),
            new ScaleHP(20),
            new DropPortalOnDeath("Realm Portal"),
            new State("Waiting",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("turnOff", radius: 10)
            ),
            new State("turnOff", // They're all lit when the dungeon starts
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new ChangeSize(100, 100), // Can't be seen before this
                new SetAltTexture(3),
                new Order(40, "Ghost Lanturn On", "gone"),
                new TimedTransition(500, "Floating")
            ),
            new State("Floating",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(3),
                new Prioritize(
                    new StayCloseToSpawn(1.85f, 8),
                    new Wander(4.07f)
                ),
                new Shoot(10, count: 5, shootAngle: 10, cooldownMS: 1000, targeted: true),
                new Shoot(10, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new EntityWithinTransition("CheckOffLanterns", "Ghost Lanturn On", 40)
            ),
            new State("CheckOffLanterns", // Only the last one makes him vulnerable
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(2),
                new ReturnToSpawn(6.29f),
                new Shoot(10, count: 5, shootAngle: 10, predictive: 0.5f, cooldownMS: 1000, targeted: true),
                new Shoot(10, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Vunerable", "Ghost Lanturn Off", 40)
            ),
            new State("Vunerable",
                new SetAltTexture(5, 6, 500, true),
                new TimedTransition(5000, "deactivate")
            ),
            new State("deactivate",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(4),
                new Order(40, "Ghost Lanturn On", "shoot"),
                new TimedTransition(3500, "Floating")
            )
        );

    // Lights up when it's killed
    [CharacterBehavior("Ghost Lanturn Off")]
    public static State GhostLanturnOff =>
        new(
            new TransformOnDeath("Ghost Lanturn On")
        );

    // Stays lit until Davy Jones turns it off
    [CharacterBehavior("Ghost Lanturn On")]
    public static State GhostLanturnOn =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("idle"),
            new State("shoot",
                new Shoot(10, count: 6, shootAngle: 60, fixedAngle: 0, coolDownOffset: 100, cooldownMS: 9000001),
                new TimedTransition(1000, "gone")
            ),
            new State("gone",
                new Transform("Ghost Lanturn Off")
            )
        );

    [CharacterBehavior("Lost Soul")]
    public static State LostSoul =>
        new(
            new State("Default",
                new Prioritize(
                    new Orbit(2, 3, 20, target: "Ghost of Roger", speedVariance: 0.2f, radiusVariance: 0.2f),
                    new Wander(2.4f)
                ),
                new EntityWithinTransition("Default1", radius: 4)
            ),
            new State("Default1",
                new Charge(22.94f, 8, 2000),
                new TimedTransition(2200, "Blammo")
            ),
            new State("Blammo",
                new Shoot(10, count: 6, shootAngle: 60, cooldownMS: 2000, targeted: true),
                new Suicide()
            )
        );

    [CharacterBehavior("Ghost of Roger")]
    public static State GhostOfRoger =>
        new(
            new State("spawn",
                new Spawn("Lost Soul", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new TimedTransition(100, "Attack")
            ),
            new State("Attack",
                new Shoot(13, cooldownMS: 200, targeted: true),
                new TimedTransition(100, "Attack2")
            ),
            new State("Attack2",
                new Shoot(13, cooldownMS: 200, targeted: true),
                new TimedTransition(100, "Attack3")
            ),
            new State("Attack3",
                new Shoot(13, cooldownMS: 200, targeted: true),
                new TimedTransition(100, "Wait")
            ),
            new State("Wait",
                new TimedTransition(1000, "Attack")
            )
        );

    [CharacterBehavior("Purple Key")]
    public static State PurpleKey =>
        new(
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new EntityWithinTransition("Cycle", radius: 1)
            ),
            new State("Cycle",
                new RemoveEntity(200, "GhostShip PurpleDoor Lf"),
                new RemoveEntity(200, "GhostShip PurpleDoor Rt"),
                new Taunt("Purple Key has been found!"),
                new ShowKey("purple"),
                new Suicide()
            )
        );

    [CharacterBehavior("Red Key")]
    public static State RedKey =>
        new(
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new EntityWithinTransition("Cycle", radius: 1)
            ),
            new State("Cycle",
                new RemoveEntity(200, "GhostShip RedDoor Lf"),
                new RemoveEntity(200, "GhostShip RedDoor Rt"),
                new Taunt("Red Key has been found!"),
                new ShowKey("red"),
                new Suicide()
            )
        );

    [CharacterBehavior("Green Key")]
    public static State GreenKey =>
        new(
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new EntityWithinTransition("Cycle", radius: 1)
            ),
            new State("Cycle",
                new RemoveEntity(200, "GhostShip GreenDoor Lf"),
                new RemoveEntity(200, "GhostShip GreenDoor Rt"),
                new Taunt("Green Key has been found!"),
                new ShowKey("green"),
                new Suicide()
            )
        );

    [CharacterBehavior("Yellow Key")]
    public static State YellowKey =>
        new(
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new EntityWithinTransition("Cycle", radius: 1)
            ),
            new State("Cycle",
                new Taunt("Yellow Key has been found!"),
                new ShowKey("yellow"),
                new RemoveObjectOnDeath("GhostShip YellowDoor Lf", 200),
                new RemoveObjectOnDeath("GhostShip YellowDoor Rt", 200),
                new Suicide()
            )
        );

    [CharacterBehavior("Lil' Ghost Pirate")]
    public static State LilGhostPirate =>
        new(
            new ChangeSize(30, 120),
            new Shoot(10, cooldownMS: 2000, targeted: true),
            new State("Default",
                new Prioritize(
                    new Follow(6.29f, 1, 8, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new TimedTransition(2850, "Default1")
            ),
            new State("Default1",
                new StayAwayFrom(1.85f, 3, 3, cooldownMS: 0),
                new TimedTransition(1850, "Default")
            )
        );

    [CharacterBehavior("Zombie Pirate Sr")]
    public static State ZombiePirateSr =>
        new(
            new Shoot(10, cooldownMS: 2000, targeted: true),
            new State("Default",
                new Prioritize(
                    new Follow(6.29f, 1, 8, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new TimedTransition(2850, "Default1")
            ),
            new State("Default1",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Prioritize(
                    new Follow(7.4f, 1, 8, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new TimedTransition(2850, "Default")
            )
        );

    [CharacterBehavior("Zombie Pirate Jr")]
    public static State ZombiePirateJr =>
        new(
            new Shoot(10, cooldownMS: 2500, targeted: true),
            new State("Default",
                new Prioritize(
                    new Follow(7.4f, 1, 8, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new TimedTransition(2850, "Default1")
            ),
            new State("Default1",
                new Swirl(1.85f, 3, 10),
                new TimedTransition(1850, "Default")
            )
        );

    [CharacterBehavior("Captain Summoner")]
    public static State CaptainSummoner =>
        new(
            new State("Default",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
            )
        );

    [CharacterBehavior("GhostShip Rat")]
    public static State GhostShipRat =>
        new(
            new State("Default",
                new Shoot(10, cooldownMS: 1750, targeted: true),
                new Prioritize(
                    new Follow(6.29f, 1, 8, cooldownMS: 0),
                    new Wander(2.4f)
                )
            )
        );

    [CharacterBehavior("Violent Spirit")]
    public static State ViolentSpirit =>
        new(
            new State("Default",
                new ChangeSize(35, 120),
                new Shoot(10, count: 3, shootAngle: 120, cooldownMS: 1750, targeted: true),
                new Prioritize(
                    new Follow(6.29f, 1, 8, cooldownMS: 0),
                    new Wander(2.4f)
                )
            )
        );

    [CharacterBehavior("School of Ghostfish")]
    public static State SchoolOfGhostfish =>
        new(
            new State("Default",
                new Shoot(10, count: 3, shootAngle: 18, cooldownMS: 4000, targeted: true),
                new Wander(2.4f)
            )
        );
}
