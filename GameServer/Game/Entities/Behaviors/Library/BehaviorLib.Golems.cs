using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Metal Golem")]
    public static State MetalGolem =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Weapon, 0.02f),
                new ItemLoot("Health Potion", 0.03f)
            ),
            new State("Idle",
                new EntityWithinTransition("Awake", radius: 11)
            ),
            new State("Awake",
                new Shoot(8, cooldownMS: 1000, targeted: true),
                new State("First Satellites",
                    new Spawn("Red Satellite", maxSpawnsPerReset: 1),
                    new Spawn("Gray Satellite 1", maxSpawnsPerReset: 1),
                    new TimedTransition(300, "Next Satellite")
                ),
                new State("Next Satellite",
                    new Spawn("Gray Satellite 3", maxSpawnsPerReset: 1),
                    new TimedTransition(200, "Follow")
                ),
                new State("Follow",
                    new Prioritize(
                        new StayAbove(8.51f, 65),
                        new Follow(8.51f, 3, cooldownMS: 0),
                        new Wander(2.96f)
                    ),
                    new TimedTransition(2000, "Wander 1")
                ),
                new State("Wander 1",
                    new Prioritize(
                        new StayAbove(9.34f, 65),
                        new Wander(3.79f)
                    ),
                    new TimedTransition(4000, "Circle")
                ),
                new State("Circle",
                    new Prioritize(
                        new StayAbove(7.4f, 65),
                        new Orbit(7.4f, 5.4f, 11)
                    ),
                    new TimedTransition(4000, "Wander 2")
                ),
                new State("Wander 2",
                    new Prioritize(
                        new StayAbove(3.79f, 65),
                        new Wander(3.79f)
                    ),
                    new TimedTransition(3000, "Back And Forth")
                ),
                new State("Back And Forth",
                    new Prioritize(
                        new StayAbove(3.79f, 65),
                        new BackAndForth(5.18f)
                    ),
                    new TimedTransition(3000, "First Satellites")
                )
            )
        );

    [CharacterBehavior("Clockwork Golem")]
    public static State ClockworkGolem =>
        new(
            new LootDrop(
                new TierLoot(6, ItemType.Armor, 0.015f),
                new ItemLoot("Health Potion", 0.03f)
            ),
            new State("Idle",
                new EntityWithinTransition("Awake", radius: 11)
            ),
            new State("Awake",
                new Spawn("Blue Satellite", maxSpawnsPerReset: 1),
                new Spawn("Gray Satellite 2", maxSpawnsPerReset: 1),
                new Shoot(10, cooldownMS: 1500, targeted: true),
                new Prioritize(
                    new StayAbove(8.51f, 65),
                    new Follow(6.29f, 3, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 3000),
                    new Wander(2.96f)
                ),
                new TimedTransition(12000, "Idle")
            )
        );

    [CharacterBehavior("Earth Golem")]
    public static State EarthGolem =>
        new(
            new LootDrop(
                new TierLoot(2, ItemType.Ring, 0.02f),
                new ItemLoot("Health Potion", 0.03f)
            ),
            new State("Idle",
                new EntityWithinTransition("Awake", radius: 11)
            ),
            new State("Awake",
                new Shoot(8, count: 2, shootAngle: 12, cooldownMS: 600, targeted: true),
                new State("First Satellites",
                    new Spawn("Green Satellite", maxSpawnsPerReset: 1),
                    new Spawn("Gray Satellite 3", maxSpawnsPerReset: 1),
                    new TimedTransition(300, "Next Satellite")
                ),
                new State("Next Satellite",
                    new Spawn("Gray Satellite 3", maxSpawnsPerReset: 1),
                    new TimedTransition(200, "Follow")
                ),
                new State("Follow",
                    new Prioritize(
                        new StayAbove(8.51f, 65),
                        new Follow(8.51f, 3, cooldownMS: 0),
                        new Wander(2.96f)
                    ),
                    new TimedTransition(2000, "Wander 1")
                ),
                new State("Wander 1",
                    new Prioritize(
                        new StayAbove(9.34f, 65),
                        new Wander(3.79f)
                    ),
                    new TimedTransition(4000, "Circle")
                ),
                new State("Circle",
                    new Prioritize(
                        new StayAbove(7.4f, 65),
                        new Orbit(7.4f, 5.4f, 11)
                    ),
                    new TimedTransition(4000, "Wander 2")
                ),
                new State("Wander 2",
                    new Prioritize(
                        new StayAbove(3.79f, 65),
                        new Wander(3.79f)
                    ),
                    new TimedTransition(3000, "Back And Forth")
                ),
                new State("Back And Forth",
                    new Prioritize(
                        new StayAbove(3.79f, 65),
                        new BackAndForth(5.18f)
                    ),
                    new TimedTransition(3000, "First Satellites")
                )
            )
        );

    [CharacterBehavior("Paper Golem")]
    public static State PaperGolem =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Weapon, 0.02f),
                new ItemLoot("Health Potion", 0.03f)
            ),
            new State("Idle",
                new EntityWithinTransition("Awake", radius: 11)
            ),
            new State("Awake",
                new Spawn("Blue Satellite", maxSpawnsPerReset: 1),
                new Spawn("Gray Satellite 1", maxSpawnsPerReset: 1),
                new Shoot(10, predictive: 0.5f, cooldownMS: 700, targeted: true),
                new Prioritize(
                    new StayAbove(8.51f, 65),
                    new Follow(6.29f, 3, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 3000),
                    new Wander(2.96f)
                ),
                new TimedTransition(12000, "Idle")
            )
        );

    [CharacterBehavior("Fire Golem")]
    public static State FireGolem =>
        new(
            new LootDrop(
                new TierLoot(6, ItemType.Armor, 0.015f),
                new ItemLoot("Health Potion", 0.03f)
            ),
            new State("Idle",
                new EntityWithinTransition("Awake", radius: 11)
            ),
            new State("Awake",
                new Spawn("Red Satellite", maxSpawnsPerReset: 1),
                new Spawn("Gray Satellite 1", maxSpawnsPerReset: 1),
                new Prioritize(
                    new StayAbove(8.51f, 65),
                    new Follow(6.29f, 3, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 3000),
                    new Wander(2.96f)
                ),
                new TimedTransition(12000, "Idle"),
                new State("Slow Shots",
                    new Shoot(10, predictive: 0.5f, coolDownOffset: 600, cooldownMS: 300, targeted: true),
                    new TimedTransition(5000, "Mega Shots")
                ),
                new State("Mega Shots",
                    new Flash(0xFFFFFF, 0.2, 5),
                    new Shoot(10, projectilePropsId: 1, predictive: 0.2f, coolDownOffset: 1000, cooldownMS: 100,
                        targeted: true),
                    new TimedTransition(1200, "Slow Shots")
                )
            )
        );

    [CharacterBehavior("Darkness Golem")]
    public static State DarknessGolem =>
        new(
            new LootDrop(
                new TierLoot(2, ItemType.Ring, 0.02f),
                new ItemLoot("Magic Potion", 0.03f)
            ),
            new State("Idle",
                new EntityWithinTransition("Awake", radius: 11)
            ),
            new State("Awake",
                new State("First Satellites",
                    new Spawn("Green Satellite", maxSpawnsPerReset: 1),
                    new Spawn("Gray Satellite 2", maxSpawnsPerReset: 1),
                    new TimedTransition(200, "Next Satellite")
                ),
                new State("Next Satellite",
                    new Spawn("Gray Satellite 2", maxSpawnsPerReset: 1),
                    new TimedTransition(200, "Follow")
                ),
                new State("Follow",
                    new Shoot(6, cooldownMS: 200, targeted: true),
                    new Prioritize(
                        new StayAbove(7.4f, 65),
                        new Follow(7.4f, 1, cooldownMS: 0),
                        new Wander(3.51f)
                    ),
                    new TimedTransition(3000, "Wander 1")
                ),
                new State("Wander 1",
                    new Shoot(6, cooldownMS: 200, targeted: true),
                    new Prioritize(
                        new StayAbove(4.35f, 65),
                        new Wander(4.35f)
                    ),
                    new TimedTransition(3800, "Back Up")
                ),
                new State("Back Up",
                    new Flash(0xFFFFFF, 0.2, 25),
                    new Shoot(9, projectilePropsId: 1, coolDownOffset: 1000, cooldownMS: 1400, targeted: true),
                    new Prioritize(
                        new StayAbove(2.96f, 65),
                        new StayAwayFrom(2.96f, 4, 4, cooldownMS: 0),
                        new Wander(2.96f)
                    ),
                    new TimedTransition(5400, "Wander 2")
                ),
                new State("Wander 2",
                    new Shoot(6, cooldownMS: 200, targeted: true),
                    new Prioritize(
                        new StayAbove(4.35f, 65),
                        new Wander(4.35f)
                    ),
                    new TimedTransition(3800, "First Satellites")
                )
            )
        );

    [CharacterBehavior("Red Satellite")]
    public static State RedSatellite =>
        new(
            new Prioritize(
                new Orbit(10.18f, 2, 15, "Fire Golem"),
                new Orbit(10.18f, 2, 15, "Metal Golem")
            ),
            new Decay(16000)
        );

    [CharacterBehavior("Green Satellite")]
    public static State GreenSatellite =>
        new(
            new Prioritize(
                new Orbit(6.85f, 2, 15, "Darkness Golem"),
                new Orbit(6.85f, 2, 15, "Earth Golem")
            ),
            new Decay(16000)
        );

    [CharacterBehavior("Blue Satellite")]
    public static State BlueSatellite =>
        new(
            new Prioritize(
                new Orbit(6.85f, 2, 15, "Clockwork Golem"),
                new Orbit(6.85f, 2, 15, "Paper Golem")
            ),
            new Decay(16000)
        );

    [CharacterBehavior("Gray Satellite 1")]
    public static State GraySatellite1 =>
        new(
            new Shoot(6, count: 3, shootAngle: 34, predictive: 0.3f, cooldownMS: 850, targeted: true),
            new Prioritize(
                new Orbit(12.95f, 0.75f, 15, "Red Satellite"),
                new Orbit(12.95f, 0.75f, 15, "Blue Satellite")
            ),
            new Decay(16000)
        );

    [CharacterBehavior("Gray Satellite 2")]
    public static State GraySatellite2 =>
        new(
            new Shoot(7, predictive: 0.3f, cooldownMS: 600, targeted: true),
            new Prioritize(
                new Orbit(12.95f, 0.75f, 15, "Green Satellite"),
                new Orbit(12.95f, 0.75f, 15, "Blue Satellite")
            ),
            new Decay(16000)
        );

    [CharacterBehavior("Gray Satellite 3")]
    public static State GraySatellite3 =>
        new(
            new Shoot(7, count: 5, shootAngle: 72, coolDownOffset: 600, cooldownMS: 3200, targeted: true),
            new Shoot(7, count: 4, shootAngle: 90, coolDownOffset: 1400, cooldownMS: 3200, targeted: true),
            new Shoot(7, count: 5, shootAngle: 72, coolDownOffset: 2200, cooldownMS: 3200, targeted: true),
            new Shoot(7, count: 4, shootAngle: 90, coolDownOffset: 3000, cooldownMS: 3200, targeted: true),
            new Prioritize(
                new Orbit(12.95f, 0.75f, 15, "Red Satellite"),
                new Orbit(12.95f, 0.75f, 15, "Green Satellite")
            ),
            new Decay(16000)
        );
}
