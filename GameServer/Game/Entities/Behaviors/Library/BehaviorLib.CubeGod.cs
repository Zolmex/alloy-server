using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Cube God")]
    public static State CubeGod =>
        new(
            new LootDrop(
                new ItemLoot("Dirk of Cronus", 0.003f, 0.03f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new ScaleHP(20),
            new State("Start",
                new Wander(2.4f),
                new TossObject("Cube Overseer", 3, maxAngle: 360, cooldownMS: 99999),
                new TossObject("Cube Overseer", 4, maxAngle: 360, cooldownMS: 99999),
                new TossObject("Cube Blaster", 1, maxAngle: 360, cooldownMS: 99999),
                new TossObject("Cube Blaster", 5, maxAngle: 360, cooldownMS: 99999),
                new TossObject("Cube Defender", 3, maxAngle: 360, cooldownMS: 99999),
                new TossObject("Cube Defender", 4, maxAngle: 360, cooldownMS: 99999),
                new Shoot(30, count: 9, shootAngle: 10, predictive: 1.5f, cooldownMS: 750, targeted: true),
                new Shoot(30, count: 4, shootAngle: 10, projectilePropsId: 1, predictive: 1.5f, cooldownMS: 1500,
                    targeted: true),
                new HpLessTransition(0.06f, "SpawnMed")
            ),
            new State("SpawnMed",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0xFF0000, 1, 4),
                new TimedTransition(4000, "Suicide")
            ),
            new State("Suicide",
                new Suicide(killed: true)
            )
        );

    [CharacterBehavior("Cube Overseer")]
    public static State CubeOverseer =>
        new(
            new LootDrop(
                new ItemLoot("Fire Sword", 0.05f, 0.01f)
            ),
            new Prioritize(
                new Orbit(2.82f, 10, 30, target: "Cube God", speedVariance: 0.42f, radiusVariance: 5),
                new Wander(2.82f)
            ),
            new Reproduce("Cube Defender", cooldownMs: 1000, maxDensity: 10, densityRadius: 12, cooldownOffsetMs: 1000),
            new Reproduce("Cube Blaster", cooldownMs: 1000, maxDensity: 10, densityRadius: 30, cooldownOffsetMs: 1000),
            new Shoot(10, count: 4, shootAngle: 10, cooldownMS: 750, targeted: true),
            new Shoot(10, projectilePropsId: 1, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Cube Defender")]
    public static State CubeDefender =>
        new(
            new Prioritize(
                new Orbit(6.57f, 5, 15, target: "Cube Overseer", speedVariance: 0.83f, radiusVariance: 3),
                new Wander(6.57f)
            ),
            new Shoot(10, cooldownMS: 500, targeted: true)
        );

    [CharacterBehavior("Cube Blaster")]
    public static State CubeBlaster =>
        new(
            new State("Orbit",
                new Prioritize(
                    new Orbit(6.57f, 7.5f, 40, target: "Cube Overseer", speedVariance: 0.83f, radiusVariance: 3),
                    new Wander(6.57f)
                ),
                new EntityNotWithinTransition("Follow", "Cube Overseer", 10)
            ),
            new State("Follow",
                new Prioritize(
                    new Follow(4.9f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                    new Wander(6.57f)
                ),
                new EntityNotWithinTransition("Orbit", "Cube Defender", 10),
                new TimedTransition(5000, "Orbit")
            ),
            new Shoot(10, count: 2, shootAngle: 10, projectilePropsId: 1, predictive: 1, cooldownMS: 500,
                targeted: true),
            new Shoot(10, predictive: 1, cooldownMS: 1500, targeted: true)
        );
}
