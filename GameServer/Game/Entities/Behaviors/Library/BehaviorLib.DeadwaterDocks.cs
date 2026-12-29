using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Deadwater Docks Parrot")]
    public static State DeadwaterDocksParrot =>
        new(
            new EntityNotWithinTransition("rip", "Jon Bilgewater the Pirate King", 90000),
            new State("CircleOrWander",
                new Prioritize(
                    new Orbit(3, 2, 5, target: "Parrot Cage", speedVariance: 0.3f, radiusVariance: 0.3f),
                    new Wander(6.29f)
                )
            ),
            new State("Orbit&HealJon",
                new Orbit(3, 2, 20, target: "Jon Bilgewater the Pirate King", speedVariance: 0.3f,
                    radiusVariance: 0.3f),
                new HealSelf(2000, 100)
            ),
            new State("rip",
                new Suicide()
            )
        );

    [CharacterBehavior("Parrot Cage")]
    public static State ParrotCage =>
        new(
            new EntityNotWithinTransition("NoSpawn", "Jon Bilgewater the Pirate King", 90000),
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("NoSpawn"),
            new State("SpawnParrots",
                new Reproduce("Deadwater Docks Parrot", cooldownMs: 2500, maxDensity: 5, densityRadius: 5,
                    cooldownOffsetMs: 2500)
            )
        );

    [CharacterBehavior("Deadwater Docks Lieutenant")]
    public static State DeadwaterDocksLieutenant =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Health Potion", 0.1f)
            ),
            new Follow(11.84f, 1, 8, cooldownMS: 0),
            new Shoot(8, cooldownMS: 1000, targeted: true),
            new TossObject("Bottled Evil Water", 5, cooldownMS: 6750)
        );

    [CharacterBehavior("Deadwater Docks Veteran")]
    public static State DeadwaterDocksVeteran =>
        new(
            new LootDrop(
                new TierLoot(10, ItemType.Weapon, 0.05f),
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Health Potion", 0.1f)
            ),
            new Follow(6.29f, 1, 8, cooldownMS: 0),
            new Shoot(8, cooldownMS: 500, targeted: true)
        );

    [CharacterBehavior("Deadwater Docks Admiral")]
    public static State DeadwaterDocksAdmiral =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Health Potion", 0.1f)
            ),
            new Follow(11.84f, 1, 8, cooldownMS: 0),
            new Shoot(8, count: 3, shootAngle: 10, cooldownMS: 1325, targeted: true)
        );

    [CharacterBehavior("Deadwater Docks Brawler")]
    public static State DeadwaterDocksBrawler =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Health Potion", 0.1f)
            ),
            new Follow(9.06f, 1, 8, cooldownMS: 0),
            new Shoot(8, cooldownMS: 350, targeted: true)
        );

    [CharacterBehavior("Deadwater Docks Sailor")]
    public static State DeadwaterDocksSailor =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Health Potion", 0.1f)
            ),
            new Follow(7.96f, 1, 8, cooldownMS: 0),
            new Shoot(8, cooldownMS: 525, targeted: true)
        );

    [CharacterBehavior("Deadwater Docks Commander")]
    public static State DeadwaterDocksCommander =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Health Potion", 0.1f)
            ),
            new Follow(5.74f, 1, 8, cooldownMS: 0),
            new Shoot(8, cooldownMS: 900, targeted: true),
            new TossObject("Bottled Evil Water", 5, cooldownMS: 8750)
        );

    [CharacterBehavior("Deadwater Docks Captain")]
    public static State DeadwaterDocksCaptain =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Health Potion", 0.1f)
            ),
            new Follow(3.35f, 1, 8, cooldownMS: 0),
            new Shoot(8, cooldownMS: 3500, targeted: true)
        );

    [CharacterBehavior("Jon Bilgewater the Pirate King")]
    public static State JonBilgewaterThePirateKing =>
        new(
            new LootDrop(
                new ItemLoot("Pirate King's Cutlass", 0.003f, 0.01f),
                new ItemLoot("Deadwater Docks Key", 0.01f, 0.01f),
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Potion of Mana", 0.5f, 0.005f),
                new ItemLoot("Potion of Life", 0.5f, 0.005f),
                new ItemLoot("Potion of Dexterity", 0.25f, 0.005f),
                new ItemLoot("Potion of Speed", 0.25f, 0.005f)
            ),
            new ScaleHP(20),
            new DropPortalOnDeath("Realm Portal"),
            new State("default",
                new EntityWithinTransition("coinphase", radius: 8)
            ),
            new State("Fight",
                new Order(90, "Parrot Cage", "SpawnParrots", repeat: true),
                new DamageTakenTransition(32500, "gotoSpawn"),
                new State("coinphase",
                    new Wander(6.29f),
                    new Shoot(10, cooldownMS: 1200, targeted: true),
                    new TimedTransition(4500, "cannonballs")
                ),
                new State("cannonballs",
                    new Follow(9.06f, 6, 8, cooldownMS: 0),
                    new Shoot(10, count: 7, shootAngle: 30, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                    new TimedTransition(5000, "coinphase")
                )
            ),
            new State("gotoSpawn",
                new ReturnToSpawn(6.29f, 1),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new ConditionEffectBehavior(ConditionEffectIndex.StunImmune),
                new TimedTransition(3500, "blastcannonballs")
            ),
            new State("blastcannonballs",
                new ConditionEffectBehavior(ConditionEffectIndex.StunImmune),
                new Order(90, "Deadwater Docks Parrot", "CircleOrWander", repeat: true),
                new Shoot(10, count: 7, shootAngle: 30, projectilePropsId: 1, cooldownMS: 1750, targeted: true),
                new TimedTransition(6000, "parrotcircle")
            ),
            new State("parrotcircle",
                new ConditionEffectBehavior(ConditionEffectIndex.StunImmune),
                new Order(90, "Deadwater Docks Parrot", "Orbit&HealJon", repeat: true),
                new TimedTransition(6000, "blastcannonballs")
            )
        );

    [CharacterBehavior("Deadwater Docks Macaw")]
    public static State DeadwaterDocksMacaw =>
        new(
            new State("Flying",
                new Prioritize(
                    new Orbit(3, 2, 20, target: "Parrot Cage", speedVariance: 0.3f, radiusVariance: 0.3f),
                    new Wander(6.29f)
                ),
                new Shoot(2, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Gone", "Jon Bilgewater the Pirate King", 90000)
            ),
            new State("Gone",
                new Suicide()
            )
        );
}
