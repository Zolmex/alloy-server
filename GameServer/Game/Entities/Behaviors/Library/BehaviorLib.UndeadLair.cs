using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Septavius the Ghost God")]
    public static State SeptaviusTheGhostGod =>
        new(
            new LootDrop(
                new TierLoot(11, ItemType.Weapon, 0.07f, 0.01f),
                new TierLoot(11, ItemType.Armor, 0.07f, 0.01f),
                new TierLoot(4, ItemType.Ring, 0.1f, 0.01f),
                new TierLoot(5, ItemType.Ring, 0.07f, 0.01f),
                new TierLoot(4, ItemType.Ability, 0.1f, 0.01f),
                new TierLoot(5, ItemType.Ability, 0.07f, 0.01f),
                new ItemLoot("Potion of Wisdom", 1, 0.01f),
                new ItemLoot("Doom Bow", 0.005f, 0.01f),
                new ItemLoot("Undead Lair Key", 0.009f, 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new State("waiting",
                new EntityWithinTransition("transition1", radius: 14)
            ),
            new State("transition",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0x00FF00, 0.25, 12),
                new Wander(1.29f),
                new State("transition1",
                    new TimedTransition(3000, "spiral")
                ),
                new State("transition2",
                    new TimedTransition(3000, "ring")
                ),
                new State("transition3",
                    new TimedTransition(3000, "quiet")
                ),
                new State("transition4",
                    new TimedTransition(3000, "spawn")
                )
            ),
            new State("spiral",
                new Spawn("Lair Ghost Archer", maxSpawnsPerReset: 1),
                new Spawn("Lair Ghost Knight", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
                new Spawn("Lair Ghost Mage", maxSpawnsPerReset: 1),
                new Spawn("Lair Ghost Rogue", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
                new Spawn("Lair Ghost Paladin", maxSpawnsPerReset: 1),
                new Spawn("Lair Ghost Warrior", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
                new Shoot(20, count: 3, shootAngle: 120, cooldownMS: 1000),
                new Shoot(20, count: 3, shootAngle: 120, fixedAngle: 5, coolDownOffset: 200, cooldownMS: 1000),
                new Shoot(20, count: 3, shootAngle: 120, fixedAngle: 10, coolDownOffset: 400, cooldownMS: 1000),
                new Shoot(20, count: 5, shootAngle: 20, predictive: 1, cooldownMS: 700, targeted: true),
                new Shoot(10, count: 3, shootAngle: 120, fixedAngle: 72, coolDownOffset: 600, cooldownMS: 1000),
                new Shoot(10, count: 3, shootAngle: 120, fixedAngle: 96, coolDownOffset: 800, cooldownMS: 1000),
                new TimedTransition(10000, "transition2")
            ),
            new State("ring",
                new Wander(2.4f),
                new Shoot(10, count: 12, shootAngle: 30, projectilePropsId: 4, cooldownMS: 2000, targeted: true),
                new TimedTransition(10000, "transition3")
            ),
            new State("quiet",
                new Wander(1.29f),
                new Shoot(10, count: 8, shootAngle: 45, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 8, shootAngle: 45, projectilePropsId: 1, angleOffset: 22.5f, coolDownOffset: 500,
                    cooldownMS: 1000, targeted: true),
                new Shoot(8, count: 3, shootAngle: 20, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new TimedTransition(10000, "transition4")
            ),
            new State("spawn",
                new Wander(1.29f),
                new Spawn("Ghost Mage of Septavius", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
                new Spawn("Ghost Rogue of Septavius", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
                new Spawn("Ghost Warrior of Septavius", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
                new Reproduce("Ghost Mage of Septavius", cooldownMs: 1000, maxDensity: 2, densityRadius: 10,
                    cooldownOffsetMs: 1000),
                new Reproduce("Ghost Rogue of Septavius", cooldownMs: 1000, maxDensity: 2, densityRadius: 10,
                    cooldownOffsetMs: 1000),
                new Reproduce("Ghost Warrior of Septavius", cooldownMs: 1000, maxDensity: 2, densityRadius: 10,
                    cooldownOffsetMs: 1000),
                new Shoot(8, count: 3, shootAngle: 10, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                new TimedTransition(10000, "quiet")
            )
        );

    [CharacterBehavior("Ghost Mage of Septavius")]
    public static State GhostMageOfSeptavius =>
        new(
            new Prioritize(
                new Protect(4.21f, "Septavius the Ghost God", protectionRange: 6),
                new Follow(4.9f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Ghost Rogue of Septavius")]
    public static State GhostRogueOfSeptavius =>
        new(
            new Prioritize(
                new Follow(4.9f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Ghost Warrior of Septavius")]
    public static State GhostWarriorOfSeptavius =>
        new(
            new Prioritize(
                new Follow(4.9f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Ghost Archer")]
    public static State LairGhostArcher =>
        new(
            new Prioritize(
                new Protect(4.21f, "Septavius the Ghost God", protectionRange: 6),
                new Follow(4.9f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Ghost Knight")]
    public static State LairGhostKnight =>
        new(
            new Prioritize(
                new Follow(4.9f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Ghost Mage")]
    public static State LairGhostMage =>
        new(
            new Prioritize(
                new Protect(4.21f, "Septavius the Ghost God", protectionRange: 6),
                new Follow(4.9f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Ghost Paladin")]
    public static State LairGhostPaladin =>
        new(
            new Prioritize(
                new Follow(4.9f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true),
            new HealSelf(5000, 100, true)
        );

    [CharacterBehavior("Lair Ghost Rogue")]
    public static State LairGhostRogue =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.25f),
                new ItemLoot("Health Potion", 0.25f)
            ),
            new Prioritize(
                new Follow(4.9f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Ghost Warrior")]
    public static State LairGhostWarrior =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.25f),
                new ItemLoot("Health Potion", 0.25f)
            ),
            new Prioritize(
                new Follow(4.9f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Skeleton")]
    public static State LairSkeleton =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(6, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(6.29f, 1, 10, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Lair Skeleton King")]
    public static State LairSkeletonKing =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Armor, 0.2f),
                new TierLoot(6, ItemType.Weapon, 0.2f, 0.5f),
                new TierLoot(7, ItemType.Weapon, 0.1f, 0.5f),
                new TierLoot(8, ItemType.Weapon, 0.05f, 0.5f),
                new TierLoot(6, ItemType.Armor, 0.1f, 0.5f),
                new TierLoot(7, ItemType.Armor, 0.05f, 0.5f),
                new TierLoot(3, ItemType.Ring, 0.1f, 0.5f),
                new TierLoot(3, ItemType.Ability, 0.1f, 0.5f)
            ),
            new Shoot(10, count: 3, shootAngle: 10, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(6.29f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Lair Skeleton Mage")]
    public static State LairSkeletonMage =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(6.29f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Lair Skeleton Swordsman")]
    public static State LairSkeletonSwordsman =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(5, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(6.29f, 5, 10, cooldownMS: 0),
                new Wander(3.51f)
            )
        );

    [CharacterBehavior("Lair Skeleton Veteran")]
    public static State LairSkeletonVeteran =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(5, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(6.29f, 5, 10, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Lair Mummy")]
    public static State LairMummy =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(5.74f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Lair Mummy King")]
    public static State LairMummyKing =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(5.74f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Lair Mummy Pharaoh")]
    public static State LairMummyPharaoh =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Armor, 0.2f),
                new TierLoot(6, ItemType.Weapon, 0.2f, 0.5f),
                new TierLoot(7, ItemType.Weapon, 0.1f, 0.5f),
                new TierLoot(8, ItemType.Weapon, 0.05f, 0.5f),
                new TierLoot(6, ItemType.Armor, 0.1f, 0.5f),
                new TierLoot(7, ItemType.Armor, 0.05f, 0.5f),
                new TierLoot(3, ItemType.Ring, 0.1f, 0.5f),
                new TierLoot(3, ItemType.Ability, 0.1f, 0.5f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(5.74f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Lair Big Brown Slime")]
    public static State LairBigBrownSlime =>
        new(
            new Shoot(10, count: 3, shootAngle: 10, cooldownMS: 500, targeted: true),
            new Wander(1.29f),
            new TransformOnDeath("Lair Little Brown Slime", max: 6)
        );

    [CharacterBehavior("Lair Little Brown Slime")]
    public static State LairLittleBrownSlime =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(10, count: 3, shootAngle: 10, cooldownMS: 500, targeted: true),
            new Prioritize(
                new Protect(1.29f, "Lair Big Brown Slime", acquireRange: 5, protectionRange: 2),
                new Wander(1.29f)
            )
        );

    [CharacterBehavior("Lair Big Black Slime")]
    public static State LairBigBlackSlime =>
        new(
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Wander(1.29f),
            new TransformOnDeath("Lair Little Black Slime", max: 4)
        );

    [CharacterBehavior("Lair Medium Black Slime")]
    public static State LairMediumBlackSlime =>
        new(
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Wander(1.29f),
            new TransformOnDeath("Lair Little Black Slime", max: 4)
        );

    [CharacterBehavior("Lair Little Black Slime")]
    public static State LairLittleBlackSlime =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Wander(1.29f)
        );

    [CharacterBehavior("Lair Construct Giant")]
    public static State LairConstructGiant =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Armor, 0.2f),
                new TierLoot(6, ItemType.Weapon, 0.2f, 0.5f),
                new TierLoot(7, ItemType.Weapon, 0.1f, 0.5f),
                new TierLoot(8, ItemType.Weapon, 0.05f, 0.5f),
                new TierLoot(6, ItemType.Armor, 0.1f, 0.5f),
                new TierLoot(7, ItemType.Armor, 0.05f, 0.5f),
                new TierLoot(3, ItemType.Ring, 0.1f, 0.5f),
                new TierLoot(3, ItemType.Ability, 0.1f, 0.5f)
            ),
            new Prioritize(
                new Follow(5.18f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(10, count: 3, shootAngle: 20, cooldownMS: 1000, targeted: true),
            new Shoot(10, projectilePropsId: 1, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Construct Titan")]
    public static State LairConstructTitan =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Armor, 0.2f),
                new TierLoot(6, ItemType.Weapon, 0.2f, 0.5f),
                new TierLoot(7, ItemType.Weapon, 0.1f, 0.5f),
                new TierLoot(8, ItemType.Weapon, 0.05f, 0.5f),
                new TierLoot(6, ItemType.Armor, 0.1f, 0.5f),
                new TierLoot(7, ItemType.Armor, 0.05f, 0.5f),
                new TierLoot(3, ItemType.Ring, 0.1f, 0.5f),
                new TierLoot(3, ItemType.Ability, 0.1f, 0.5f)
            ),
            new Prioritize(
                new Follow(5.18f, 7, 10, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(10, count: 3, shootAngle: 20, cooldownMS: 1000, targeted: true),
            new Shoot(10, count: 3, shootAngle: 20, projectilePropsId: 1, coolDownOffset: 100, cooldownMS: 2000,
                targeted: true)
        );

    [CharacterBehavior("Lair Brown Bat")]
    public static State LairBrownBat =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Prioritize(
                new Charge(17.39f, 8, 2000),
                new Wander(1.29f)
            ),
            new Shoot(3, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Ghost Bat")]
    public static State LairGhostBat =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Prioritize(
                new Charge(17.39f, 8, 2000),
                new Wander(1.29f)
            ),
            new Shoot(3, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Lair Reaper")]
    public static State LairReaper =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Armor, 0.2f),
                new TierLoot(6, ItemType.Weapon, 0.2f, 0.5f),
                new TierLoot(7, ItemType.Weapon, 0.1f, 0.5f),
                new TierLoot(8, ItemType.Weapon, 0.05f, 0.5f),
                new TierLoot(6, ItemType.Armor, 0.1f, 0.5f),
                new TierLoot(7, ItemType.Armor, 0.05f, 0.5f),
                new TierLoot(3, ItemType.Ring, 0.1f, 0.5f),
                new TierLoot(3, ItemType.Ability, 0.1f, 0.5f)
            ),
            new Shoot(3, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(7.96f, 1, 10, cooldownMS: 0),
                new Wander(1.29f)
            )
        );

    [CharacterBehavior("Lair Vampire")]
    public static State LairVampire =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.05f),
                new ItemLoot("Health Potion", 0.05f)
            ),
            new Shoot(10, cooldownMS: 500, targeted: true),
            new Shoot(3, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(7.96f, 1, 10, cooldownMS: 0),
                new Wander(1.29f)
            )
        );

    [CharacterBehavior("Lair Vampire King")]
    public static State LairVampireKing =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Armor, 0.2f),
                new TierLoot(6, ItemType.Weapon, 0.2f, 0.5f),
                new TierLoot(7, ItemType.Weapon, 0.1f, 0.5f),
                new TierLoot(8, ItemType.Weapon, 0.05f, 0.5f),
                new TierLoot(6, ItemType.Armor, 0.1f, 0.5f),
                new TierLoot(7, ItemType.Armor, 0.05f, 0.5f),
                new TierLoot(3, ItemType.Ring, 0.1f, 0.5f),
                new TierLoot(3, ItemType.Ability, 0.1f, 0.5f)
            ),
            new Shoot(10, cooldownMS: 500, targeted: true),
            new Shoot(3, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(7.96f, 1, 10, cooldownMS: 0),
                new Wander(1.29f)
            )
        );

    [CharacterBehavior("Lair Grey Spectre")]
    public static State LairGreySpectre =>
        new(
            new Wander(1.29f),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new AOE(2.5f, 50, 1000, 8)
        );

    [CharacterBehavior("Lair Blue Spectre")]
    public static State LairBlueSpectre =>
        new(
            new Wander(1.29f),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new AOE(2.5f, 70, 1000, 8)
        );

    [CharacterBehavior("Lair White Spectre")]
    public static State LairWhiteSpectre =>
        new(
            new LootDrop(
                new TierLoot(4, ItemType.Ability, 0.15f, 0.5f)
            ),
            new Wander(1.29f),
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new AOE(2.5f, 90, 1000, 8)
        );

    [CharacterBehavior("Lair Burst Trap")]
    public static State LairBurstTrap =>
        new(
            new State("Idle",
                new EntityWithinTransition("Explode", radius: 3)
            ),
            new State("Explode",
                new Shoot(8.4f, count: 12, shootAngle: 30, cooldownMS: 1000, targeted: true),
                new Suicide()
            )
        );

    [CharacterBehavior("Lair Blast Trap")]
    public static State LairBlastTrap =>
        new(
            new State("Idle",
                new EntityWithinTransition("Explode", radius: 3)
            ),
            new State("Explode",
                new Shoot(25, count: 12, shootAngle: 30, cooldownMS: 3000, targeted: true),
                new Suicide()
            )
        );
}
