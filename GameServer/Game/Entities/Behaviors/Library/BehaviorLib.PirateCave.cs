using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Dreadstump the Pirate King")]
    public static State DreadstumpThePirateKing =>
        new(
            new LootDrop(
                new ItemLoot("Pirate Cave Key", 0.01f, 0.03f),
                new TierLoot(4, ItemType.Weapon, 0.01f),
                new TierLoot(3, ItemType.Weapon, 0.05f),
                new TierLoot(2, ItemType.Weapon, 0.15f),
                new TierLoot(1, ItemType.Armor, 0.2f),
                new TierLoot(2, ItemType.Armor, 0.1f),
                new TierLoot(3, ItemType.Armor, 0.05f),
                new TierLoot(4, ItemType.Armor, 0.01f),
                new TierLoot(1, ItemType.Ring, 0.1f),
                new ItemLoot("Pirate Rum", 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new State("Idle",
                new EntityWithinTransition("swiggity", radius: 15)
            ),
            new State("swiggity",
                new Prioritize(
                    new StayCloseToSpawn(6.29f, 7),
                    new Wander(2.4f)
                ),
                new Shoot(8, projectilePropsId: 1, predictive: 0.9f, cooldownMS: 2000, targeted: true),
                new Shoot(8, predictive: 0.9f, cooldownMS: 1000, targeted: true),
                new Taunt("Hah! I'll drink my rum out of your skull!||Eat cannonballs!||Arrrr...", coolDownMS: 14000,
                    probability: 0.3f, range: 15)
            )
        );

    [CharacterBehavior("Pirate Lieutenant")]
    public static State PirateLieutenant =>
        new(
            new LootDrop(
                new TierLoot(3, ItemType.Weapon, 0.05f),
                new TierLoot(2, ItemType.Weapon, 0.15f),
                new TierLoot(1, ItemType.Armor, 0.2f),
                new TierLoot(1, ItemType.Ring, 0.1f),
                new ItemLoot("Pirate Rum", 0.01f)
            ),
            new Prioritize(
                new Protect(2.96f, "Dreadstump the Pirate King", protectionRange: 6),
                new Follow(6.29f, 1, 6, cooldownMS: 0),
                new Wander(3.51f)
            ),
            new Shoot(7, predictive: 1, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Pirate Captain")]
    public static State PirateCaptain =>
        new(
            new LootDrop(
                new TierLoot(3, ItemType.Weapon, 0.05f),
                new TierLoot(2, ItemType.Weapon, 0.15f),
                new TierLoot(1, ItemType.Armor, 0.2f),
                new TierLoot(1, ItemType.Ring, 0.1f),
                new ItemLoot("Pirate Rum", 0.01f)
            ),
            new Prioritize(
                new Protect(2.96f, "Dreadstump the Pirate King", protectionRange: 6),
                new Follow(6.29f, 1, 6, cooldownMS: 0),
                new Wander(3.51f)
            ),
            new Shoot(7, predictive: 1, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Pirate Commander")]
    public static State PirateCommander =>
        new(
            new LootDrop(
                new TierLoot(3, ItemType.Weapon, 0.05f),
                new TierLoot(2, ItemType.Weapon, 0.15f),
                new TierLoot(1, ItemType.Armor, 0.2f),
                new TierLoot(1, ItemType.Ring, 0.1f),
                new ItemLoot("Pirate Rum", 0.01f)
            ),
            new Prioritize(
                new Protect(2.96f, "Dreadstump the Pirate King", protectionRange: 6),
                new Wander(3.51f)
            ),
            new Shoot(7, predictive: 1, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Cave Pirate Brawler")]
    public static State CavePirateBrawler =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.2f)
            ),
            new State("that",
                new Prioritize(
                    new Follow(6.29f, 1, 6, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Shoot(5, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("Cave Pirate Sailor")]
    public static State CavePirateSailor =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.2f)
            ),
            new State("booty",
                new Prioritize(
                    new Follow(5.18f, 1, 6, cooldownMS: 0),
                    new Wander(2.96f)
                ),
                new Shoot(5, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("Cave Pirate Cabin Boy")]
    public static State CavePirateCabinBoy =>
        new(
            new LootDrop(
                new TierLoot(1, ItemType.Weapon, 0.4f)
            ),
            new Wander(3.51f)
        );

    [CharacterBehavior("Cave Pirate Macaw")]
    public static State CavePirateMacaw =>
        new(
            new LootDrop(
                new TierLoot(1, ItemType.Ability, 0.2f)
            ),
            new Wander(3.51f)
        );

    [CharacterBehavior("Cave Pirate Moll")]
    public static State CavePirateMoll =>
        new(
            new LootDrop(
                new TierLoot(1, ItemType.Ability, 0.2f)
            ),
            new Wander(1.29f)
        );

    [CharacterBehavior("Cave Pirate Monkey")]
    public static State CavePirateMonkey =>
        new(
            new LootDrop(
                new TierLoot(1, ItemType.Ability, 0.2f)
            ),
            new Wander(1.29f)
        );

    [CharacterBehavior("Cave Pirate Parrot")]
    public static State CavePirateParrot =>
        new(
            new LootDrop(
                new TierLoot(1, ItemType.Ability, 0.2f)
            ),
            new Wander(1.29f)
        );

    [CharacterBehavior("Cave Pirate Hunchback")]
    public static State CavePirateHunchback =>
        new(
            new LootDrop(
                new TierLoot(1, ItemType.Ability, 0.2f)
            ),
            new Wander(3.51f)
        );

    [CharacterBehavior("Cave Pirate Veteran")]
    public static State CavePirateVeteran =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.2f)
            ),
            new State("woot",
                new Prioritize(
                    new Follow(6.29f, 1, 6, cooldownMS: 0),
                    new Wander(2.96f)
                ),
                new Shoot(5, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("Pirate Admiral")]
    public static State PirateAdmiral =>
        new(
            new LootDrop(
                new TierLoot(3, ItemType.Weapon, 0.05f),
                new TierLoot(2, ItemType.Weapon, 0.15f),
                new TierLoot(1, ItemType.Armor, 0.2f),
                new TierLoot(2, ItemType.Armor, 0.1f),
                new TierLoot(1, ItemType.Ring, 0.1f),
                new ItemLoot("Pirate Rum", 0.01f)
            ),
            new Prioritize(
                new Protect(2.96f, "Dreadstump the Pirate King", protectionRange: 6),
                new Follow(6.29f, 1, 6, cooldownMS: 0),
                new Wander(3.51f)
            ),
            new Shoot(7, predictive: 1, cooldownMS: 1500, targeted: true)
        );
}
