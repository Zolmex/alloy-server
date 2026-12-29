using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Arachna the Spider Queen")]
    public static State ArachnaTheSpiderQueen =>
        new(
            new DropPortalOnDeath("Realm Portal"),
            new LootDrop(
                new ItemLoot("Golden Dagger", 0.2f),
                new ItemLoot("Spider's Eye Ring", 0.2f),
                new ItemLoot("Poison Fang Dagger", 0.2f),
                new ItemLoot("Healing Ichor", 1, 0.32f)
            ),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("WEB!", radius: 12)
            ),
            new State("WEB!",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TossObject("Arachna Web Spoke 7", 6, 0, cooldownMS: 100000),
                new TossObject("Arachna Web Spoke 8", 6, 120, cooldownMS: 100000),
                new TossObject("Arachna Web Spoke 9", 6, 240, cooldownMS: 100000),
                new TossObject("Arachna Web Spoke 1", 10, 0, cooldownMS: 100000),
                new TossObject("Arachna Web Spoke 2", 10, 60, cooldownMS: 100000),
                new TossObject("Arachna Web Spoke 3", 10, 120, cooldownMS: 100000),
                new TossObject("Arachna Web Spoke 4", 10, 180, cooldownMS: 100000),
                new TossObject("Arachna Web Spoke 5", 10, 240, cooldownMS: 100000),
                new TossObject("Arachna Web Spoke 6", 10, 300, cooldownMS: 100000),
                new TimedTransition(2000, "attack")
            ),
            new State("attack",
                new Wander(3.51f),
                new Shoot(3000, count: 12, shootAngle: 30, fixedAngle: 7.5f, cooldownMS: 1000),
                new Shoot(10, predictive: 1, cooldownMS: 1000, targeted: true),
                new Shoot(10, projectilePropsId: 1, predictive: 1, cooldownMS: 2000, targeted: true)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 1")]
    public static State ArachnaWebSpoke1 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, fixedAngle: 120, cooldownMS: 200),
                new Shoot(6, fixedAngle: 180, cooldownMS: 200),
                new Shoot(6, fixedAngle: 240, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 2")]
    public static State ArachnaWebSpoke2 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, fixedAngle: 240, cooldownMS: 200),
                new Shoot(6, fixedAngle: 180, cooldownMS: 200),
                new Shoot(6, fixedAngle: 300, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 3")]
    public static State ArachnaWebSpoke3 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, fixedAngle: 300, cooldownMS: 200),
                new Shoot(6, fixedAngle: 240, cooldownMS: 200),
                new Shoot(6, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 4")]
    public static State ArachnaWebSpoke4 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, cooldownMS: 200),
                new Shoot(6, fixedAngle: 60, cooldownMS: 200),
                new Shoot(6, fixedAngle: 300, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 5")]
    public static State ArachnaWebSpoke5 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, fixedAngle: 60, cooldownMS: 200),
                new Shoot(6, cooldownMS: 200),
                new Shoot(6, fixedAngle: 120, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 6")]
    public static State ArachnaWebSpoke6 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, fixedAngle: 120, cooldownMS: 200),
                new Shoot(6, fixedAngle: 60, cooldownMS: 200),
                new Shoot(6, fixedAngle: 180, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 7")]
    public static State ArachnaWebSpoke7 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, fixedAngle: 180, cooldownMS: 200),
                new Shoot(6, fixedAngle: 120, cooldownMS: 200),
                new Shoot(6, fixedAngle: 240, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 8")]
    public static State ArachnaWebSpoke8 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, cooldownMS: 200),
                new Shoot(6, fixedAngle: 240, cooldownMS: 200),
                new Shoot(6, fixedAngle: 300, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Arachna Web Spoke 9")]
    public static State ArachnaWebSpoke9 =>
        new(
            new State(":D",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Shoot(6, cooldownMS: 200),
                new Shoot(6, fixedAngle: 60, cooldownMS: 200),
                new Shoot(6, fixedAngle: 120, cooldownMS: 200)
            )
        );

    [CharacterBehavior("Black Den Spider")]
    public static State BlackDenSpider =>
        new(
            new LootDrop(
                new ItemLoot("Healing Ichor", 0.2f)
            ),
            new State("idle",
                new Prioritize(
                    new Charge(11.84f, 20, 2000),
                    new Wander(3.51f)
                ),
                new Shoot(10, predictive: 1, cooldownMS: 500, targeted: true)
            )
        );

    [CharacterBehavior("Black Spotted Den Spider")]
    public static State BlackSpottedDenSpider =>
        new(
            new LootDrop(
                new ItemLoot("Healing Ichor", 0.2f)
            ),
            new State("idle",
                new Prioritize(
                    new Charge(11.84f, 40, 2000),
                    new Wander(3.51f)
                ),
                new Shoot(10, predictive: 1, cooldownMS: 500, targeted: true)
            )
        );

    [CharacterBehavior("Brown Den Spider")]
    public static State BrownDenSpider =>
        new(
            new LootDrop(
                new ItemLoot("Healing Ichor", 0.2f)
            ),
            new State("idle",
                new Prioritize(
                    new Follow(6.29f, 0, 0.3f, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new Shoot(10, count: 3, shootAngle: 20, cooldownMS: 500, targeted: true)
            )
        );

    [CharacterBehavior("Green Den Spider Hatchling")]
    public static State GreenDenSpiderHatchling =>
        new(
            new State("idle",
                new Prioritize(
                    new Follow(5.18f, 0, 0.8f, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new Shoot(10, predictive: 1, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("Spider Egg Sac")]
    public static State SpiderEggSac =>
        new(
            new TransformOnDeath("Green Den Spider Hatchling", min: 2, max: 7),
            new State("idle",
                new EntityWithinTransition("suicide", radius: 0.5f)
            ),
            new State("suicide",
                new Suicide()
            )
        );

    [CharacterBehavior("Red Spotted Den Spider")]
    public static State RedSpottedDenSpider =>
        new(
            new LootDrop(
                new ItemLoot("Healing Ichor", 0.2f)
            ),
            new State("idle",
                new Prioritize(
                    new Follow(6.29f, 0, 0.8f, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new Shoot(10, predictive: 1, cooldownMS: 500, targeted: true)
            )
        );

    [CharacterBehavior("Arachna Summoner")]
    public static State ArachnaSummoner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("idle",
                new EntitiesNotWithinTransition(300, "Death", "Arachna the Spider Queen")
            ),
            new State("Death",
                new Suicide()
            )
        );
}
