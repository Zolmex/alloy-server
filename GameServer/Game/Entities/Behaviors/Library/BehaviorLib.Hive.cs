using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("TH Queen Bee")]
    public static State THQueenBee =>
        new(
            new DropPortalOnDeath("Realm Portal"),
            new LootDrop(
                new ItemLoot("Potion of Dexterity", 1, 0.05f),
                new ItemLoot("HoneyScepter", 0.05f, 0.05f),
                new ItemLoot("Orb of Sweet Demise", 0.05f, 0.05f),
                LootTemplates.MountainDrop(0.05f)
            ),
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("start", radius: 8)
            ),
            new State("start",
                new Wander(4.62f),
                new AOE(5, 50, 100000, 0, color: 0xFFAA00, targetType: BehaviorScript.TargetType.FixedAngle,
                    throwTime: 0, damageColor: 0xFFAA00),
                new Shoot(10, count: 6, shootAngle: 60, cooldownMS: 2000, targeted: true),
                new TimedTransition(5000, "buffer")
            ),
            new State("buffer",
                new Flash(0xFAAA00, 1, 2),
                new TimedTransition(2000, "alternate")
            ),
            new State("alternate",
                new Follow(3.51f, 2, 10, cooldownMS: 0),
                new Shoot(10, count: 5, shootAngle: 10, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new TimedTransition(4000, "start")
            )
        );

    [CharacterBehavior("TH Maggots")]
    public static State THMaggots =>
        new(
            new Wander(5.18f),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("TH Small Bees")]
    public static State THSmallBees =>
        new(
            new Follow(5.18f, 0.5f, 10, cooldownMS: 0),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("TH Fat Bees")]
    public static State THFatBees =>
        new(
            new Wander(4.62f),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("TH Red Fat Bees")]
    public static State THRedFatBees =>
        new(
            new Follow(5.18f, 2, 10, cooldownMS: 0),
            new Shoot(10, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("TH Maggot Egg1")]
    public static State THMaggotEgg1 =>
        new(
            new TransformOnDeath("TH Maggots", min: 3, max: 4)
        );

    [CharacterBehavior("TH Maggot Egg2")]
    public static State THMaggotEgg2 =>
        new(
            new TransformOnDeath("TH Maggots", min: 3, max: 4)
        );

    [CharacterBehavior("TH Maggot Egg3")]
    public static State THMaggotEgg3 =>
        new(
            new TransformOnDeath("TH Maggots", min: 3, max: 4)
        );

    [CharacterBehavior("TH Mini Hive")]
    public static State THMiniHive =>
        new(
            new TimedTransition(500, TransitionType.Random, "small", "red", "normal"),
            new State("small",
                new TransformOnDeath("TH Small Bees", min: 2, max: 3)
            ),
            new State("red",
                new TransformOnDeath("TH Red Fat Bees", min: 2, max: 2)
            ),
            new State("normal",
                new TransformOnDeath("TH Fat Bees", min: 2, max: 2)
            )
        );
}
