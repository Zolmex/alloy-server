using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Zombie Hulk")]
    public static State ZombieHulk =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Weapon, 0.4f, 0.01f),
                new TierLoot(6, ItemType.Weapon, 0.4f, 0.01f),
                new TierLoot(5, ItemType.Armor, 0.4f, 0.01f),
                new TierLoot(6, ItemType.Armor, 0.4f, 0.01f),
                new TierLoot(3, ItemType.Ring, 0.25f, 0.01f)
            ),
            new Wander(2.68f),
            new State("Attack2",
                new SetAltTexture(0),
                new StayAwayFrom(3.79f, 7, 7, cooldownMS: 0),
                new Follow(2.4f, 5, 11, cooldownMS: 0),
                new Shoot(10, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 400, targeted: true),
                new TimedTransition(3000, true, "Attack1", "Attack3")
            ),
            new State("Attack1",
                new SetAltTexture(1),
                new Shoot(8, count: 3, shootAngle: 40, coolDownOffset: 250, cooldownMS: 400, targeted: true),
                new Shoot(8, count: 2, shootAngle: 60, coolDownOffset: 250, cooldownMS: 400, targeted: true),
                new Charge(6.85f, 11, 200),
                new TimedTransition(3000, true, "Attack2", "Attack3")
            ),
            new State("Attack3",
                new SetAltTexture(0),
                new Wander(2.96f),
                new Shoot(10, count: 3, shootAngle: 30, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 400,
                    targeted: true),
                new TimedTransition(3000, true, "Attack1", "Attack2")
            )
        );

    [CharacterBehavior("Classic Ghost")]
    public static State ClassicGhost =>
        new(
            new Prioritize(
                new Follow(3.79f, 3, 10, cooldownMS: 0, followTimeMS: 1000, restTimeMS: 2000),
                new Orbit(3.79f, 4, 7, speedVariance: 0.31f, radiusVariance: 0.06f),
                new Wander(2.96f)
            ),
            new Shoot(5, count: 4, shootAngle: 16, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Werewolf")]
    public static State Werewolf =>
        new(
            new Spawn("Mini Werewolf", cooldownMs: 5400, cooldownOffsetMs: 5400, maxSpawnsPerReset: 2),
            new Spawn("Mini Werewolf", cooldownMs: 5400, cooldownOffsetMs: 5400, maxSpawnsPerReset: 3),
            new StayCloseToSpawn(5.18f, 6),
            new State("Circling",
                new Shoot(10, count: 3, shootAngle: 20, cooldownMS: 1600, targeted: true),
                new Prioritize(
                    new Orbit(2.96f, 5.4f, 8, speedVariance: 0.22f, radiusVariance: 0.04f),
                    new Wander(2.96f)
                ),
                new TimedTransition(3400, "Engaging")
            ),
            new State("Engaging",
                new Shoot(5.5f, count: 5, shootAngle: 13, cooldownMS: 1600, targeted: true),
                new Follow(4.07f, 1, 10, cooldownMS: 0),
                new TimedTransition(2600, "Circling")
            )
        );

    [CharacterBehavior("Mini Werewolf")]
    public static State MiniWerewolf =>
        new(
            new Shoot(4, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(4.07f, 1, 15, cooldownMS: 0),
                new Protect(5.18f, "Werewolf", acquireRange: 15, protectionRange: 6, reprotectRange: 3),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Ghost of Skuld")]
    public static State GhostOfSkuld =>
        new(
            new DropPortalOnDeath("Realm Portal"),
            new LootDrop(
                LootTemplates.BasicDrop(0.005f),
                new ItemLoot("RogueST0", 0.008f, 0.001f),
                new ItemLoot("Potion of Vitality", 1, 0.001f),
                new ItemLoot("Potion of Wisdom", 1, 0.001f),
                new ItemLoot("Resurrected Warrior's Armor", 0.002f, 0.001f),
                new ItemLoot("Plague Poison", 0.002f, 0.001f),
                new ItemLoot("Cemetery Key", 0.008f, 0.001f)
            ),
            new ScaleHP(20),
            new State("wait1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Taunt("Hello Heroes!", range: 15),
                new TimedTransition(4500, "wait2")
            ),
            new State("wait2",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Taunt("Surviving every wave of undead that came at you, its impressive!", range: 15),
                new TimedTransition(4500, "wait3")
            ),
            new State("wait3",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Taunt("You deserve a reward!", range: 15),
                new TimedTransition(4500, "skuld1")
            ),
            new State("skuld1",
                new SetAltTexture(1),
                new Taunt("Your reward is....A SWIFT DEATH!", range: 15),
                new RingAttack(30, 20, 0, 2, 10, fixedAngle: 10, coolDownMS: 2000),
                new TossObject("Flying Flame Skull", 6, 270, cooldownMS: 9999),
                new TossObject("Flying Flame Skull", 6, 90, cooldownMS: 9999),
                new TimedTransition(4000, "gotem")
            ),
            new State("gotem",
                new Shoot(10, count: 7, shootAngle: 5, cooldownMS: 700, targeted: true),
                new RingAttack(30, 1, 0, 2, 0.4f, fixedAngle: 0, coolDownMS: 150),
                new Shoot(10, cooldownMS: 1200, targeted: true),
                new Shoot(12, projectilePropsId: 2, cooldownMS: 4000),
                new Shoot(12, projectilePropsId: 2, fixedAngle: 90, cooldownMS: 4000),
                new Shoot(12, projectilePropsId: 2, fixedAngle: 180, cooldownMS: 4000),
                new Shoot(12, projectilePropsId: 2, fixedAngle: 270, cooldownMS: 4000),
                new TimedTransition(8000, "telestart")
            ),
            new State("blam2",
                new SetAltTexture(1),
                new Shoot(10, count: 7, shootAngle: 12, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 16, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(8.4f, projectilePropsId: 1, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 90, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 180, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 270, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 135, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 315, cooldownMS: 1400),
                new TimedTransition(4500, "tele5")
            ),
            new State("blam4",
                new SetAltTexture(1),
                new Shoot(10, count: 7, shootAngle: 12, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 16, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(8.4f, projectilePropsId: 1, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 90, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 180, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 270, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 135, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 315, cooldownMS: 1400),
                new TimedTransition(4500, "tele6")
            ),
            new State("blam6",
                new SetAltTexture(1),
                new Shoot(10, count: 7, shootAngle: 12, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 16, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(8.4f, projectilePropsId: 1, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 90, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 180, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 270, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 135, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 315, cooldownMS: 1400),
                new TimedTransition(4500, "tele3")
            ),
            new State("blam7",
                new SetAltTexture(1),
                new Shoot(10, count: 7, shootAngle: 12, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 16, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(8.4f, projectilePropsId: 1, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 90, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 180, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 270, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 135, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 1400),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 315, cooldownMS: 1400),
                new TimedTransition(4500, "tele8")
            ),
            new State("telestart",
                new Order(100, "Halloween Zombie Spawner", "1"),
                new SetAltTexture(1),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(2500, "tele1")
            ),
            new State("tele1",
                new SetAltTexture(11),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new MoveTo(24, 18, 11.84f),
                new TimedTransition(1000, "blam2")
            ),
            new State("tele3",
                new SetAltTexture(11),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new MoveTo(29, 19, 11.84f),
                new TimedTransition(1000, "blam4")
            ),
            new State("tele5",
                new SetAltTexture(11),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new MoveTo(24, 18, 11.84f),
                new TimedTransition(1000, "blam6")
            ),
            new State("tele6",
                new SetAltTexture(11),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new MoveTo(25, 35, 11.84f),
                new TimedTransition(1000, "blam7")
            ),
            new State("tele8",
                new SetAltTexture(11),
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new MoveTo(24, 24, 11.84f),
                new TimedTransition(1000, "gotem")
            )
        );

    [CharacterBehavior("Halloween Zombie Spawner")]
    public static State HalloweenZombieSpawner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("Leech"),
            new State("1",
                new Spawn("Zombie Rise", maxSpawnsPerReset: 1),
                new EntityNotWithinTransition("2", "Ghost of Skuld", 100)
            ),
            new State("2",
                new Suicide()
            )
        );

    [CharacterBehavior("Zombie Rise")]
    public static State ZombieRise =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new TransformOnDeath("Blue Zombie"),
            new State("1",
                new SetAltTexture(1),
                new TimedTransition(750, "2")
            ),
            new State("2",
                new SetAltTexture(2),
                new TimedTransition(750, "3")
            ),
            new State("3",
                new SetAltTexture(3),
                new TimedTransition(750, "4")
            ),
            new State("4",
                new SetAltTexture(4),
                new TimedTransition(750, "5")
            ),
            new State("5",
                new SetAltTexture(5),
                new TimedTransition(750, "6")
            ),
            new State("6",
                new SetAltTexture(6),
                new TimedTransition(750, "7")
            ),
            new State("7",
                new SetAltTexture(7),
                new TimedTransition(750, "8")
            ),
            new State("8",
                new SetAltTexture(8),
                new TimedTransition(750, "9")
            ),
            new State("9",
                new SetAltTexture(9),
                new TimedTransition(750, "10")
            ),
            new State("10",
                new SetAltTexture(10),
                new TimedTransition(750, "11")
            ),
            new State("11",
                new SetAltTexture(11),
                new TimedTransition(750, "12")
            ),
            new State("12",
                new SetAltTexture(12),
                new TimedTransition(750, "13")
            ),
            new State("13",
                new SetAltTexture(13),
                new TimedTransition(750, "14")
            ),
            new State("14",
                new Suicide()
            )
        );

    [CharacterBehavior("Blue Zombie")]
    public static State BlueZombie =>
        new(
            new Follow(0.91f, 1, 100, cooldownMS: 0),
            new State("1",
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("2", "Ghost of Skuld", 100)
            ),
            new State("2",
                new Suicide()
            )
        );

    [CharacterBehavior("Flying Flame Skull")]
    public static State FlyingFlameSkull =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Orbit(6.29f, 5, 20, target: "Ghost of Skuld", speedVariance: 0.56f, radiusVariance: 0.1f),
            new State("1",
                new Shoot(100, count: 10, shootAngle: 36, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("2", "Ghost of Skuld", 100)
            ),
            new State("2",
                new Suicide()
            )
        );
}
