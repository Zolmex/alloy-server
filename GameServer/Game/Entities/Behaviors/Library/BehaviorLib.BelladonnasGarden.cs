using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("vlntns Botany Bella")]
    public static State VlntnsBotanyBella =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Potion of Life", 0.5f, 0.005f),
                new ItemLoot("Potion of Vitality", 1, 0.005f),
                new ItemLoot("Potion of Wisdom", 1, 0.005f),
                new ItemLoot("Bella's Key", 0.01f, 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new ScaleHP(20),
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("Thorns", radius: 3)
            ),
            new State("Thorns",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 2000),
                new Taunt("You are nothing more than nutriment for my roots."),
                new Shoot(10, count: 4, shootAngle: 45, predictive: 0.7f, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 30, projectilePropsId: 3, angleOffset: 45, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 2, shootAngle: 30, projectilePropsId: 3, angleOffset: -45, cooldownMS: 1000, targeted: true),
                new HpLessTransition(0.9f, "Berries")
            ),
            new State("Berries",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 2000),
                new Prioritize(
                    new StayCloseToSpawn(3.51f),
                    new Wander(3.51f)
                ),
                new Shoot(10, count: 12, shootAngle: 30, projectilePropsId: 1, cooldownMS: 5000, targeted: true),
                new Shoot(10, count: 12, shootAngle: 30, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new HpLessTransition(0.7f, "Petals")
            ),
            new State("Petals",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 2000),
                new HpLessTransition(0.4f, "Planting"),
                new State("Volley",
                    new Shoot(15, count: 12, shootAngle: 30, coolDownOffset: 600, cooldownMS: 99999, targeted: true),
                    new TimedTransition(800, "Petal Ring")
                ),
                new State("Petal Ring",
                    new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 2, rotateAngle: 22.5f, cooldownMS: 250),
                    new TimedTransition(1500, "Petal Ring Back")
                ),
                new State("Petal Ring Back",
                    new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 2, fixedAngle: 135, rotateAngle: -22.5f,
                        cooldownMS: 250),
                    new TimedTransition(1750, "Leaves")
                ),
                new State("Leaves",
                    new Shoot(15, count: 2, shootAngle: 30, projectilePropsId: 3, angleOffset: 45, cooldownMS: 99999,
                        targeted: true),
                    new Shoot(15, count: 2, shootAngle: 30, projectilePropsId: 3, angleOffset: -45, cooldownMS: 99999,
                        targeted: true),
                    new TimedTransition(200, "Volley")
                )
            ),
            new State("Planting",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Taunt("You will be as food for my children!"),
                new Flash(0xF0E68C, 0.5, 10),
                new ReturnToSpawn(6.29f),
                new TimedTransition(5000, "Garden")
            ),
            new State("Garden",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 2000),
                new TossObject("vlntns Red", 8.5f, 15, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 6, 30, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Yellow", 3, 45, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 8.5f, 60, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Red", 6, 75, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 3, 90, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Yellow", 8.5f, 105, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 6, 120, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Red", 3, 135, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 8.5f, 150, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Yellow", 6, 165, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 3, 180, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Red", 8.5f, 195, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 6, 210, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Yellow", 3, 225, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 8.5f, 240, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Red", 6, 255, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 3, 270, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Yellow", 8.5f, 285, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 6, 300, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Red", 3, 315, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 8.5f, 330, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Yellow", 6, 345, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns White", 3, 360, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Bella Bud 1", 4, 45, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Bella Bud 2", 4, 135, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Bella Bud 3", 4, 225, cooldownMS: 99999, tossInvis: true),
                new TossObject("vlntns Bella Bud 4", 4, 315, cooldownMS: 99999, tossInvis: true),
                new HpLessTransition(0.2f, "Calling"),
                new State("One Berry",
                    new Shoot(15, projectilePropsId: 1, fixedAngle: 45, cooldownMS: 99999),
                    new Shoot(15, projectilePropsId: 1, fixedAngle: 135, cooldownMS: 99999),
                    new Shoot(15, projectilePropsId: 1, fixedAngle: 225, cooldownMS: 99999),
                    new Shoot(15, projectilePropsId: 1, fixedAngle: 315, cooldownMS: 99999),
                    new TimedTransition(800, "Two Berries")
                ),
                new State("Two Berries",
                    new Shoot(15, count: 2, shootAngle: 10, projectilePropsId: 1, fixedAngle: 40, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 10, projectilePropsId: 1, fixedAngle: 130, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 10, projectilePropsId: 1, fixedAngle: 220, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 10, projectilePropsId: 1, fixedAngle: 310, cooldownMS: 99999),
                    new TimedTransition(800, "Two Wide Berries")
                ),
                new State("Two Wide Berries",
                    new Shoot(15, count: 2, shootAngle: 15, projectilePropsId: 1, fixedAngle: 37.5f, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 15, projectilePropsId: 1, fixedAngle: 127.5f, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 15, projectilePropsId: 1, fixedAngle: 217.5f, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 15, projectilePropsId: 1, fixedAngle: 307.5f, cooldownMS: 99999),
                    new TimedTransition(800, "One Berry")
                )
            ),
            new State("Calling",
                new Order(100, "vlntns Bella Bud 1", "Protect"),
                new Order(100, "vlntns Bella Bud 2", "Protect"),
                new Order(100, "vlntns Bella Bud 3", "Protect"),
                new Order(100, "vlntns Bella Bud 4", "Protect"),
                new Taunt("My children... Aid me..."),
                new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 3, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, predictive: 0.7f, cooldownMS: 1000, targeted: true),
                new State("One Leaf",
                    new Shoot(15, projectilePropsId: 3, fixedAngle: 45, cooldownMS: 99999),
                    new Shoot(15, projectilePropsId: 3, fixedAngle: 135, cooldownMS: 99999),
                    new Shoot(15, projectilePropsId: 3, fixedAngle: 225, cooldownMS: 99999),
                    new Shoot(15, projectilePropsId: 3, fixedAngle: 315, cooldownMS: 99999),
                    new TimedTransition(1000, "Two Leaves")
                ),
                new State("Two Leaves",
                    new Shoot(15, count: 2, shootAngle: 15, projectilePropsId: 3, fixedAngle: 37.5f, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 15, projectilePropsId: 3, fixedAngle: 127.5f, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 15, projectilePropsId: 3, fixedAngle: 217.5f, cooldownMS: 99999),
                    new Shoot(15, count: 2, shootAngle: 15, projectilePropsId: 3, fixedAngle: 307.5f, cooldownMS: 99999),
                    new TimedTransition(1000, "One Leaf")
                )
            )
        );

    [CharacterBehavior("vlntns Bella Bud 1")]
    public static State VlntnsBellaBud1 =>
        new(
            new EntityNotWithinTransition("Withered", "vlntns Botany Bella", 50),
            new State("Hunt",
                new Shoot(14, fixedAngle: 145, rotateAngle: 120, cooldownMS: 350),
                new State("Follow",
                    new Follow(6.29f, 1, 14, cooldownMS: 0),
                    new EntityWithinTransition("Stay", radius: 1)
                ),
                new State("Stay",
                    new TimedTransition(2000, "Follow")
                )
            ),
            new State("Protect",
                new Orbit(4.63f, 1.5f, 20, "vlntns Botany Bella", radiusVariance: 0.5f),
                new Shoot(14, projectilePropsId: 1, cooldownMS: 2000, targeted: true)
            ),
            new State("Withered",
                new Suicide(1000)
            )
        );

    [CharacterBehavior("vlntns Bella Bud 2")]
    public static State VlntnsBellaBud2 =>
        new(
            new EntityNotWithinTransition("Withered", "vlntns Botany Bella", 50),
            new State("Hunt",
                new Shoot(14, fixedAngle: 145, rotateAngle: 120, cooldownMS: 350),
                new State("Follow",
                    new Follow(6.29f, 1, 14, cooldownMS: 0),
                    new EntityWithinTransition("Stay", radius: 1)
                ),
                new State("Stay",
                    new TimedTransition(2000, "Follow")
                )
            ),
            new State("Protect",
                new Orbit(4.63f, 1.5f, 20, "vlntns Botany Bella", radiusVariance: 0.5f),
                new Shoot(14, projectilePropsId: 1, cooldownMS: 2000, targeted: true)
            ),
            new State("Withered",
                new Suicide(1000)
            )
        );

    [CharacterBehavior("vlntns Bella Bud 3")]
    public static State VlntnsBellaBud3 =>
        new(
            new EntityNotWithinTransition("Withered", "vlntns Botany Bella", 50),
            new State("Hunt",
                new Shoot(14, fixedAngle: 145, rotateAngle: 120, cooldownMS: 350),
                new State("Follow",
                    new Follow(6.29f, 1, 14, cooldownMS: 0),
                    new EntityWithinTransition("Stay", radius: 1)
                ),
                new State("Stay",
                    new TimedTransition(2000, "Follow")
                )
            ),
            new State("Protect",
                new Orbit(4.63f, 1.5f, 20, "vlntns Botany Bella", radiusVariance: 0.5f),
                new Shoot(14, projectilePropsId: 1, cooldownMS: 2000, targeted: true)
            ),
            new State("Withered",
                new Suicide(1000)
            )
        );

    [CharacterBehavior("vlntns Bella Bud 4")]
    public static State VlntnsBellaBud4 =>
        new(
            new EntityNotWithinTransition("Withered", "vlntns Botany Bella", 50),
            new State("Hunt",
                new Shoot(14, fixedAngle: 145, rotateAngle: 120, cooldownMS: 350),
                new State("Follow",
                    new Follow(6.29f, 1, 14, cooldownMS: 0),
                    new EntityWithinTransition("Stay", radius: 1)
                ),
                new State("Stay",
                    new TimedTransition(2000, "Follow")
                )
            ),
            new State("Protect",
                new Orbit(4.63f, 1.5f, 20, "vlntns Botany Bella", radiusVariance: 0.5f),
                new Shoot(14, projectilePropsId: 1, cooldownMS: 2000, targeted: true)
            ),
            new State("Withered",
                new Suicide(1000)
            )
        );

    [CharacterBehavior("vlntns Red")]
    public static State VlntnsRed =>
        new(
            new State("Growing",
                new SetAltTexture(1, 6, 200),
                new TimedTransition(1000, "Bloom")
            ),
            new State("Bloom",
                new TransformOnDeath("vlntns White"),
                new Shoot(20, count: 6, shootAngle: 60, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Withered", "vlntns Botany Bella", 50)
            ),
            new State("Withered",
                new Suicide(1000)
            )
        );

    [CharacterBehavior("vlntns White")]
    public static State VlntnsWhite =>
        new(
            new State("Growing",
                new SetAltTexture(1, 6, 200),
                new TimedTransition(1000, "Bloom")
            ),
            new State("Bloom",
                new TransformOnDeath("vlntns Yellow"),
                new Shoot(20, count: 6, shootAngle: 60, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Withered", "vlntns Botany Bella", 50)
            ),
            new State("Withered",
                new Suicide(1000)
            )
        );

    [CharacterBehavior("vlntns Yellow")]
    public static State VlntnsYellow =>
        new(
            new State("Growing",
                new SetAltTexture(1, 6, 200),
                new TimedTransition(1000, "Bloom")
            ),
            new State("Bloom",
                new TransformOnDeath("vlntns Red"),
                new Shoot(20, count: 6, shootAngle: 60, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Withered", "vlntns Botany Bella", 50)
            ),
            new State("Withered",
                new Suicide(1000)
            )
        );
}
