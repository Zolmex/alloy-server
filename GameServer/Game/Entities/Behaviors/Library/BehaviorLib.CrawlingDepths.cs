using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Son of Arachna")]
    public static State SonOfArachna =>
        new(
            new LootDrop(
                new ItemLoot("The Crawling Depths Key", 0.008f, 0.0001f),
                new ItemLoot("Potion of Wisdom", 0.8f, 0.0001f),
                new ItemLoot("Potion of Dexterity", 0.8f, 0.0001f),
                new ItemLoot("Potion of Mana", 1, 0.0001f),
                new ItemLoot("Doku No Ken", 0.003f, 0.03f),
                LootTemplates.StrongerDrop(0.005f)
            ),
            new RemoveObjectOnDeath("Spider Dirt Wall", 1),
            new ScaleHP(30),
            new DropPortalOnDeath("Realm Portal"),
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("MakeWeb", radius: 9)
            ),
            new State("MakeWeb",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TossObject("Epic Arachna Web Spoke 1", 10, 0, cooldownMS: 100000),
                new TossObject("Epic Arachna Web Spoke 7", 6, 0, cooldownMS: 100000),
                new TossObject("Epic Arachna Web Spoke 2", 10, 60, cooldownMS: 100000),
                new TossObject("Epic Arachna Web Spoke 3", 10, 120, cooldownMS: 100000),
                new TossObject("Epic Arachna Web Spoke 8", 6, 120, cooldownMS: 100000),
                new TossObject("Epic Arachna Web Spoke 4", 10, 180, cooldownMS: 100000),
                new TossObject("Epic Arachna Web Spoke 5", 10, 240, cooldownMS: 100000),
                new TossObject("Epic Arachna Web Spoke 9", 6, 240, cooldownMS: 100000),
                new TossObject("Epic Arachna Web Spoke 6", 10, 300, cooldownMS: 100000),
                new TimedTransition(3500, "Attack")
            ),
            new State("Attack",
                new Shoot(1, count: 8, shootAngle: 45, fixedAngle: 22.5f, cooldownMS: 2200),
                new Shoot(10, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new State("Follow",
                    new Prioritize(
                        new StayAbove(4.07f, 1),
                        new StayAwayFrom(4.07f, 8, 8, cooldownMS: 0),
                        new Wander(4.62f)
                    ),
                    new TimedTransition(1500, "Return")
                ),
                new State("Return",
                    new StayCloseToSpawn(2.96f, 1),
                    new TimedTransition(2500, "Follow")
                )
            )
        );

    [CharacterBehavior("Crawling Depths Egg Sac")]
    public static State CrawlingDepthsEggSac =>
        new(
            new State("CheckOrDeath",
                new EntityWithinTransition("Urclose", radius: 2),
                new TransformOnDeath("Crawling Spider Hatchling", min: 5, max: 7)
            ),
            new State("Urclose",
                new Spawn("Crawling Spider Hatchling", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Suicide()
            )
        );

    [CharacterBehavior("Crawling Spider Hatchling")]
    public static State CrawlingSpiderHatchling =>
        new(
            new Wander(2.96f),
            new Shoot(7, cooldownMS: 650, targeted: true),
            new Shoot(7, projectilePropsId: 1, predictive: 1, cooldownMS: 850, targeted: true)
        );

    [CharacterBehavior("Crawling Grey Spotted Spider")]
    public static State CrawlingGreySpottedSpider =>
        new(
            new LootDrop(
                new ItemLoot("Healing Ichor", 0.2f),
                new ItemLoot("Health Potion", 0.3f)
            ),
            new Prioritize(
                new Charge(11.84f, 8, 1050),
                new Wander(2.96f)
            ),
            new Shoot(10, cooldownMS: 500, targeted: true)
        );

    [CharacterBehavior("Crawling Grey Spider")]
    public static State CrawlingGreySpider =>
        new(
            new LootDrop(
                new ItemLoot("Healing Ichor", 0.2f),
                new ItemLoot("Health Potion", 0.3f)
            ),
            new Prioritize(
                new Charge(11.84f, 8, 1050),
                new Wander(2.96f)
            ),
            new Shoot(9, cooldownMS: 850, targeted: true)
        );

    [CharacterBehavior("Crawling Red Spotted Spider")]
    public static State CrawlingRedSpottedSpider =>
        new(
            new LootDrop(
                new ItemLoot("Healing Ichor", 0.2f),
                new ItemLoot("Health Potion", 0.3f)
            ),
            new Wander(2.96f),
            new Shoot(8, cooldownMS: 750, targeted: true)
        );

    [CharacterBehavior("Crawling Green Spider")]
    public static State CrawlingGreenSpider =>
        new(
            new LootDrop(
                new ItemLoot("Healing Ichor", 0.2f),
                new ItemLoot("Health Potion", 0.3f)
            ),
            new Prioritize(
                new Follow(4.07f, 1, 11, cooldownMS: 0),
                new Wander(2.96f)
            ),
            new Shoot(8, count: 3, shootAngle: 10, cooldownMS: 400, targeted: true)
        );

    [CharacterBehavior("Yellow Son of Arachna Giant Egg Sac")]
    public static State YellowSonOfArachnaGiantEggSac =>
        new(
            new LootDrop(
                new ItemLoot("Doku No Ken", 0.0005f, 0.03f),
                new TierLoot(11, ItemType.Weapon, 0.1f, 0.15f),
                new TierLoot(12, ItemType.Armor, 0.1f, 0.15f)
            ),
            new TransformOnDeath("Yellow Egg Summoner"),
            new State("Spawn",
                new Spawn("Crawling Green Spider", maxSpawnsPerReset: 1),
                new EntityNotWithinTransition("Spawn2", "Crawling Green Spider", 20)
            ),
            new State("Spawn2",
                new Spawn("Crawling Grey Spider", maxSpawnsPerReset: 1),
                new EntityNotWithinTransition("Spawn3", "Crawling Grey Spider", 20)
            ),
            new State("Spawn3",
                new Spawn("Crawling Red Spotted Spider", maxSpawnsPerReset: 1),
                new EntityNotWithinTransition("Spawn4", "Crawling Red Spotted Spider", 20)
            ),
            new State("Spawn4",
                new Spawn("Crawling Spider Hatchling", maxSpawnsPerReset: 1),
                new EntityNotWithinTransition("Spawn5", "Crawling Spider Hatchling", 20)
            ),
            new State("Spawn5",
                new Spawn("Crawling Grey Spotted Spider", maxSpawnsPerReset: 1),
                new EntityNotWithinTransition("Spawn", "Crawling Grey Spotted Spider", 20)
            )
        );

    [CharacterBehavior("Blue Son of Arachna Giant Egg Sac")]
    public static State BlueSonOfArachnaGiantEggSac =>
        new(
            new LootDrop(
                new ItemLoot("Doku No Ken", 0.0005f, 0.03f),
                new TierLoot(11, ItemType.Weapon, 0.1f, 0.15f),
                new TierLoot(12, ItemType.Armor, 0.1f, 0.15f)
            ),
            new State("DeathSpawn",
                new TransformOnDeath("Crawling Spider Hatchling", min: 5, max: 7)
            )
        );

    [CharacterBehavior("Red Son of Arachna Giant Egg Sac")]
    public static State RedSonOfArachnaGiantEggSac =>
        new(
            new LootDrop(
                new ItemLoot("Doku No Ken", 0.0005f, 0.03f),
                new TierLoot(11, ItemType.Weapon, 0.1f, 0.15f),
                new TierLoot(12, ItemType.Armor, 0.1f, 0.15f)
            ),
            new State("DeathSpawn",
                new TransformOnDeath("Crawling Red Spotted Spider", min: 3, max: 3)
            )
        );

    [CharacterBehavior("Silver Son of Arachna Giant Egg Sac")]
    public static State SilverSonOfArachnaGiantEggSac =>
        new(
            new LootDrop(
                new ItemLoot("Doku No Ken", 0.0005f, 0.03f),
                new TierLoot(11, ItemType.Weapon, 0.1f, 0.15f),
                new TierLoot(12, ItemType.Armor, 0.1f, 0.15f)
            ),
            new State("DeathSpawn",
                new TransformOnDeath("Crawling Grey Spider", min: 3, max: 3)
            )
        );

    [CharacterBehavior("Silver Egg Summoner")]
    public static State SilverEggSummoner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
        );

    [CharacterBehavior("Yellow Egg Summoner")]
    public static State YellowEggSummoner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
        );

    [CharacterBehavior("Red Egg Summoner")]
    public static State RedEggSummoner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
        );

    [CharacterBehavior("Blue Egg Summoner")]
    public static State BlueEggSummoner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 1")]
    public static State EpicArachnaWebSpoke1 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, fixedAngle: 180, cooldownMS: 200),
            new Shoot(200, fixedAngle: 120, cooldownMS: 200),
            new Shoot(200, fixedAngle: 240, cooldownMS: 200)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 2")]
    public static State EpicArachnaWebSpoke2 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, fixedAngle: 240, cooldownMS: 200),
            new Shoot(200, fixedAngle: 180, cooldownMS: 200),
            new Shoot(200, fixedAngle: 300, cooldownMS: 200)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 3")]
    public static State EpicArachnaWebSpoke3 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, fixedAngle: 300, cooldownMS: 200),
            new Shoot(200, fixedAngle: 240, cooldownMS: 200),
            new Shoot(200, cooldownMS: 200)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 4")]
    public static State EpicArachnaWebSpoke4 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, cooldownMS: 200),
            new Shoot(200, fixedAngle: 60, cooldownMS: 200),
            new Shoot(200, fixedAngle: 300, cooldownMS: 200)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 5")]
    public static State EpicArachnaWebSpoke5 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, fixedAngle: 60, cooldownMS: 200),
            new Shoot(200, cooldownMS: 200),
            new Shoot(200, fixedAngle: 120, cooldownMS: 200)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 6")]
    public static State EpicArachnaWebSpoke6 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, fixedAngle: 120, cooldownMS: 200),
            new Shoot(200, fixedAngle: 60, cooldownMS: 200),
            new Shoot(200, fixedAngle: 180, cooldownMS: 200)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 7")]
    public static State EpicArachnaWebSpoke7 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, fixedAngle: 180, cooldownMS: 200),
            new Shoot(200, fixedAngle: 120, cooldownMS: 200),
            new Shoot(200, fixedAngle: 240, cooldownMS: 200)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 8")]
    public static State EpicArachnaWebSpoke8 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, cooldownMS: 200),
            new Shoot(200, fixedAngle: 240, cooldownMS: 200),
            new Shoot(200, fixedAngle: 300, cooldownMS: 200)
        );

    [CharacterBehavior("Epic Arachna Web Spoke 9")]
    public static State EpicArachnaWebSpoke9 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new Shoot(200, cooldownMS: 200),
            new Shoot(200, fixedAngle: 60, cooldownMS: 200),
            new Shoot(200, fixedAngle: 120, cooldownMS: 200)
        );
}
