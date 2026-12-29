using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Tomb Defender")]
    public static State TombDefender =>
        new(
            new LootDrop(
                new ItemLoot("Potion of Life", 1, 0.01f),
                new ItemLoot("Potion of Life", 0.5f, 0.01f),
                new ItemLoot("Tomb of the Ancients Key", 0.01f, 0.01f),
                new ItemLoot("Ring of the Pyramid", 0.009f, 0.02f),
                new ItemLoot("Tome of Holy Protection", 0.009f, 0.02f)
            ),
            new ScaleHP(20),
            new State("idle",
                new Taunt("THIS WILL NOW BE YOUR TOMB!"),
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new HpLessTransition(0.989f, "weakning")
            ),
            new State("weakning",
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Taunt("Impudence! I am an Immortal, I needn't waste time on you!"),
                new Shoot(50, count: 20, shootAngle: 18, projectilePropsId: 3, cooldownMS: 6000, targeted: true),
                new State("blue shield 1",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 1")
                ),
                new State("unset blue shield 1"),
                new HpLessTransition(0.979f, "active")
            ),
            new State("active",
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, fixedAngle: 22.5f, cooldownMS: 1000),
                new Shoot(50, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 5000),
                new Shoot(50, count: 5, shootAngle: 72, cooldownMS: 5000),
                new HpLessTransition(0.7f, "boomerang")
            ),
            new State("boomerang",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("Nut, disable our foes!"),
                new Shoot(50, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(50, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 2, shootAngle: 90, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new State("blue shield 2",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 2")
                ),
                new State("unset blue shield 2"),
                new HpLessTransition(0.55f, "double shot")
            ),
            new State("double shot",
                new Taunt("Geb, eradicate these cretins from our tomb!"),
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(50, count: 2, shootAngle: 10, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 4, shootAngle: 15, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 2, shootAngle: 90, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new HpLessTransition(0.4f, "artifacts")
            ),
            new State("artifacts",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Taunt("Nut, let them wish they were dead!"),
                new Orbit(3, 7, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(50, count: 2, shootAngle: 10, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 4, shootAngle: 15, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 2, shootAngle: 90, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new Spawn("Pyramid Artifact 1", maxSpawnsPerReset: 1),
                new Spawn("Pyramid Artifact 2", maxSpawnsPerReset: 1),
                new State("blue shield 3",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 3")
                ),
                new State("unset blue shield 3"),
                new HpLessTransition(0.25f, "artifacts 2")
            ),
            new State("artifacts 2",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Taunt("My artifacts shall prove my wall of defense is impenetrable!"),
                new Orbit(3, 7, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(50, count: 3, shootAngle: 10, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 5, shootAngle: 15, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 2, shootAngle: 80, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new Shoot(50, count: 2, shootAngle: 90, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new Spawn("Pyramid Artifact 1", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new State("blue shield 4",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 4")
                ),
                new State("unset blue shield 4"),
                new HpLessTransition(0.06f, "rage")
            ),
            new State("rage",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Taunt("The end of your path is here!"),
                new Prioritize(
                    new Follow(9.06f, 6, 10, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Flash(0xFF0000, 1, 9000001),
                new Shoot(50, count: 10, shootAngle: 10, projectilePropsId: 4, coolDownOffset: 750, cooldownMS: 750,
                    targeted: true),
                new Shoot(50, count: 5, shootAngle: 10, projectilePropsId: 4, angleOffset: 180, coolDownOffset: 500,
                    cooldownMS: 500, targeted: true),
                new Shoot(50, cooldownMS: 1000, targeted: true),
                new Shoot(50, count: 3, shootAngle: 15, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(50, count: 2, shootAngle: 90, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Spawn("Pyramid Artifact 1", maxSpawnsPerReset: 1),
                new Spawn("Pyramid Artifact 2", maxSpawnsPerReset: 1),
                new Spawn("Pyramid Artifact 3", maxSpawnsPerReset: 1),
                new State("blue shield 5",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 5")
                ),
                new State("unset blue shield 5")
            )
        );

    [CharacterBehavior("Tomb Support")]
    public static State TombSupport =>
        new(
            new LootDrop(
                new ItemLoot("Potion of Life", 1, 0.01f),
                new ItemLoot("Tomb of the Ancients Key", 0.01f, 0.01f),
                new ItemLoot("Ring of the Sphinx", 0.009f, 0.01f)
            ),
            new ScaleHP(20),
            new State("idle",
                new Taunt("ENOUGH OF YOUR VANDALISM!"),
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(4, 5, target: "Tomb Boss Anchor", speedVariance: 0.4f, radiusVariance: 0.5f),
                new HpLessTransition(0.9875f, "weakning")
            ),
            new State("weakning",
                new Orbit(4, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("Impudence! I am an immortal, I needn't take you seriously.", range: 15),
                new Shoot(50, count: 20, shootAngle: 18, projectilePropsId: 7, coolDownOffset: 2000, cooldownMS: 6000,
                    targeted: true),
                new State("blue shield 1",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 1")
                ),
                new State("unset blue shield 1"),
                new HpLessTransition(0.9788f, "active")
            ),
            new State("active",
                new Orbit(4, 4, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Shoot(20, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(12, count: 3, shootAngle: 120, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 2500),
                new Shoot(12, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 1500,
                    cooldownMS: 2500),
                new Shoot(12, count: 5, shootAngle: 72, projectilePropsId: 3, coolDownOffset: 2000, cooldownMS: 2500),
                new Shoot(12, count: 6, shootAngle: 60, projectilePropsId: 4, fixedAngle: 30, coolDownOffset: 2500,
                    cooldownMS: 2500),
                new State("blue shield 2",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 2")
                ),
                new State("unset blue shield 2"),
                new HpLessTransition(0.9f, "boomerang")
            ),
            new State("boomerang",
                new Orbit(4, 6, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("Bes, protect me at once!"),
                new Shoot(20, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(20, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(12, count: 3, shootAngle: 120, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 2500),
                new Shoot(12, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 1500,
                    cooldownMS: 2500),
                new Shoot(12, count: 5, shootAngle: 72, projectilePropsId: 3, coolDownOffset: 2000, cooldownMS: 2500),
                new Shoot(12, count: 6, shootAngle: 60, projectilePropsId: 4, fixedAngle: 30, coolDownOffset: 2500,
                    cooldownMS: 2500),
                new HpLessTransition(0.7f, "paralyze")
            ),
            new State("paralyze",
                new Orbit(4, 7, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("Geb, eradicate these cretins from our tomb!"),
                new Shoot(20, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(20, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(999, count: 2, shootAngle: 10, projectilePropsId: 8, fixedAngle: -5, rotateAngle: 180,
                    cooldownMS: 1000),
                new Shoot(12, count: 3, shootAngle: 120, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 2500),
                new Shoot(12, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 1500,
                    cooldownMS: 2500),
                new Shoot(12, count: 5, shootAngle: 72, projectilePropsId: 3, coolDownOffset: 2000, cooldownMS: 2500),
                new Shoot(12, count: 6, shootAngle: 60, projectilePropsId: 4, fixedAngle: 30, coolDownOffset: 2500,
                    cooldownMS: 2500),
                new HpLessTransition(0.5f, "artifacts")
            ),
            new State("artifacts",
                new Orbit(4, 4, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("My artifacts shall make your lethargic lives end much more swiftly!"),
                new Shoot(20, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(20, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(12, count: 3, shootAngle: 120, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 2500),
                new Shoot(12, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 1500,
                    cooldownMS: 2500),
                new Shoot(12, count: 5, shootAngle: 72, projectilePropsId: 3, coolDownOffset: 2000, cooldownMS: 2500),
                new Shoot(12, count: 6, shootAngle: 60, projectilePropsId: 4, fixedAngle: 30, coolDownOffset: 2500,
                    cooldownMS: 2500),
                new Spawn("Sphinx Artifact 1", maxSpawnsPerReset: 1),
                new State("blue shield 3",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 3")
                ),
                new State("unset blue shield 3"),
                new HpLessTransition(0.3f, "double shoot")
            ),
            new State("double shoot",
                new Orbit(4, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Shoot(20, count: 2, shootAngle: 15, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(20, count: 2, shootAngle: 15, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(12, count: 3, shootAngle: 120, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 2500),
                new Shoot(12, count: 4, shootAngle: 90, projectilePropsId: 2, fixedAngle: 45, coolDownOffset: 1500,
                    cooldownMS: 2500),
                new Shoot(12, count: 5, shootAngle: 72, projectilePropsId: 3, coolDownOffset: 2000, cooldownMS: 2500),
                new Shoot(12, count: 6, shootAngle: 60, projectilePropsId: 4, fixedAngle: 30, coolDownOffset: 2500,
                    cooldownMS: 2500),
                new Spawn("Sphinx Artifact 1", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new State("blue shield 4",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 4")
                ),
                new State("unset blue shield 4"),
                new HpLessTransition(0.06f, "rage")
            ),
            new State("rage",
                new Taunt("This cannot be! You shall not succeed!"),
                new Prioritize(
                    new Follow(9.06f, 6, 15, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Flash(0xFF0000, 1, 9000001),
                new Shoot(20, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(20, cooldownMS: 750, targeted: true),
                new Shoot(12, count: 4, shootAngle: 90, projectilePropsId: 1, fixedAngle: 45, coolDownOffset: 1000,
                    cooldownMS: 2500),
                new Shoot(12, count: 5, shootAngle: 72, projectilePropsId: 2, coolDownOffset: 1500, cooldownMS: 2500),
                new Shoot(12, count: 6, shootAngle: 60, projectilePropsId: 3, fixedAngle: 30, coolDownOffset: 2000,
                    cooldownMS: 2500),
                new Shoot(12, count: 8, shootAngle: 45, projectilePropsId: 4, fixedAngle: 22.5f, coolDownOffset: 2500,
                    cooldownMS: 2500),
                new Shoot(999, count: 6, shootAngle: 10, projectilePropsId: 8, angleOffset: 180, cooldownMS: 500,
                    targeted: true),
                new Spawn("Sphinx Artifact 1", maxSpawnsPerReset: 1),
                new State("blue shield 5",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 5")
                ),
                new State("unset blue shield 5")
            )
        );

    [CharacterBehavior("Tomb Attacker")]
    public static State TombAttacker =>
        new(
            new LootDrop(
                new ItemLoot("Tomb of the Ancients Key", 0.01f, 0.01f),
                new ItemLoot("Potion of Life", 1, 0.01f),
                new ItemLoot("Potion of Life", 1, 0.01f),
                new ItemLoot("Ring of the Nile", 0.009f, 0.01f)
            ),
            new ScaleHP(20),
            new State("idle",
                new Taunt("ENOUGH OF YOUR VANDALISM!"),
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new HpLessTransition(0.988f, "weakning")
            ),
            new State("weakning",
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Shoot(50, count: 20, shootAngle: 18, projectilePropsId: 3, coolDownOffset: 2000, cooldownMS: 6000,
                    targeted: true),
                new State("blue shield 1",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 1")
                ),
                new State("unset blue shield 1"),
                new HpLessTransition(0.9788f, "active")
            ),
            new State("active",
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Shoot(14, count: 2, shootAngle: 10, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(12, cooldownMS: 2000, targeted: true),
                new State("Grenade 1",
                    new AOE(3, 160, 1500, 10),
                    new TimedTransition(1500, "Grenade 2")
                ),
                new State("Grenade 2",
                    new AOE(4, 120, 1500, 10),
                    new TimedTransition(1500, "Grenade 1")
                ),
                new HpLessTransition(0.72f, "lets dance")
            ),
            new State("lets dance",
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("Bes, protect me at once!"),
                new Shoot(14, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, angleOffset: 270, cooldownMS: 1000,
                    targeted: true),
                new Shoot(11, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 5000),
                new Shoot(12, count: 2, shootAngle: 45, cooldownMS: 1500, targeted: true),
                new Shoot(99, projectilePropsId: 4, cooldownMS: 500, targeted: true),
                new Spawn("Scarab", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 3),
                new State("blue shield 2",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 2")
                ),
                new State("unset blue shield 2",
                    new TimedTransition(3000, "Grenade 3")
                ),
                new State("Grenade 3",
                    new AOE(3, 160, 1500, 10),
                    new TimedTransition(1500, "Grenade 4")
                ),
                new State("Grenade 4",
                    new AOE(4, 120, 1500, 10),
                    new TimedTransition(1500, "Grenade 3")
                ),
                new HpLessTransition(0.675f, "more muthafucka")
            ),
            new State("more muthafucka",
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("Nut, disable our foes!"),
                new Spawn("Scarab", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 3),
                new Shoot(14, count: 2, shootAngle: 10, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, angleOffset: 270, cooldownMS: 1000,
                    targeted: true),
                new Shoot(11, count: 10, shootAngle: 36, projectilePropsId: 1, fixedAngle: 18, cooldownMS: 5000),
                new Shoot(12, cooldownMS: 2000, targeted: true),
                new Shoot(12, count: 2, shootAngle: 45, cooldownMS: 2000, targeted: true),
                new Shoot(99, projectilePropsId: 4, cooldownMS: 500, targeted: true),
                new Shoot(99, projectilePropsId: 4, angleOffset: 90, cooldownMS: 500, targeted: true),
                new State("Grenade 5",
                    new AOE(3, 160, 1500, 10),
                    new TimedTransition(1500, "Grenade 6")
                ),
                new State("Grenade 6",
                    new AOE(4, 120, 1500, 10),
                    new TimedTransition(1500, "Grenade 5")
                ),
                new HpLessTransition(0.4f, "artifacts")
            ),
            new State("artifacts",
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("My artifacts shall destroy you from your soul your flesh!"),
                new Spawn("Scarab", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 3),
                new Shoot(14, count: 2, shootAngle: 10, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, angleOffset: 270, cooldownMS: 1000,
                    targeted: true),
                new Shoot(11, count: 10, shootAngle: 36, projectilePropsId: 1, fixedAngle: 18, cooldownMS: 5000),
                new Shoot(12, cooldownMS: 2000, targeted: true),
                new Shoot(12, count: 2, shootAngle: 45, cooldownMS: 2000, targeted: true),
                new Shoot(99, projectilePropsId: 4, cooldownMS: 500, targeted: true),
                new Shoot(99, projectilePropsId: 4, angleOffset: 90, cooldownMS: 500, targeted: true),
                new Spawn("Nile Artifact 1", maxSpawnsPerReset: 1),
                new State("blue shield 3",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 3")
                ),
                new State("unset blue shield 3",
                    new TimedTransition(3000, "Grenade 7")
                ),
                new State("Grenade 7",
                    new AOE(5, 45, 1500, 10),
                    new TimedTransition(1500, "Grenade 8")
                ),
                new State("Grenade 8",
                    new AOE(4, 100, 1500, 10),
                    new TimedTransition(1500, "Grenade 9")
                ),
                new State("Grenade 9",
                    new AOE(3, 120, 1500, 10),
                    new TimedTransition(1500, "Grenade 7")
                ),
                new HpLessTransition(0.2f, "artifacts 2")
            ),
            new State("artifacts 2",
                new Orbit(3, 5, 10, target: "Tomb Boss Anchor", speedVariance: 0.2f, radiusVariance: 0.5f),
                new Taunt("My artifacts shall destroy you from your soul your flesh!"),
                new Spawn("Scarab", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 3),
                new Shoot(14, count: 2, shootAngle: 10, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, angleOffset: 270, cooldownMS: 1000,
                    targeted: true),
                new Shoot(11, count: 10, shootAngle: 36, projectilePropsId: 1, fixedAngle: 18, cooldownMS: 5000),
                new Shoot(12, cooldownMS: 2000, targeted: true),
                new Shoot(12, count: 2, shootAngle: 45, cooldownMS: 2000, targeted: true),
                new Shoot(99, projectilePropsId: 4, cooldownMS: 500, targeted: true),
                new Shoot(99, projectilePropsId: 4, angleOffset: 90, cooldownMS: 500, targeted: true),
                new Spawn("Nile Artifact 1", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new State("blue shield 4",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 4")
                ),
                new State("unset blue shield 4",
                    new TimedTransition(3000, "Grenade 10")
                ),
                new State("Grenade 10",
                    new AOE(5, 45, 1500, 10),
                    new TimedTransition(1500, "Grenade 11")
                ),
                new State("Grenade 11",
                    new AOE(4, 100, 1500, 10),
                    new TimedTransition(1500, "Grenade 12")
                ),
                new State("Grenade 12",
                    new AOE(3, 120, 1500, 10),
                    new TimedTransition(1500, "Grenade 10")
                ),
                new HpLessTransition(0.06f, "rage")
            ),
            new State("rage",
                new Taunt("This cannot be! You shall not succeed!"),
                new Flash(0xFF0000, 1, 9000001),
                new StayAwayFrom(6.29f, 6, 6, cooldownMS: 0),
                new Shoot(11, count: 10, shootAngle: 36, projectilePropsId: 1, fixedAngle: 18, cooldownMS: 5000),
                new Shoot(14, count: 2, shootAngle: 10, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, projectilePropsId: 2, cooldownMS: 500, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(14, count: 2, shootAngle: 90, projectilePropsId: 2, angleOffset: 270, cooldownMS: 1000,
                    targeted: true),
                new Shoot(12, cooldownMS: 2000, targeted: true),
                new Shoot(12, count: 2, shootAngle: 45, cooldownMS: 2000, targeted: true),
                new Spawn("Scarab", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 3),
                new Spawn("Nile Artifact 1", maxSpawnsPerReset: 1),
                new State("blue shield 5",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "unset blue shield 5")
                ),
                new State("unset blue shield 5",
                    new TimedTransition(3000, "Grenade 13")
                ),
                new State("Grenade 13",
                    new AOE(3, 150, 1500, 10),
                    new TimedTransition(1500, "Grenade 14")
                ),
                new State("Grenade 14",
                    new AOE(4, 120, 1500, 10),
                    new TimedTransition(1500, "Grenade 13")
                )
            )
        );

    [CharacterBehavior("Pyramid Artifact 1")]
    public static State PyramidArtifact1 =>
        new(
            new Orbit(3, 2, target: "Tomb Defender", speedVariance: 0.3f, radiusVariance: 0.5f),
            new Follow(5.46f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(3, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Pyramid Artifact 2")]
    public static State PyramidArtifact2 =>
        new(
            new Orbit(3, 2, target: "Tomb Attacker", speedVariance: 0.3f, radiusVariance: 0.5f),
            new Follow(11.84f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(3, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Pyramid Artifact 3")]
    public static State PyramidArtifact3 =>
        new(
            new Orbit(6.29f, 2, target: "Tomb Support", speedVariance: 0.56f, radiusVariance: 0.5f),
            new Follow(5.46f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(3, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Sphinx Artifact 1")]
    public static State SphinxArtifact1 =>
        new(
            new Orbit(3, 2, target: "Tomb Defender", speedVariance: 0.3f, radiusVariance: 0.5f),
            new Follow(11.84f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(12, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Sphinx Artifact 2")]
    public static State SphinxArtifact2 =>
        new(
            new Orbit(3, 2, target: "Tomb Attacker", speedVariance: 0.3f, radiusVariance: 0.5f),
            new Follow(11.84f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(12, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Sphinx Artifact 3")]
    public static State SphinxArtifact3 =>
        new(
            new Orbit(3, 2, target: "Tomb Support", speedVariance: 0.3f, radiusVariance: 0.5f),
            new Follow(11.84f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(12, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Nile Artifact 1")]
    public static State NileArtifact1 =>
        new(
            new Orbit(3, 2, target: "Tomb Defender", speedVariance: 0.3f, radiusVariance: 0.5f),
            new Follow(11.84f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(12, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Nile Artifact 2")]
    public static State NileArtifact2 =>
        new(
            new Orbit(3, 2, target: "Tomb Attacker", speedVariance: 0.3f, radiusVariance: 0.5f),
            new Follow(11.84f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(12, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Nile Artifact 3")]
    public static State NileArtifact3 =>
        new(
            new Orbit(3, 2, target: "Tomb Support", speedVariance: 0.3f, radiusVariance: 0.5f),
            new Follow(11.84f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
            new Shoot(12, count: 3, shootAngle: 120, cooldownMS: 2500, targeted: true)
        );

    [CharacterBehavior("Tomb Defender Statue")]
    public static State TombDefenderStatue =>
        new(
            new State("Fight",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("checkActive", "Inactive Sarcophagus", 1000),
                new EntityNotWithinTransition("checkInactive", "Active Sarcophagus", 1000)
            ),
            new State("checkActive",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("ItsGoTime", "Active Sarcophagus", 1000)
            ),
            new State("checkInactive",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("ItsGoTime", "Inactive Sarcophagus", 1000)
            ),
            new State("ItsGoTime",
                new Transform("Tomb Defender")
            )
        );

    [CharacterBehavior("Tomb Support Statue")]
    public static State TombSupportStatue =>
        new(
            new State("Fight",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("checkActive", "Inactive Sarcophagus", 1000),
                new EntityNotWithinTransition("checkInactive", "Active Sarcophagus", 1000)
            ),
            new State("checkActive",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("ItsGoTime", "Active Sarcophagus", 1000)
            ),
            new State("checkInactive",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("ItsGoTime", "Inactive Sarcophagus", 1000)
            ),
            new State("ItsGoTime",
                new Transform("Tomb Support")
            )
        );

    [CharacterBehavior("Tomb Attacker Statue")]
    public static State TombAttackerStatue =>
        new(
            new State("Fight",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("checkActive", "Inactive Sarcophagus", 1000),
                new EntityNotWithinTransition("checkInactive", "Active Sarcophagus", 1000)
            ),
            new State("checkActive",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("ItsGoTime", "Active Sarcophagus", 1000)
            ),
            new State("checkInactive",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityNotWithinTransition("ItsGoTime", "Inactive Sarcophagus", 1000)
            ),
            new State("ItsGoTime",
                new Transform("Tomb Attacker")
            )
        );

    [CharacterBehavior("Inactive Sarcophagus")]
    public static State InactiveSarcophagus =>
        new(
            new State("Fight", // Only its own priests matter, there are more around the other sarcophagi
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntitiesNotWithinTransition(14, "activate", "Beam Priest", "Beam Priestess")
            ),
            new State("activate",
                new Transform("Active Sarcophagus")
            )
        );

    [CharacterBehavior("Scarab")]
    public static State Scarab =>
        new(
            new State("Idle",
                new Wander(1.29f),
                new EntityWithinTransition("Chase", radius: 7)
            ),
            new State("Chase",
                new Follow(9.06f, 0, 7, cooldownMS: 0),
                new Shoot(3, projectilePropsId: 1, cooldownMS: 500, targeted: true),
                new EntityNotWithinTransition("Idle", radius: 7)
            )
        );

    [CharacterBehavior("Active Sarcophagus")]
    public static State ActiveSarcophagus =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.002f),
                new ItemLoot("Health Potion", 0.15f),
                new ItemLoot("Tincture of Mana", 0.15f, 0.32f),
                new ItemLoot("Tincture of Dexterity", 0.15f, 0.32f),
                new ItemLoot("Tincture of Life", 0.15f, 0.32f)
            ),
            new State("Fight",
                new HpLessTransition(0.6f, "stun")
            ),
            new State("stun",
                new Shoot(50, count: 8, shootAngle: 10, coolDownOffset: 500, cooldownMS: 9999999, targeted: true),
                new Shoot(50, count: 8, shootAngle: 10, coolDownOffset: 1000, cooldownMS: 9999999, targeted: true),
                new Shoot(50, count: 8, shootAngle: 10, coolDownOffset: 1500, cooldownMS: 9999999, targeted: true),
                new TimedTransition(1500, "idle")
            ),
            new State("idle",
                new ChangeSize(100, 100)
            )
        );

    [CharacterBehavior("Eagle Sentry")]
    public static State EagleSentry =>
        new(
            new State("Idle",
                new Wander(0.91f),
                new EntityWithinTransition("Chase", radius: 12)
            ),
            new State("Chase",
                new Follow(4.62f, 0, 7, cooldownMS: 0),
                new Shoot(25, count: 12, shootAngle: 30, projectilePropsId: 1, cooldownMS: 3000, targeted: true),
                new EntityNotWithinTransition("Idle", radius: 12)
            )
        );

    [CharacterBehavior("Bloated Mummy")]
    public static State BloatedMummy =>
        new(
            new State("Idle",
                new Wander(0.91f),
                new EntityWithinTransition("Chase", radius: 12)
            ),
            new State("Chase",
                new Follow(4.07f, 0, 7, cooldownMS: 0),
                new Reproduce("Scarab", cooldownMs: 3000, maxDensity: 3, densityRadius: 10, cooldownOffsetMs: 3000),
                new Shoot(25, count: 22, shootAngle: 16.3636f, cooldownMS: 2250, targeted: true),
                new EntityNotWithinTransition("Idle", radius: 12)
            )
        );

    [CharacterBehavior("Lion Archer")]
    public static State LionArcher =>
        new(
            new State("Idle",
                new Wander(0.91f),
                new EntityWithinTransition("Chase", radius: 12)
            ),
            new State("Chase",
                new Follow(2.96f, 0, 7, cooldownMS: 0),
                new Shoot(25, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 1250, targeted: true),
                new Shoot(25, projectilePropsId: 3, cooldownMS: 6000),
                new Shoot(25, projectilePropsId: 3, fixedAngle: 90, cooldownMS: 6000),
                new Shoot(25, projectilePropsId: 3, fixedAngle: 180, cooldownMS: 6000),
                new Shoot(25, projectilePropsId: 3, fixedAngle: 270, cooldownMS: 6000),
                new EntityNotWithinTransition("Idle", radius: 12)
            )
        );

    [CharacterBehavior("Jackal Warrior")]
    public static State JackalWarrior =>
        new(
            new State("Idle",
                new Wander(0.91f),
                new EntityWithinTransition("Chase", radius: 12)
            ),
            new State("Chase",
                new Follow(5.74f, 0, 7, cooldownMS: 0),
                new Shoot(25, cooldownMS: 1250, targeted: true),
                new EntityNotWithinTransition("Idle", radius: 12)
            )
        );

    [CharacterBehavior("Jackal Assassin")]
    public static State JackalAssassin =>
        new(
            new State("Idle",
                new Wander(0.91f),
                new EntityWithinTransition("Chase", radius: 12)
            ),
            new State("Chase",
                new Follow(5.74f, 0, 7, cooldownMS: 0),
                new Shoot(25, cooldownMS: 1250, targeted: true),
                new EntityNotWithinTransition("Idle", radius: 12)
            )
        );

    [CharacterBehavior("Jackal Veteran")]
    public static State JackalVeteran =>
        new(
            new State("Idle",
                new Wander(0.91f),
                new EntityWithinTransition("Chase", radius: 12)
            ),
            new State("Chase",
                new Follow(5.74f, 0, 7, cooldownMS: 0),
                new Shoot(25, cooldownMS: 1250, targeted: true),
                new EntityNotWithinTransition("Idle", radius: 12)
            )
        );

    [CharacterBehavior("Jackal Lord")]
    public static State JackalLord =>
        new(
            new State("Idle",
                new Wander(0.91f),
                new EntityWithinTransition("Chase", radius: 12)
            ),
            new State("Chase",
                new Follow(5.74f, 0, 7, cooldownMS: 0),
                new Reproduce("Jackal Warrior", cooldownMs: 10000, maxDensity: 2, densityRadius: 10,
                    cooldownOffsetMs: 10000),
                new Reproduce("Jackal Veteran", cooldownMs: 10000, maxDensity: 1, densityRadius: 10,
                    cooldownOffsetMs: 10000),
                new Reproduce("Jackal Assassin", cooldownMs: 10000, maxDensity: 1, densityRadius: 10,
                    cooldownOffsetMs: 10000),
                new Shoot(25, count: 4, shootAngle: 25, cooldownMS: 1250, targeted: true),
                new EntityNotWithinTransition("Idle", radius: 12)
            )
        );

    [CharacterBehavior("Beam Priest")]
    public static State BeamPriest =>
        new(
            new State("weakning",
                new Orbit(2.96f, 6, target: "Inactive Sarcophagus", speedVariance: 0.22f, radiusVariance: 0.5f),
                new Shoot(50, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 3500, targeted: true),
                new Shoot(50, count: 6, shootAngle: 60, cooldownMS: 7210, targeted: true)
            )
        );

    [CharacterBehavior("Tomb Thunder Turret")]
    public static State TombThunderTurret =>
        new(
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2500, "Spin")
            ),
            new State("Spin",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2000, "Pause"),
                new State("Quadforce1",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -120, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce2")
                ),
                new State("Quadforce2",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -105, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce3")
                ),
                new State("Quadforce3",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -90, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce4")
                ),
                new State("Quadforce4",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -75, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce5")
                ),
                new State("Quadforce5",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -60, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce6")
                ),
                new State("Quadforce6",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -45, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce7")
                ),
                new State("Quadforce7",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -30, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce8")
                ),
                new State("Quadforce8",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -15, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce1")
                )
            ),
            new State("Pause",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(5000, "Spin")
            )
        );

    [CharacterBehavior("Tomb Fire Turret")]
    public static State TombFireTurret =>
        new(
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2500, "Spin")
            ),
            new State("Spin",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2000, "Pause"),
                new State("Quadforce1",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -120, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce2")
                ),
                new State("Quadforce2",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -105, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce3")
                ),
                new State("Quadforce3",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -90, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce4")
                ),
                new State("Quadforce4",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -75, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce5")
                ),
                new State("Quadforce5",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -60, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce6")
                ),
                new State("Quadforce6",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -45, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce7")
                ),
                new State("Quadforce7",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -30, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce8")
                ),
                new State("Quadforce8",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -15, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce1")
                )
            ),
            new State("Pause",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(5000, "Spin")
            )
        );

    [CharacterBehavior("Tomb Frost Turret")]
    public static State TombFrostTurret =>
        new(
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2500, "Spin")
            ),
            new State("Spin",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(2000, "Pause"),
                new State("Quadforce1",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -120, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce2")
                ),
                new State("Quadforce2",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -105, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce3")
                ),
                new State("Quadforce3",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -90, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce4")
                ),
                new State("Quadforce4",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -75, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce5")
                ),
                new State("Quadforce5",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -60, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce6")
                ),
                new State("Quadforce6",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -45, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce7")
                ),
                new State("Quadforce7",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -30, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce8")
                ),
                new State("Quadforce8",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                    new Shoot(10, count: 5, shootAngle: 60, fixedAngle: -15, cooldownMS: 300),
                    new TimedTransition(150, "Quadforce1")
                )
            ),
            new State("Pause",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(5000, "Spin")
            )
        );

    [CharacterBehavior("Beam Priestess")]
    public static State BeamPriestess =>
        new(
            new State("weakning",
                new Orbit(4.07f, 9, target: "Inactive Sarcophagus", speedVariance: 0.33f, radiusVariance: 0.5f),
                new Shoot(50, count: 6, shootAngle: 60, projectilePropsId: 1, cooldownMS: 3500, targeted: true),
                new Shoot(50, count: 2, shootAngle: 180, cooldownMS: 7210, targeted: true)
            )
        );

    [CharacterBehavior("Tomb Boss Anchor")]
    public static State TombBossAnchor =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new DropPortalOnDeath("Realm Portal"),
            new State("Idle",
                new EntitiesNotWithinTransition(300, "Death", "Tomb Support", "Tomb Attacker", "Tomb Defender",
                    "Active Sarcophagus", "Tomb Defender Statue", "Tomb Support Statue", "Tomb Attacker Statue")
            ),
            new State("Death",
                new Suicide()
            )
        );
}
