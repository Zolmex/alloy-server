using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Candy Gnome")]
    public static State CandyGnome =>
        new(
            new LootDrop(
                new ItemLoot("Red Gumball", 0.15f, 0.01f),
                new ItemLoot("Purple Gumball", 0.15f, 0.01f),
                new ItemLoot("Blue Gumball", 0.15f, 0.01f),
                new ItemLoot("Green Gumball", 0.15f, 0.01f),
                new ItemLoot("Yellow Gumball", 0.15f, 0.01f)
            ),
            new State("Ini",
                new Wander(2.96f),
                new EntityWithinTransition("Main", radius: 14)
            ),
            new State("Main",
                new Follow(8.51f, 6, 17, cooldownMS: 0),
                new TimedTransition(1600, "Flee")
            ),
            new State("Flee",
                new EntityWithinTransition("RunAwayMed", radius: 11),
                new EntityWithinTransition("RunAwayMedFast", radius: 8),
                new EntityWithinTransition("RunAwayFast", radius: 5),
                new EntityWithinTransition("RunAwaySlow", radius: 16)
            ),
            new State("RunAwayFast",
                new StayAwayFrom(11.29f, 30, 30, cooldownMS: 0),
                new TimedTransition(1000, TransitionType.Random, "RunAwayMedFast", "RunAwayMed", "RunAwaySlow")
            ),
            new State("RunAwayMedFast",
                new StayAwayFrom(8.79f, 30, 30, cooldownMS: 0),
                new TimedTransition(1000, TransitionType.Random, "RunAwayMed", "RunAwaySlow")
            ),
            new State("RunAwayMed",
                new StayAwayFrom(6.85f, 30, 30, cooldownMS: 0),
                new TimedTransition(1000, TransitionType.Random, "RunAwayMedFast", "RunAwaySlow")
            ),
            new State("RunAwaySlow",
                new StayAwayFrom(5.18f, 30, 30, cooldownMS: 0),
                new TimedTransition(1000, TransitionType.Random, "RunAwayMedFast", "RunAwayMed")
            ),
            new DropPortalOnDeath("Candyland Portal", timeout: 120)
        );

    [CharacterBehavior("MegaRototo")]
    public static State MegaRototo =>
        new(
            new LootDrop(
                new ItemLoot("Wine Cellar Incantation", 0.02f, 0.01f),
                new ItemLoot("Candy-Coated Armor", 0.005f, 0.01f),
                new ItemLoot("Red Gumball", 0.15f, 0.01f),
                new ItemLoot("Purple Gumball", 0.15f, 0.01f),
                new ItemLoot("Blue Gumball", 0.15f, 0.01f),
                new ItemLoot("Green Gumball", 0.15f, 0.01f),
                new ItemLoot("Yellow Gumball", 0.15f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new Reproduce("Tiny Rototo", cooldownMs: 7000, maxDensity: 7, densityRadius: 12, cooldownOffsetMs: 7000),
            new State("Follow",
                new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1400),
                new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, cooldownMS: 1400, targeted: true),
                new Follow(3.24f, 5, 11, cooldownMS: 0),
                new TimedTransition(4300, TransitionType.Random, "FlameThrower", "StayBack")
            ),
            new State("StayBack",
                new Shoot(10, count: 3, shootAngle: 16, projectilePropsId: 1, predictive: 0.6f, cooldownMS: 1200,
                    targeted: true),
                new Shoot(10, count: 3, shootAngle: 16, predictive: 0.9f, cooldownMS: 600, targeted: true),
                new StayAwayFrom(3.51f, 10, 10, cooldownMS: 0),
                new TimedTransition(2400, "Follow")
            ),
            new State("FlameThrower",
                new State("FB1ORFB2",
                    new TimedTransition(0, TransitionType.Random, "FB1", "FB2")
                ),
                new State("FB1",
                    new Shoot(12, count: 2, shootAngle: 16, projectilePropsId: 2, cooldownMS: 400, targeted: true),
                    new Shoot(12, projectilePropsId: 3, cooldownMS: 200, targeted: true)
                ),
                new State("FB2",
                    new Shoot(12, count: 2, shootAngle: 16, projectilePropsId: 3, cooldownMS: 400, targeted: true),
                    new Shoot(12, projectilePropsId: 2, cooldownMS: 200, targeted: true)
                ),
                new TimedTransition(4000, "Follow")
            )
        );

    [CharacterBehavior("Spoiled Creampuff")]
    public static State SpoiledCreampuff =>
        new(
            new LootDrop(
                new ItemLoot("Wine Cellar Incantation", 0.02f, 0.01f),
                new ItemLoot("Candy-Coated Armor", 0.005f, 0.01f),
                new ItemLoot("Red Gumball", 0.15f, 0.01f),
                new ItemLoot("Purple Gumball", 0.15f, 0.01f),
                new ItemLoot("Blue Gumball", 0.15f, 0.01f),
                new ItemLoot("Green Gumball", 0.15f, 0.01f),
                new ItemLoot("Yellow Gumball", 0.15f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new Spawn("Big Creampuff", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
            new Reproduce("Big Creampuff", cooldownMs: 25000, maxDensity: 2, densityRadius: 24,
                cooldownOffsetMs: 25000),
            new Shoot(10, predictive: 1, cooldownMS: 1400, targeted: true),
            new Shoot(4.4f, count: 5, shootAngle: 12, projectilePropsId: 1, predictive: 0.6f, cooldownMS: 800,
                targeted: true),
            new Prioritize(
                new StayCloseToSpawn(8.23f, 13),
                new Charge(8.51f, 11, 4200),
                new StayAwayFrom(6.29f, 4, 4, cooldownMS: 0),
                new StayAwayFrom(3.51f, 7, 7, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Desire Troll")]
    public static State DesireTroll =>
        new(
            new LootDrop(
                new ItemLoot("Wine Cellar Incantation", 0.02f, 0.01f),
                new ItemLoot("Candy-Coated Armor", 0.005f, 0.01f),
                new ItemLoot("Red Gumball", 0.15f, 0.01f),
                new ItemLoot("Purple Gumball", 0.15f, 0.01f),
                new ItemLoot("Blue Gumball", 0.15f, 0.01f),
                new ItemLoot("Green Gumball", 0.15f, 0.01f),
                new ItemLoot("Yellow Gumball", 0.15f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new State("BaseAttack",
                new Shoot(10, count: 3, shootAngle: 15, predictive: 1, cooldownMS: 1400, targeted: true),
                new AOE(5, 200, 3000, 8),
                new Shoot(10, projectilePropsId: 1, predictive: 1, cooldownMS: 2000, targeted: true),
                new State("Choose",
                    new TimedTransition(3800, TransitionType.Random, "Run", "Attack")
                ),
                new State("Run",
                    new StayAwayFrom(6.85f, 10, 10, cooldownMS: 0),
                    new TimedTransition(1200, "Choose")
                ),
                new State("Attack",
                    new Charge(7.4f, 11, 1000),
                    new TimedTransition(1000, "Choose")
                ),
                new HpLessTransition(0.6f, "NextAttack")
            ),
            new State("NextAttack",
                new Shoot(10, count: 5, shootAngle: 10, projectilePropsId: 2, angleOffset: 0.4f, predictive: 0.5f,
                    cooldownMS: 2000, targeted: true),
                new Shoot(10, projectilePropsId: 1, predictive: 1, cooldownMS: 2000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, angleOffset: 1, predictive: 1, cooldownMS: 4000,
                    targeted: true),
                new AOE(5, 200, 3000, 8),
                new State("Choose2",
                    new TimedTransition(3800, TransitionType.Random, "Run2", "Attack2")
                ),
                new State("Run2",
                    new StayAwayFrom(9.06f, 10, 10, cooldownMS: 0),
                    new TimedTransition(1500, "Choose2"),
                    new EntityWithinTransition("Boom", radius: 3.5f)
                ),
                new State("Attack2",
                    new Charge(7.4f, 11, 1000),
                    new TimedTransition(1000, "Choose2"),
                    new EntityWithinTransition("Boom", radius: 3.5f)
                ),
                new State("Boom",
                    new Shoot(10, count: 20, shootAngle: 18, projectilePropsId: 3, cooldownMS: 2000, targeted: true),
                    new TimedTransition(200, "Choose2")
                )
            ),
            new Prioritize(
                new StayCloseToSpawn(9.06f, 15),
                new Follow(6.29f, 5, 11, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Wishing Troll")]
    public static State WishingTroll =>
        new(
            new State("BaseAttack",
                new Shoot(10, count: 3, shootAngle: 15, predictive: 1, cooldownMS: 1400, targeted: true),
                new AOE(5, 200, 3000, 8),
                new Shoot(10, predictive: 1, cooldownMS: 2000, targeted: true),
                new State("Choose",
                    new TimedTransition(3800, TransitionType.Random, "Run", "Attack")
                ),
                new State("Run",
                    new StayAwayFrom(6.85f, 10, 10, cooldownMS: 0),
                    new TimedTransition(1200, "Choose")
                ),
                new State("Attack",
                    new Charge(7.4f, 11, 1000),
                    new TimedTransition(1000, "Choose")
                ),
                new HpLessTransition(0.6f, "NextAttack")
            ),
            new State("NextAttack",
                new Shoot(10, count: 5, shootAngle: 10, angleOffset: 0.4f, predictive: 0.5f, cooldownMS: 2000,
                    targeted: true),
                new Shoot(10, predictive: 1, cooldownMS: 2000, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, angleOffset: 1, predictive: 1, cooldownMS: 4000,
                    targeted: true),
                new AOE(5, 200, 3000, 8),
                new State("Choose2",
                    new TimedTransition(3800, TransitionType.Random, "Run2", "Attack2")
                ),
                new State("Run2",
                    new StayAwayFrom(9.06f, 10, 10, cooldownMS: 0),
                    new TimedTransition(1500, "Choose2"),
                    new EntityWithinTransition("Boom", radius: 3.5f)
                ),
                new State("Attack2",
                    new Charge(7.4f, 11, 1000),
                    new TimedTransition(1000, "Choose2"),
                    new EntityWithinTransition("Boom", radius: 3.5f)
                ),
                new State("Boom",
                    new Shoot(10, count: 20, shootAngle: 18, cooldownMS: 2000, targeted: true),
                    new TimedTransition(200, "Choose2")
                )
            ),
            new Prioritize(
                new StayCloseToSpawn(9.06f, 15),
                new Follow(6.29f, 5, 11, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Swoll Fairy")]
    public static State SwollFairy =>
        new(
            new LootDrop(
                new ItemLoot("PaladinST0", 0.025f, 0.01f),
                new ItemLoot("PaladinST1", 0.025f, 0.01f),
                new ItemLoot("PaladinST2", 0.025f, 0.01f),
                new ItemLoot("PaladinST3", 0.025f, 0.01f),
                new ItemLoot("Wine Cellar Incantation", 0.02f, 0.01f),
                new ItemLoot("Candy-Coated Armor", 0.005f, 0.01f),
                new ItemLoot("Red Gumball", 0.15f, 0.01f),
                new ItemLoot("Purple Gumball", 0.15f, 0.01f),
                new ItemLoot("Blue Gumball", 0.15f, 0.01f),
                new ItemLoot("Green Gumball", 0.15f, 0.01f),
                new ItemLoot("Yellow Gumball", 0.15f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new Spawn("Fairy", cooldownMs: 10000, cooldownOffsetMs: 10000, maxSpawnsPerReset: 6),
            new StayCloseToSpawn(4.07f, 13),
            new Follow(2.4f, 5, 10, cooldownMS: 0),
            new State("Shoot",
                new Shoot(11, count: 2, shootAngle: 30, predictive: 1, cooldownMS: 600, targeted: true),
                new TimedTransition(3000, "Pause")
            ),
            new State("ShootB",
                new Shoot(11, count: 8, shootAngle: 45, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                new TimedTransition(3000, "Pause")
            ),
            new State("Pause",
                new TimedTransition(3000, TransitionType.Random, "Shoot", "ShootB")
            )
        );

    [CharacterBehavior("Unicorn")]
    public static State Unicorn =>
        new(
            new Prioritize(
                new Charge(8.51f, 11, 3800),
                new StayAwayFrom(5.18f, 6, 6, cooldownMS: 0)
            ),
            new State("Start",
                new State("Shoot",
                    new Shoot(10, predictive: 1, cooldownMS: 200, targeted: true),
                    new TimedTransition(850, "ShootPause")
                ),
                new State("ShootPause",
                    new Shoot(4.5f, count: 3, shootAngle: 10, projectilePropsId: 1, predictive: 0.4f,
                        coolDownOffset: 500, cooldownMS: 3000, targeted: true),
                    new Shoot(4.5f, count: 3, shootAngle: 10, projectilePropsId: 1, predictive: 0.4f,
                        coolDownOffset: 1000, cooldownMS: 3000, targeted: true),
                    new Shoot(4.5f, count: 3, shootAngle: 10, projectilePropsId: 1, predictive: 0.4f,
                        coolDownOffset: 1500, cooldownMS: 3000, targeted: true),
                    new TimedTransition(1200, "Shoot")
                )
            )
        );

    [CharacterBehavior("Gigacorn")]
    public static State Gigacorn =>
        new(
            new LootDrop(
                new ItemLoot("PaladinST0", 0.025f, 0.01f),
                new ItemLoot("Wine Cellar Incantation", 0.02f, 0.01f),
                new ItemLoot("Candy-Coated Armor", 0.005f, 0.01f),
                new ItemLoot("Red Gumball", 0.15f, 0.01f),
                new ItemLoot("Purple Gumball", 0.15f, 0.01f),
                new ItemLoot("Blue Gumball", 0.15f, 0.01f),
                new ItemLoot("Green Gumball", 0.15f, 0.01f),
                new ItemLoot("Yellow Gumball", 0.15f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new Prioritize(
                new StayCloseToSpawn(6.29f, 13),
                new Charge(8.51f, 11, 3800),
                new StayAwayFrom(5.18f, 6, 6, cooldownMS: 0)
            ),
            new State("Start",
                new State("Shoot",
                    new Shoot(10, predictive: 1, cooldownMS: 200, targeted: true),
                    new TimedTransition(2850, "ShootPause")
                ),
                new State("ShootPause",
                    new Shoot(4.5f, count: 3, shootAngle: 10, projectilePropsId: 1, predictive: 0.4f,
                        coolDownOffset: 500, cooldownMS: 3000, targeted: true),
                    new Shoot(4.5f, count: 3, shootAngle: 10, projectilePropsId: 1, predictive: 0.4f,
                        coolDownOffset: 1000, cooldownMS: 3000, targeted: true),
                    new Shoot(4.5f, count: 3, shootAngle: 10, projectilePropsId: 1, predictive: 0.4f,
                        coolDownOffset: 1500, cooldownMS: 3000, targeted: true),
                    new TimedTransition(5700, "Shoot")
                )
            )
        );

    [CharacterBehavior("Candyland Boss Spawner")]
    public static State CandylandBossSpawner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("Ini",
                new EntityNotWithinTransition("Ini2", radius: 16)
            ),
            new State("Ini2",
                new TimedTransition(0, TransitionType.Random, "Creampuff", "Unicorn", "Troll", "Rototo", "Fairy",
                    "Gumball Machine")
            ),
            new State("Ini3",
                new EntitiesNotWithinTransition(16, "Ini", "Spoiled Creampuff", "Gigacorn", "Desire Troll",
                    "MegaRototo", "Swoll Fairy", "Gumball Machine")
            ),
            new State("Creampuff",
                new Spawn("Spoiled Creampuff", maxSpawnsPerReset: 1),
                new TimedTransition(3000, "Ini3")
            ),
            new State("Unicorn",
                new Spawn("Gigacorn", maxSpawnsPerReset: 1),
                new TimedTransition(3000, "Ini3")
            ),
            new State("Troll",
                new Spawn("Desire Troll", maxSpawnsPerReset: 1),
                new TimedTransition(3000, "Ini3")
            ),
            new State("Rototo",
                new Spawn("MegaRototo", maxSpawnsPerReset: 1),
                new TimedTransition(3000, "Ini3")
            ),
            new State("Fairy",
                new Spawn("Swoll Fairy", maxSpawnsPerReset: 1),
                new TimedTransition(3000, "Ini3")
            ),
            new State("Gumball Machine",
                new Spawn("Gumball Machine", maxSpawnsPerReset: 1),
                new TimedTransition(3000, "Ini3")
            )
        );

    [CharacterBehavior("Fairy")]
    public static State Fairy =>
        new(
            new Prioritize(
                new StayCloseToSpawn(6.29f, 13),
                new Protect(7.4f, "Beefy Fairy", acquireRange: 15, protectionRange: 8, reprotectRange: 6),
                new Orbit(7.4f, 4, 7, speedVariance: 0.67f, radiusVariance: 0.12f),
                new Wander(4.07f)
            ),
            new Shoot(10, count: 2, shootAngle: 30, predictive: 1, cooldownMS: 2000, targeted: true),
            new Shoot(10, predictive: 1, coolDownOffset: 1000, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Beefy Fairy")]
    public static State BeefyFairy =>
        new(
            new Prioritize(
                new StayCloseToSpawn(6.29f, 13),
                new Protect(7.4f, "Beefy Fairy", acquireRange: 15, protectionRange: 8, reprotectRange: 6),
                new Orbit(7.4f, 4, 7, speedVariance: 0.67f, radiusVariance: 0.12f),
                new Wander(4.07f)
            ),
            new Shoot(10, count: 2, shootAngle: 30, predictive: 1, cooldownMS: 2000, targeted: true),
            new Shoot(10, predictive: 1, coolDownOffset: 1000, cooldownMS: 2000, targeted: true)
        );

    [CharacterBehavior("Big Creampuff")]
    public static State BigCreampuff =>
        new(
            new Spawn("Small Creampuff", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4),
            new Shoot(10, predictive: 1, cooldownMS: 1400, targeted: true),
            new Shoot(4.4f, count: 5, shootAngle: 12, projectilePropsId: 1, predictive: 0.6f, cooldownMS: 800,
                targeted: true),
            new Prioritize(
                new StayCloseToSpawn(8.23f, 13),
                new Charge(8.51f, 11, 4200),
                new StayAwayFrom(6.29f, 4, 4, cooldownMS: 0),
                new StayAwayFrom(3.51f, 7, 7, cooldownMS: 0),
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Small Creampuff")]
    public static State SmallCreampuff =>
        new(
            new Shoot(5, count: 3, shootAngle: 12, projectilePropsId: 1, predictive: 0.6f, cooldownMS: 1000,
                targeted: true),
            new Prioritize(
                new StayCloseToSpawn(7.96f, 13),
                new Charge(7.96f, 13, 2500),
                new Protect(5.18f, "Big Creampuff", acquireRange: 15, protectionRange: 7, reprotectRange: 6),
                new Wander(4.07f)
            )
        );

    [CharacterBehavior("Hard Candy")]
    public static State HardCandy =>
        new(
            new Shoot(5, count: 3, shootAngle: 12, predictive: 0.6f, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new StayCloseToSpawn(7.96f, 13),
                new Charge(7.96f, 13, 2500),
                new Protect(5.18f, "Big Creampuff", acquireRange: 15, protectionRange: 7, reprotectRange: 6),
                new Wander(4.07f)
            )
        );

    [CharacterBehavior("Tiny Rototo")]
    public static State TinyRototo =>
        new(
            new Prioritize(
                new Orbit(7.4f, 4, 10, target: "MegaRototo", speedVariance: 0.67f, radiusVariance: 0.12f),
                new Protect(5.18f, "Rototo", acquireRange: 15, protectionRange: 7, reprotectRange: 6)
            ),
            new State("Main",
                new State("Unaware",
                    new Prioritize(
                        new Orbit(2.96f, 2.6f, 8, target: "Rototo", speedVariance: 1.11f, radiusVariance: 0.2f,
                            orbitClockwise: true),
                        new Wander(2.68f)
                    ),
                    new EntityWithinTransition("Attack", radius: 3.4f),
                    new HpLessTransition(0.999f, "Attack")
                ),
                new State("Attack",
                    new Shoot(10, count: 4, shootAngle: 90, projectilePropsId: 1, cooldownMS: 1400),
                    new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 1400, targeted: true),
                    new Prioritize(
                        new Follow(5.18f, 3, 8, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 2000),
                        new Charge(8.23f, 11, 1000),
                        new Wander(2.68f)
                    )
                )
            )
        );

    [CharacterBehavior("Butterfly")]
    public static State Butterfly =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new StayCloseToSpawn(2.4f, 6),
            new State("Moving",
                new Wander(2.13f),
                new EntityWithinTransition("Follow", radius: 6)
            ),
            new State("Follow",
                new Prioritize(
                    new StayAwayFrom(2.02f, 1.2f, 1.2f, cooldownMS: 0),
                    new Orbit(1.85f, 1.6f, 3, speedVariance: 0.11f, radiusVariance: 0.02f),
                    new Follow(1.85f, 3, 7, cooldownMS: 0),
                    new Wander(1.85f)
                ),
                new EntityNotWithinTransition("Moving", radius: 4)
            )
        );

    [CharacterBehavior("Gumball Machine")]
    public static State GumballMachine =>
        new(
            new LootDrop(
                new ItemLoot("Rock Candy", 0.15f),
                new ItemLoot("Red Gumball", 0.15f),
                new ItemLoot("Purple Gumball", 0.15f),
                new ItemLoot("Blue Gumball", 0.15f),
                new ItemLoot("Green Gumball", 0.15f),
                new ItemLoot("Yellow Gumball", 0.15f)
            )
        );
}
