using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Lord Ruthven")]
    public static State LordRuthven =>
        new(
            new LootDrop(
                new ItemLoot("Potion of Attack", 0.5f, 0.01f),
                new ItemLoot("Potion of Dexterity", 0.5f, 0.01f),
                new ItemLoot("Potion of Wisdom", 0.5f, 0.01f),
                new ItemLoot("Manor Key", 0.01f, 0.01f),
                new ItemLoot("Holy Water", 0.5f, 0.01f),
                new ItemLoot("Chasuble of Holy Light", 0.003f, 0.01f),
                new ItemLoot("St. Abraham's Wand", 0.003f, 0.01f),
                new ItemLoot("Tome of Purification", 0.003f, 0.01f),
                new ItemLoot("Ring of Divine Faith", 0.003f, 0.01f),
                new ItemLoot("Bone Dagger", 0.008f, 0.01f),
                LootTemplates.BasicDrop(0.005f)
            ),
            new ScaleHP(15),
            new DropPortalOnDeath("Realm Portal"),
            new State("default",
                new EntityWithinTransition("spooksters", radius: 8)
            ),
            new State("spooksters",
                new Wander(1.85f),
                new Shoot(10, count: 5, shootAngle: 2, cooldownMS: 900, targeted: true),
                new TimedTransition(6000, "spooksters2")
            ),
            new State("spooksters2",
                new Wander(1.57f),
                new Shoot(8.4f, count: 40, shootAngle: 9, projectilePropsId: 1, cooldownMS: 2750, targeted: true),
                new Shoot(10, count: 5, shootAngle: 2, cooldownMS: 900, targeted: true),
                new TimedTransition(4000, "spooksters3")
            ),
            new State("spooksters3",
                new HealSelf(2250, 4, true),
                new Shoot(8.4f, count: 40, shootAngle: 9, projectilePropsId: 1, cooldownMS: 1500, targeted: true),
                new TimedTransition(4000, "spooksters")
            )
        );

    [CharacterBehavior("Hellhound")]
    public static State Hellhound =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Timelock Orb", 0.01f, 0.5f)
            ),
            new Follow(7.68f, 1, 8, cooldownMS: 0),
            new Shoot(10, count: 5, shootAngle: 7, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Vampire Bat Swarmer")]
    public static State VampireBatSwarmer =>
        new(
            new Follow(9.06f, 1, 8, cooldownMS: 0),
            new Shoot(10, cooldownMS: 200, targeted: true)
        );

    [CharacterBehavior("Lil Feratu")]
    public static State LilFeratu =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.05f),
                new ItemLoot("Steel Helm", 0.01f, 0.5f)
            ),
            new Follow(2.68f, 1, 8, cooldownMS: 0),
            new Shoot(10, count: 6, shootAngle: 2, cooldownMS: 900, targeted: true)
        );

    [CharacterBehavior("Lesser Bald Vampire")]
    public static State LesserBaldVampire =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.05f),
                new ItemLoot("Steel Helm", 0.01f, 0.5f)
            ),
            new Follow(2.68f, 1, 8, cooldownMS: 0),
            new Shoot(10, count: 5, shootAngle: 6, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Nosferatu")]
    public static State Nosferatu =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.05f),
                new ItemLoot("Bone Dagger", 0.01f, 0.5f),
                new ItemLoot("Wand of Death", 0.05f, 0.5f),
                new ItemLoot("Golden Bow", 0.04f, 0.5f),
                new ItemLoot("Steel Helm", 0.05f, 0.5f),
                new ItemLoot("Ring of Paramount Defense", 0.09f, 0.5f)
            ),
            new Wander(2.13f),
            new Shoot(10, count: 5, shootAngle: 2, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
            new Shoot(10, count: 6, shootAngle: 90, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Armor Guard")]
    public static State ArmorGuard =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Glass Sword", 0.01f, 0.5f),
                new ItemLoot("Staff of Destruction", 0.01f, 0.5f),
                new ItemLoot("Golden Shield", 0.01f, 0.5f),
                new ItemLoot("Ring of Paramount Speed", 0.01f, 0.5f)
            ),
            new Wander(1.85f),
            new TossObject("RockBomb", 7, cooldownMS: 3000),
            new Shoot(10, predictive: 7, cooldownMS: 1000, targeted: true),
            new Shoot(10, projectilePropsId: 1, cooldownMS: 750, targeted: true)
        );

    [CharacterBehavior("Coffin Creature")]
    public static State CoffinCreature =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f)
            ),
            new Spawn("Lil Feratu", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
            new Shoot(10, cooldownMS: 700, targeted: true)
        );

    [CharacterBehavior("RockBomb")]
    public static State RockBomb =>
        new(
            new State("Wait",
                new TimedTransition(1111, "boom")
            ),
            new State("boom",
                new Shoot(8.4f, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 90, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 180, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 270, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 45, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 135, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 235, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 315, cooldownMS: 1000),
                new Suicide()
            )
        );

    [CharacterBehavior("Coffin")]
    public static State Coffin =>
        new(
            new LootDrop(
                new ItemLoot("Holy Water", 1, 0.5f),
                new ItemLoot("Potion of Attack", 0.5f, 0.5f),
                new ItemLoot("Chasuble of Holy Light", 0.01f, 0.5f),
                new ItemLoot("St. Abraham's Wand", 0.01f, 0.5f),
                new ItemLoot("Tome of Purification", 0.001f, 0.5f),
                new ItemLoot("Ring of Divine Faith", 0.01f, 0.5f),
                new ItemLoot("Bone Dagger", 0.08f, 0.5f),
                new TierLoot(7, ItemType.Weapon, 0.05f, 0.5f),
                new TierLoot(6, ItemType.Armor, 0.2f, 0.5f),
                new TierLoot(4, ItemType.Ability, 0.15f, 0.5f)
            ),
            new State("Coffin1",
                new HpLessTransition(0.75f, "Coffin2")
            ),
            new State("Coffin2",
                new Spawn("Vampire Bat Swarmer", maxSpawnsPerReset: 15, minSpawnCount: 15, maxSpawnCount: 15),
                new HpLessTransition(0.4f, "Coffin3")
            ),
            new State("Coffin3",
                new Spawn("Vampire Bat Swarmer", maxSpawnsPerReset: 8, minSpawnCount: 8, maxSpawnCount: 8),
                new Spawn("Nosferatu", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2)
            )
        );

    [CharacterBehavior("Vampire Bat Swarmer 1")]
    public static State VampireBatSwarmer1 =>
        new(
            new Follow(9.06f, 1, 8, cooldownMS: 0),
            new Shoot(10, cooldownMS: 200, targeted: true)
        );
}
