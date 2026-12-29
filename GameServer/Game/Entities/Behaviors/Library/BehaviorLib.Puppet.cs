using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Puppet Knight")]
    public static State PuppetKnight =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Obsidian Dagger", 0.02f, 0.1f),
                new ItemLoot("Steel Helm", 0.02f, 0.1f)
            ),
            new Prioritize(
                new Follow(3.96f, 1, 8, cooldownMS: 0),
                new Wander(1.85f)
            ),
            new Shoot(8.4f, cooldownMS: 1750, targeted: true),
            new Shoot(8, projectilePropsId: 1, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Archer Puppet")]
    public static State ArcherPuppet =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f),
                new ItemLoot("Obsidian Dagger", 0.02f, 0.1f),
                new ItemLoot("Steel Helm", 0.02f, 0.1f)
            ),
            new Wander(3.07f),
            new Shoot(8.4f, count: 3, shootAngle: 120, cooldownMS: 1550, targeted: true),
            new Shoot(8, projectilePropsId: 1, cooldownMS: 2700, targeted: true)
        );

    [CharacterBehavior("Paladin Puppet")]
    public static State PaladinPuppet =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Mithril Dagger", 0.02f, 0.1f),
                new ItemLoot("Mithril Chainmail", 0.02f, 0.1f)
            ),
            new Prioritize(
                new Follow(2.68f, 1, 8, cooldownMS: 0),
                new Wander(1.85f)
            ),
            new HealSelf(5000, 100, true),
            new Shoot(8.4f, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Assassin Puppet")]
    public static State AssassinPuppet =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Mithril Dagger", 0.02f, 0.1f),
                new ItemLoot("Mithril Chainmail", 0.02f, 0.1f)
            ),
            new Prioritize(
                new Follow(2.68f, 1, 8, cooldownMS: 0),
                new Wander(1.85f)
            ),
            new AOE(3, 100, 3000, 4),
            new Shoot(8.4f, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Warrior Puppet")]
    public static State WarriorPuppet =>
        new(
            new State("jugg",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Wander(4.07f),
                new TimedTransition(4700, "berserk")
            ),
            new State("berserk",
                new Shoot(8.4f, cooldownMS: 200, targeted: true),
                new TimedTransition(4700, "jugg")
            )
        );

    [CharacterBehavior("Rogue Puppet")]
    public static State RoguePuppet =>
        new(
            new State("jugg",
                new SetAltTexture(1),
                new Wander(4.07f),
                new TimedTransition(3000, "berserk")
            ),
            new State("berserk",
                new Wander(2.96f),
                new SetAltTexture(0),
                new Shoot(8.4f, cooldownMS: 1500, targeted: true),
                new TimedTransition(3000, "jugg")
            )
        );

    [CharacterBehavior("Trickster Puppet")]
    public static State TricksterPuppet =>
        new(
            new State("wait",
                new Wander(2.4f),
                new EntityWithinTransition("start", radius: 6)
            ),
            new State("start",
                new Reproduce("Trickster Decoys", cooldownMs: 5250, maxDensity: 1, densityRadius: 1,
                    cooldownOffsetMs: 5250),
                new Prioritize(
                    new StayAwayFrom(2.4f, 3, 3, cooldownMS: 0),
                    new Wander(4.07f)
                ),
                new Shoot(8.4f, cooldownMS: 1300, targeted: true)
            )
        );

    [CharacterBehavior("Trickster Decoys")]
    public static State TricksterDecoys =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Mithril Dagger", 0.02f, 0.1f),
                new ItemLoot("Mithril Chainmail", 0.02f, 0.1f)
            ),
            new Wander(2.46f),
            new Shoot(8.4f, cooldownMS: 1400, targeted: true)
        );

    [CharacterBehavior("Mystic Puppet")]
    public static State MysticPuppet =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Mithril Dagger", 0.02f, 0.1f),
                new ItemLoot("Mithril Chainmail", 0.02f, 0.1f)
            ),
            new Wander(2.24f),
            new Shoot(8.4f, cooldownMS: 1350, targeted: true),
            new Shoot(8.4f, projectilePropsId: 1, cooldownMS: 1950, targeted: true)
        );

    [CharacterBehavior("Puppet Wizard")]
    public static State PuppetWizard =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Golden Bow", 0.02f, 0.1f),
                new ItemLoot("Demon Edge", 0.02f, 0.1f)
            ),
            new Prioritize(
                new Orbit(2.79f, 4, 20, target: "The Puppet Master", speedVariance: 0.21f, radiusVariance: 0.04f),
                new Wander(2.96f)
            ),
            new Shoot(8.4f, count: 10, shootAngle: 36, cooldownMS: 2650, targeted: true)
        );

    [CharacterBehavior("Puppet Priest")]
    public static State PuppetPriest =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Golden Bow", 0.02f, 0.1f),
                new ItemLoot("Demon Edge", 0.02f, 0.1f)
            ),
            new Orbit(2.79f, 4, 20, target: "The Puppet Master", speedVariance: 0.21f, radiusVariance: 0.04f),
            new HealGroup(8, "Master", 4500, 75)
        );

    [CharacterBehavior("Healer Puppet")]
    public static State HealerPuppet =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.1f),
                new ItemLoot("Golden Bow", 0.02f, 0.1f),
                new ItemLoot("Demon Edge", 0.02f, 0.1f)
            ),
            new Wander(2.96f),
            new Shoot(8.4f, cooldownMS: 1250, targeted: true),
            new HealGroup(10, "Healers", 3000)
        );

    [CharacterBehavior("Sorcerer Puppet")]
    public static State SorcererPuppet =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.1f)
            ),
            new Prioritize(
                new Follow(1.85f, 1, 8, cooldownMS: 0),
                new Wander(4.07f)
            ),
            new TossObject("Puppet Bomb", 5, cooldownMS: 7500),
            new Shoot(8.4f, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Puppet Bomb")]
    public static State PuppetBomb =>
        new(
            new TransformOnDeath("Sorc Bomb Thrower"),
            new State("Wait",
                new TimedTransition(2750, "boom")
            ),
            new State("boom",
                new Shoot(8.4f, projectilePropsId: 1, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 90, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 180, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 270, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 135, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 315, cooldownMS: 1000),
                new Suicide()
            )
        );

    [CharacterBehavior("Puppet Bomb 2")]
    public static State PuppetBomb2 =>
        new(
            new State("Wait",
                new TimedTransition(2750, "boom")
            ),
            new State("boom",
                new Shoot(8.4f, projectilePropsId: 1, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 90, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 180, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 270, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 135, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 1000),
                new Shoot(8.4f, projectilePropsId: 1, fixedAngle: 315, cooldownMS: 1000),
                new Suicide()
            )
        );

    [CharacterBehavior("Sorc Bomb Thrower")]
    public static State SorcBombThrower =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("throw",
                new TossObject("Puppet Bomb 2", 5, 135, cooldownMS: 1500),
                new TossObject("Puppet Bomb 2", 5, 60, cooldownMS: 1500),
                new TimedTransition(1000, "die")
            ),
            new State("die",
                new Suicide()
            )
        );

    [CharacterBehavior("False Puppet Master")]
    public static State FalsePuppetMaster =>
        new(
            new TransformOnDeath("Rogue Puppet"),
            new TransformOnDeath("Assassin Puppet"),
            new State("Fight",
                new Swirl(3.24f, 6, 6),
                new Shoot(8.4f, count: 7, shootAngle: 51.4286f, cooldownMS: 2850, targeted: true),
                new Shoot(8.4f, count: 3, shootAngle: 30, projectilePropsId: 2, cooldownMS: 3500, targeted: true),
                new HpLessTransition(0.11f, "dead")
            ),
            new State("dead",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Taunt("You may have killed me, but I am only a pretender. Get ready for the plot twist!",
                    range: 15),
                new TimedTransition(2500, "die")
            ),
            new State("die",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(8.4f, count: 8, shootAngle: 45, projectilePropsId: 1, cooldownMS: 2850, targeted: true),
                new Suicide()
            )
        );

    [CharacterBehavior("Puppet Loot Chest")]
    public static State PuppetLootChest =>
        new(
            new LootDrop(
                new ItemLoot("Harlequin Armor", 0.0025f, 0.01f),
                new ItemLoot("Prism of Dancing Swords", 0.0025f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                new ItemLoot("Potion of Attack", 1, 0.01f),
                new ItemLoot("Large Jester Argyle Cloth", 0.1f, 0.01f),
                new ItemLoot("Small Jester Argyle Cloth", 0.1f, 0.01f),
                new ItemLoot("Theatre Key", 0.01f, 0.01f)
            ),
            new ScaleHP(20),
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(5000, "UnsetEffect")
            ),
            new State("UnsetEffect",
                new DropPortalOnDeath("Puppet Encore Portal")
            )
        );

    [CharacterBehavior("The Puppet Master")]
    public static State ThePuppetMaster =>
        new(
            new ScaleHP(20),
            new TransformOnDeath("Puppet Loot Chest"),
            new DropPortalOnDeath("Realm Portal"),
            new State("default",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new EntityWithinTransition("move", radius: 6)
            ),
            new State("move",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new MoveTo(38, 65, 6.29f),
                new Taunt("My puppets need life essence to live! Your sad, sad lives will have to do.", range: 15),
                new TimedTransition(5250, "middleShots")
            ),
            new State("middleShots",
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 25, coolDownOffset: 700,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 35, coolDownOffset: 800,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, coolDownOffset: 900,
                    cooldownMS: 2350),
                new Shoot(11, count: 8, shootAngle: 45, projectilePropsId: 3, fixedAngle: 22.5f, coolDownOffset: 1000,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 35, coolDownOffset: 200,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 25, coolDownOffset: 400,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 15, coolDownOffset: 600,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 5, coolDownOffset: 800,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 85, coolDownOffset: 1000,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 1200,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 1400,
                    cooldownMS: 2350),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 1600,
                    cooldownMS: 2350),
                new DamageTakenTransition(5200, "sadTime")
            ),
            new State("sadTime",
                new Follow(2.63f, 5, 8, cooldownMS: 0),
                new Shoot(10, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 1000, targeted: true),
                new TimedTransition(6000, "customspiral")
            ),
            new State("customspiral",
                new Spawn("Puppet Wizard 2", maxSpawnsPerReset: 1),
                new Spawn("Puppet Priest", maxSpawnsPerReset: 1),
                new Spawn("Puppet Knight", maxSpawnsPerReset: 1),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, cooldownMS: 10000),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 200,
                    cooldownMS: 10000),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 400,
                    cooldownMS: 10000),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 600,
                    cooldownMS: 10000),
                new Shoot(8.4f, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 90, cooldownMS: 4500),
                new Shoot(8.4f, fixedAngle: 180, cooldownMS: 4500),
                new Shoot(8.4f, fixedAngle: 270, cooldownMS: 4500),
                new Shoot(8.4f, fixedAngle: 45, cooldownMS: 4500),
                new Shoot(8.4f, fixedAngle: 135, cooldownMS: 2250),
                new Shoot(8.4f, fixedAngle: 235, cooldownMS: 2250),
                new Shoot(8.4f, fixedAngle: 315, cooldownMS: 2250),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, cooldownMS: 10000),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 200,
                    cooldownMS: 10000),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 400,
                    cooldownMS: 10000),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 600,
                    cooldownMS: 10000),
                new Shoot(8.4f, cooldownMS: 1000),
                new Shoot(8.4f, fixedAngle: 90, cooldownMS: 4500),
                new Shoot(8.4f, fixedAngle: 180, cooldownMS: 4500),
                new Shoot(8.4f, fixedAngle: 270, cooldownMS: 4500),
                new Shoot(8.4f, fixedAngle: 45, cooldownMS: 4500),
                new Shoot(8.4f, fixedAngle: 135, cooldownMS: 2250),
                new Shoot(8.4f, fixedAngle: 235, cooldownMS: 2250),
                new Shoot(8.4f, fixedAngle: 315, cooldownMS: 2250),
                new TimedTransition(7950, "spookclone")
            ),
            new State("spookclone",
                new Spawn("False Puppet Master", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Spawn("False Puppet Master", cooldownMs: 5500, cooldownOffsetMs: 5500, maxSpawnsPerReset: 1),
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Wander(2.4f),
                new Shoot(12, count: 7, shootAngle: 51.4286f, cooldownMS: 2250, targeted: true),
                new Shoot(12, count: 3, shootAngle: 16, projectilePropsId: 2, cooldownMS: 1500, targeted: true),
                new TimedTransition(11000, "luckyguess")
            ),
            new State("luckyguess",
                new RemoveEntity(9999, "False Puppet Master"),
                new Flash(0xFFFFFF, 2, 2),
                new Taunt("Lucky guess hero, but I've run out of time to play games with you. It is time that you die!",
                    range: 15),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new MoveTo(38, 54, 4.62f),
                new TimedTransition(3250, "OutofTime")
            ),
            new State("OutofTime",
                new Spawn("Puppet Wizard", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Spawn("Puppet Priest", maxSpawnsPerReset: 1),
                new Spawn("Puppet Knight", maxSpawnsPerReset: 1),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 200,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 400,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 600,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 85, coolDownOffset: 800,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 5, coolDownOffset: 1000,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 15, coolDownOffset: 1200,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 25, coolDownOffset: 1400,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 35, coolDownOffset: 1600,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, coolDownOffset: 1800,
                    cooldownMS: 4575),
                new Shoot(11, count: 8, shootAngle: 45, projectilePropsId: 3, fixedAngle: 22.5f, coolDownOffset: 2000,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 45, cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 35, coolDownOffset: 200,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 25, coolDownOffset: 400,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 15, coolDownOffset: 600,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 5, coolDownOffset: 800,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 85, coolDownOffset: 1000,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 75, coolDownOffset: 1200,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 65, coolDownOffset: 1400,
                    cooldownMS: 4575),
                new Shoot(11, count: 4, shootAngle: 90, projectilePropsId: 3, fixedAngle: 55, coolDownOffset: 1600,
                    cooldownMS: 4575),
                new TimedTransition(11000, "NopeImDead")
            ),
            new State("NopeImDead",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0xFFFFFF, 2, 2),
                new MoveTo(38, 54, 6.29f),
                new Taunt("NO!! This cannot be how my story ends!! I WILL HAVE MY ENCORE, HERO!", range: 15),
                new TimedTransition(3250, "YepDead")
            ),
            new State("YepDead",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TransformOnDeath("Puppet Loot Chest"),
                new Shoot(7, count: 8, shootAngle: 45, projectilePropsId: 1, cooldownMS: 5000, targeted: true),
                new Suicide()
            )
        );
}
