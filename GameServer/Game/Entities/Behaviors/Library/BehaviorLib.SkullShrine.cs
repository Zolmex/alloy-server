using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Skull Shrine")]
    public static State SkullShrine =>
        new(
            new LootDrop(
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f),
                new ItemLoot("Orb of Conflict", 0.001f, 0.01f)
            ),
            new ScaleHP(35),
            new Shoot(30, count: 13, shootAngle: 10, predictive: 1, cooldownMS: 600, targeted: true),
            new Reproduce("Red Flaming Skull", cooldownMs: 300, maxDensity: 20, densityRadius: 40,
                cooldownOffsetMs: 300),
            new Reproduce("Blue Flaming Skull", cooldownMs: 300, maxDensity: 20, densityRadius: 40,
                cooldownOffsetMs: 300)
        );

    [CharacterBehavior("Red Flaming Skull")]
    public static State RedFlamingSkull =>
        new(
            new State("Orbit Skull Shrine",
                new Prioritize(
                    new Orbit(4, 10, 40, target: "Skull Shrine", speedVariance: 0.6f, radiusVariance: 10),
                    new Protect(6.29f, "Skull Shrine", acquireRange: 30, protectionRange: 15, reprotectRange: 15),
                    new Wander(2.96f)
                ),
                new EntityNotWithinTransition("Wander", "Skull Shrine", 40)
            ),
            new State("Wander",
                new Wander(2.4f)
            ),
            new Shoot(12, count: 2, shootAngle: 10, cooldownMS: 750, targeted: true)
        );

    [CharacterBehavior("Blue Flaming Skull")]
    public static State BlueFlamingSkull =>
        new(
            new State("Orbit Skull Shrine",
                new Orbit(4, 10, 40, target: "Skull Shrine", speedVariance: 0.6f, radiusVariance: 10),
                new EntityNotWithinTransition("Wander", "Skull Shrine", 40)
            ),
            new State("Wander",
                new Wander(3.51f)
            ),
            new Shoot(12, count: 2, shootAngle: 10, cooldownMS: 750, targeted: true)
        );
}
