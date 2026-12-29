using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Woodland Weakness Turret")]
    public static State WoodlandWeaknessTurret =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new Shoot(25, count: 8, shootAngle: 45, coolDownOffset: 2500, cooldownMS: 3000, targeted: true)
        );

    [CharacterBehavior("Woodland Silence Turret")]
    public static State WoodlandSilenceTurret =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new Shoot(25, count: 8, shootAngle: 45, coolDownOffset: 2500, cooldownMS: 3000, targeted: true)
        );

    [CharacterBehavior("Woodland Paralyze Turret")]
    public static State WoodlandParalyzeTurret =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new Shoot(25, count: 8, shootAngle: 45, coolDownOffset: 2500, cooldownMS: 3000, targeted: true)
        );

    [CharacterBehavior("Wooland Armor Squirrel")]
    public static State WoolandArmorSquirrel =>
        new(
            new Prioritize(
                new Follow(4.07f, 2, 8, cooldownMS: 0),
                new StayAwayFrom(6.29f, 4, 4, cooldownMS: 0)
            ),
            new Shoot(25, count: 3, shootAngle: 30, coolDownOffset: 1000, cooldownMS: 700, targeted: true)
        );

    [CharacterBehavior("Woodland Ultimate Squirrel")]
    public static State WoodlandUltimateSquirrel =>
        new(
            new Prioritize(
                new Follow(4.07f, 1, 8, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(25, count: 3, shootAngle: 10, coolDownOffset: 1000, cooldownMS: 900, targeted: true),
            new Shoot(25, count: 3, shootAngle: 35, coolDownOffset: 1000, cooldownMS: 900, targeted: true),
            new Shoot(25, coolDownOffset: 21000, cooldownMS: 1100, targeted: true)
        );

    [CharacterBehavior("Woodland Goblin Mage")]
    public static State WoodlandGoblinMage =>
        new(
            new Prioritize(
                new Follow(3.51f, 2, 8, cooldownMS: 0),
                new StayAwayFrom(6.29f, 4, 4, cooldownMS: 0)
            ),
            new Shoot(55, count: 2, shootAngle: 10, coolDownOffset: 1000, cooldownMS: 900, targeted: true)
        );

    [CharacterBehavior("Woodland Goblin")]
    public static State WoodlandGoblin =>
        new(
            new Follow(5.18f, 1, 8, cooldownMS: 0),
            new Shoot(25, coolDownOffset: 1000, cooldownMS: 900, targeted: true)
        );

    [CharacterBehavior("Woodland Mini Megamoth")]
    public static State WoodlandMiniMegamoth =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f, 0.5f),
                new ItemLoot("Magic Potion", 0.1f, 0.5f)
            ),
            new Prioritize(
                new Protect(5.74f, "Epic Mama Megamoth", protectionRange: 15, reprotectRange: 3),
                new Wander(2.68f)
            ),
            new Shoot(25, count: 3, shootAngle: 20, coolDownOffset: 1000, cooldownMS: 700, targeted: true)
        );

    [CharacterBehavior("Mini Larva")]
    public static State MiniLarva =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.01f, 0.5f),
                new ItemLoot("Magic Potion", 0.01f, 0.5f)
            ),
            new ScaleHP(20),
            new Prioritize(
                new Protect(6.29f, "Murderous Megamoth", protectionRange: 15, reprotectRange: 3),
                new Wander(2.68f)
            ),
            new Shoot(25, count: 6, shootAngle: 60, coolDownOffset: 1200, cooldownMS: 3500, targeted: true)
        );

    [CharacterBehavior("Epic Larva")]
    public static State EpicLarva =>
        new(
            new ScaleHP(20),
            new State("Fight",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Follow(5.18f, 1, 8, cooldownMS: 0),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 50, cooldownMS: 1750),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 140, cooldownMS: 1750),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 240, cooldownMS: 1750),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 325, cooldownMS: 1750),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 1750),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 135, cooldownMS: 1750),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 1750),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 315, cooldownMS: 1750),
                new DamageTakenTransition(12500, "tran")
            ),
            new State("tran",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0xFF0000, 2, 2),
                new TimedTransition(3350, "home")
            ),
            new State("home",
                new TransformOnDeath("Epic Mama Megamoth"),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0xFF0000, 2, 2),
                new Suicide()
            )
        );

    [CharacterBehavior("Epic Mama Megamoth")]
    public static State EpicMamaMegamoth =>
        new(
            new ScaleHP(20),
            new State("Fight",
                new Spawn("Woodland Mini Megamoth", maxSpawnsPerReset: 10, minSpawnCount: 10, maxSpawnCount: 10),
                new Spawn("Woodland Mini Megamoth", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Reproduce("Woodland Mini Megamoth", cooldownMs: 3000, maxDensity: 4, densityRadius: 2,
                    cooldownOffsetMs: 3000),
                new Prioritize(
                    new Charge(9.06f, 8, 2000),
                    new Wander(2.74f)
                ),
                new Shoot(8.4f, fixedAngle: 60, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 150, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 255, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 335, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 50, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 140, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 240, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 325, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 45, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 135, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 235, cooldownMS: 1500),
                new Shoot(8.4f, fixedAngle: 315, cooldownMS: 1500),
                new DamageTakenTransition(14000, "tran")
            ),
            new State("tran",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0xFF0000, 2, 2),
                new TimedTransition(3350, "home")
            ),
            new State("home",
                new TransformOnDeath("Murderous Megamoth"),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0xFF0000, 2, 2),
                new Suicide()
            )
        );

    [CharacterBehavior("Murderous Megamoth")]
    public static State MurderousMegamoth =>
        new(
            new ScaleHP(20),
            new LootDrop(
                new TierLoot(11, ItemType.Armor, 0.1f, 0.01f),
                new TierLoot(12, ItemType.Armor, 0.07f, 0.01f),
                new TierLoot(11, ItemType.Weapon, 0.1f, 0.01f),
                new TierLoot(12, ItemType.Weapon, 0.07f, 0.01f),
                new TierLoot(5, ItemType.Ability, 0.07f, 0.01f),
                new TierLoot(4, ItemType.Ring, 0.15f, 0.01f),
                new TierLoot(5, ItemType.Ring, 0.07f, 0.01f),
                new ItemLoot("Potion of Vitality", 1, 0.01f),
                new ItemLoot("Potion of Vitality", 1, 0.01f),
                new ItemLoot("Potion of Defense", 1, 0.01f),
                new ItemLoot("Potion of Life", 1, 0.01f),
                new ItemLoot("Leaf Bow", 0.01f, 0.01f),
                new ItemLoot("Woodland Labyrinth Key", 0.01f, 0.01f)
            ),
            new State("Fight",
                new DropPortalOnDeath("Realm Portal"),
                new Spawn("Mini Larva", maxSpawnsPerReset: 14, minSpawnCount: 14, maxSpawnCount: 14),
                new Spawn("Mini Larva", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Prioritize(
                    new Charge(7.68f, 4, 2000),
                    new Follow(2.96f, 1, 8, cooldownMS: 0)
                ),
                new Shoot(25, count: 2, shootAngle: 180, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 700,
                    targeted: true),
                new Shoot(15, count: 2, shootAngle: 180, fixedAngle: 135, coolDownOffset: 3000, cooldownMS: 2000),
                new Shoot(15, count: 2, shootAngle: 180, fixedAngle: 45, coolDownOffset: 3000, cooldownMS: 2000),
                new Shoot(15, count: 2, shootAngle: 180, fixedAngle: 145, coolDownOffset: 3000, cooldownMS: 2000),
                new Shoot(15, count: 2, shootAngle: 180, fixedAngle: 45, coolDownOffset: 3000, cooldownMS: 2000)
            )
        );
}
