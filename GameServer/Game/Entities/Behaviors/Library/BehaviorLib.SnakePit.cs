using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Stheno the Snake Queen")]
    public static State SthenoTheSnakeQueen =>
        new(
            new LootDrop(
                new ItemLoot("Potion of Speed", 1, 0.01f),
                new ItemLoot("Potion of Speed", 1, 0.01f),
                new ItemLoot("Snake Pit Key", 0.1f, 0.01f),
                new ItemLoot("Wand of the Bulwark", 0.0013f, 0.01f),
                new ItemLoot("Snake Skin Armor", 0.1f, 0.01f),
                new ItemLoot("Snake Skin Shield", 0.1f, 0.01f),
                new ItemLoot("Snake Eye Ring", 0.1f, 0.01f),
                new TierLoot(10, ItemType.Weapon, 0.07f, 0.01f),
                new TierLoot(9, ItemType.Armor, 0.2f, 0.01f),
                new TierLoot(4, ItemType.Ability, 0.2f, 0.01f),
                new TierLoot(11, ItemType.Armor, 0.07f, 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new ScaleHP(20),
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("Silver Blasts", radius: 20)
            ),
            new State("Silver Blasts",
                new Shoot(15, count: 2, shootAngle: 10, angleOffset: 45, cooldownMS: 1000, targeted: true),
                new Shoot(15, angleOffset: 135, cooldownMS: 1000, targeted: true),
                new Shoot(15, angleOffset: 225, cooldownMS: 1000, targeted: true),
                new Shoot(15, count: 2, shootAngle: 10, angleOffset: 315, cooldownMS: 1000, targeted: true),
                new TimedTransition(8000, "Swarm"),
                new State("Blasts Guarded",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(2000, "Blasts Exposed")
                ),
                new State("Blasts Exposed",
                    new TimedTransition(1000, "Blasts Guarded")
                )
            ),
            new State("Swarm",
                new Prioritize(
                    new StayCloseToSpawn(2.96f, 2),
                    new Wander(2.96f)
                ),
                new Reproduce("Stheno Swarm", cooldownMs: 750, maxDensity: 8, densityRadius: 2.5f),
                new Shoot(15, cooldownMS: 1000, targeted: true),
                new Shoot(15, angleOffset: 90, cooldownMS: 1000, targeted: true),
                new Shoot(15, angleOffset: 270, cooldownMS: 1000, targeted: true),
                new TimedTransition(16000, "Dismiss Swarm"),
                new State("Swarm Guarded",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(2000, "Swarm Exposed")
                ),
                new State("Swarm Exposed",
                    new TimedTransition(1000, "Swarm Guarded")
                )
            ),
            new State("Dismiss Swarm",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Order(100, "Stheno Swarm", "Despawn"),
                new TimedTransition(1000, "Blind Ring")
            ),
            new State("Blind Ring",
                new ReturnToSpawn(2.4f),
                new Shoot(15, count: 6, shootAngle: 60, projectilePropsId: 1, cooldownMS: 500, targeted: true),
                new AOE(2.5f, 100, 500, 10),
                new TimedTransition(6000, "Silver Blasts"),
                new State("Ring Exposed",
                    new TimedTransition(1500, "Ring Guarded")
                ),
                new State("Ring Guarded",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(1500, "Ring Exposed")
                )
            )
        );

    [CharacterBehavior("Stheno Swarm")]
    public static State SthenoSwarm =>
        new(
            new State("Protect",
                new Prioritize(
                    new Protect(2.4f, "Stheno the Snake Queen"),
                    new Wander(2.4f)
                ),
                new Shoot(10, cooldownMS: 750, targeted: true)
            ),
            new State("Despawn",
                new Suicide()
            )
        );

    [CharacterBehavior("Stheno Pet")]
    public static State SthenoPet =>
        new(
            new Prioritize(
                new Orbit(11.84f, 10, 50, "Stheno the Snake Queen"),
                new Wander(4.07f)
            ),
            new Shoot(25, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Pit Snake")]
    public static State PitSnake =>
        new(
            new Prioritize(
                new StayCloseToSpawn(6.29f),
                new Wander(2.4f)
            ),
            new Shoot(20, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Pit Viper")]
    public static State PitViper =>
        new(
            new Prioritize(
                new StayCloseToSpawn(6.29f),
                new Wander(2.4f)
            ),
            new Shoot(20, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Yellow Python")]
    public static State YellowPython =>
        new(
            new LootDrop(
                new ItemLoot("Snake Oil", 0.1f),
                new ItemLoot("Ring of Speed", 0.1f),
                new ItemLoot("Ring of Vitality", 0.1f)
            ),
            new Prioritize(
                new StayCloseToSpawn(6.29f),
                new Follow(6.29f, 1, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(20, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Brown Python")]
    public static State BrownPython =>
        new(
            new LootDrop(
                new ItemLoot("Snake Oil", 0.1f),
                new ItemLoot("Leather Armor", 0.1f),
                new ItemLoot("Ring of Wisdom", 0.1f)
            ),
            new Prioritize(
                new StayCloseToSpawn(6.29f),
                new Wander(2.4f)
            ),
            new Shoot(20, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Fire Python")]
    public static State FirePython =>
        new(
            new LootDrop(
                new ItemLoot("Snake Oil", 0.1f),
                new ItemLoot("Fire Bow", 0.1f),
                new ItemLoot("Fire Nova Spell", 0.1f)
            ),
            new Prioritize(
                new Follow(6.29f, 1, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(15, count: 3, shootAngle: 5, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Greater Pit Snake")]
    public static State GreaterPitSnake =>
        new(
            new LootDrop(
                new ItemLoot("Snake Oil", 0.1f),
                new ItemLoot("Glass Sword", 0.1f),
                new ItemLoot("Avenger Staff", 0.1f),
                new ItemLoot("Wand of Dark Magic", 0.1f)
            ),
            new Prioritize(
                new Follow(6.29f, 5, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(15, count: 3, shootAngle: 5, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Greater Pit Viper")]
    public static State GreaterPitViper =>
        new(
            new LootDrop(
                new ItemLoot("Snake Oil", 0.1f),
                new ItemLoot("Ring of Greater Attack", 0.1f, 0.1f),
                new ItemLoot("Ring of Greater Health", 0.1f, 0.1f)
            ),
            new Prioritize(
                new Follow(6.29f, 5, 10, cooldownMS: 0),
                new Wander(2.4f)
            ),
            new Shoot(15, cooldownMS: 300, targeted: true)
        );

    [CharacterBehavior("Snakepit Guard")]
    public static State SnakepitGuard =>
        new(
            new LootDrop(
                new ItemLoot("Potion of Speed", 1, 0.01f),
                new ItemLoot("Wand of the Bulwark", 0.005f, 0.03f),
                new ItemLoot("Snake Skin Armor", 0.1f, 0.03f),
                new ItemLoot("Snake Skin Shield", 0.1f, 0.03f),
                new ItemLoot("Snake Eye Ring", 0.1f, 0.03f),
                new ItemLoot("Wine Cellar Incantation", 0.05f, 0.03f),
                new TierLoot(9, ItemType.Weapon, 0.2f, 0.03f),
                new TierLoot(10, ItemType.Weapon, 0.1f, 0.03f),
                new TierLoot(8, ItemType.Armor, 0.3f, 0.03f),
                new TierLoot(9, ItemType.Armor, 0.2f, 0.03f),
                new TierLoot(10, ItemType.Armor, 0.1f, 0.03f)
            ),
            new ChangeSize(100, 100),
            new Shoot(25, count: 3, shootAngle: 25, cooldownMS: 1000, targeted: true),
            new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
            new State("Phase 1",
                new Prioritize(
                    new StayCloseToSpawn(1.85f, 4),
                    new Wander(1.85f)
                ),
                new HpLessTransition(0.6f, "Phase 2")
            ),
            new State("Phase 2",
                new Prioritize(
                    new Follow(1.85f, 3, 10, cooldownMS: 0),
                    new Wander(1.85f)
                ),
                new Shoot(15, count: 3, shootAngle: 120, projectilePropsId: 2, cooldownMS: 2000, targeted: true)
            )
        );

    [CharacterBehavior("Snakepit Dart Thrower")]
    public static State SnakepitDartThrower =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("Idle"),
            new State("Protect the Guard",
                new EntityNotWithinTransition("Idle", "Snakepit Guard", 40)
            )
        );

    [CharacterBehavior("Snakepit Button")]
    public static State SnakepitButton =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("Idle",
                new EntityWithinTransition("Order", radius: 0.5f)
            ),
            new State("Order",
                new Order(15, "Snakepit Guard Spawner", "Spawn the Guard", repeat: true),
                new SetAltTexture(1),
                new TimedTransition(100, "I am out")
            ),
            new State("I am out")
        );

    [CharacterBehavior("Snakepit Guard Spawner")]
    public static State SnakepitGuardSpawner =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
            new State("Idle"),
            new State("Spawn the Guard",
                new Order(15, "Snakepit Dart Thrower", "Protect the Guard", repeat: true),
                new Spawn("Snakepit Guard", maxSpawnsPerReset: 1),
                new TimedTransition(100, "Idle")
            )
        );

    [CharacterBehavior("Snake Grate")]
    public static State SnakeGrate =>
        new(
            new State("Idle",
                new EntityNotWithinTransition("Spawn Pit Snake", "Pit Snake", 5),
                new EntityNotWithinTransition("Spawn Pit Viper", "Pit Viper", 5)
            ),
            new State("Spawn Pit Snake",
                new Spawn("Pit Snake", maxSpawnsPerReset: 1),
                new TimedTransition(2000, "Idle")
            ),
            new State("Spawn Pit Viper",
                new Spawn("Pit Viper", maxSpawnsPerReset: 1),
                new TimedTransition(2000, "Idle")
            )
        );
}
