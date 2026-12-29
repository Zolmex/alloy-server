using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("md Janus the Doorwarden")]
    public static State MdJanusTheDoorwarden =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Potion of Attack", 1, 0.005f),
                new ItemLoot("Potion of Defense", 1, 0.005f)
            ),
            new ScaleHP(20),
            new OrderOnDeath(40, "md LightKey", "Gone"),
            new OrderOnDeath(40, "md DarkKey", "Gone"),
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(2),
                new EntityWithinTransition("Waking Up", radius: 8)
            ),
            new State("Waking Up",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new SetAltTexture(2, 8, 700),
                new Flash(0xFF0000, 1, 4),
                new Taunt(
                    "You bare witness to Janus, Doorwarden of Oryx. You will soon " +
                    "regret your decisions, your soul sealed away -- forever"),
                new TimedTransition(5000, "Fight")
            ),
            new State("Fight",
                new SetAltTexture(0),
                new HpLessTransition(0.27f, "Rage"),
                new State("Keys",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new Taunt("Keys, protect your master"),
                    new TossObject("md LightKey", 8, 0, cooldownMS: 99999),
                    new TossObject("md DarkKey", 11, 45, cooldownMS: 99999),
                    new TossObject("md LightKey", 8, 90, cooldownMS: 99999),
                    new TossObject("md DarkKey", 11, 135, cooldownMS: 99999),
                    new TossObject("md LightKey", 8, 180, cooldownMS: 99999),
                    new TossObject("md DarkKey", 11, 225, cooldownMS: 99999),
                    new TossObject("md LightKey", 8, 270, cooldownMS: 99999),
                    new TossObject("md DarkKey", 11, 315, cooldownMS: 99999),
                    new TimedTransition(3000, "Locked")
                ),
                new State("Locked",
                    new EntitiesNotWithinTransition(40, "Unlocked", "md LightKey", "md DarkKey"),
                    new State("Rings",
                        new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                        new Order(40, "md LightKey", "Return"),
                        new Order(40, "md DarkKey", "Return"),
                        new Shoot(20, count: 10, shootAngle: 36, cooldownMS: 550),
                        new TimedTransition(10000, "Healing")
                    ),
                    new State("Healing", // The only time to hit him before the keys are gone
                        new Order(40, "md LightKey", "Approach"),
                        new Order(40, "md DarkKey", "Approach"),
                        new TimedTransition(11000, "Rings")
                    )
                ),
                new State("Unlocked",
                    new Taunt(
                        "Laughable attempt. I will erase you from this world.||" +
                        "I shall never open to the likes of you!||" +
                        "You think disabling the keys will stop me!?"),
                    new TimedTransition(1000, "Warn Up And Down")
                ),
                new State("Warn Up And Down",
                    new Taunt("Up and Down!"),
                    new TimedTransition(4000, "Up And Down"),
                    new State("Up And Down North",
                        new GroundTransform("Red Open", 9, direction: 270),
                        new TimedTransition(1000, "Up And Down South")
                    ),
                    new State("Up And Down South",
                        new GroundTransform("Red Open", 9, direction: 90),
                        new TimedTransition(1000, "Up And Down North")
                    )
                ),
                new State("Up And Down",
                    new Shoot(20, count: 8, shootAngle: 10, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 300),
                    new Shoot(20, count: 8, shootAngle: 10, projectilePropsId: 1, fixedAngle: 55, cooldownMS: 300),
                    new TimedTransition(4000, "Warn Left And Right")
                ),
                new State("Warn Left And Right",
                    new Taunt("Left and Right!"),
                    new TimedTransition(4000, "Left And Right"),
                    new State("Left And Right East",
                        new GroundTransform("Red Open", 8, direction: 0),
                        new TimedTransition(1000, "Left And Right West")
                    ),
                    new State("Left And Right West",
                        new GroundTransform("Red Open", 8, direction: 180),
                        new TimedTransition(1000, "Left And Right East")
                    )
                ),
                new State("Left And Right",
                    new Shoot(20, count: 8, shootAngle: 10, projectilePropsId: 1, fixedAngle: -35, cooldownMS: 300),
                    new Shoot(20, count: 8, shootAngle: 10, projectilePropsId: 1, fixedAngle: 145, cooldownMS: 300),
                    new TimedTransition(4000, "Warn Up And Down Again")
                ),
                new State("Warn Up And Down Again",
                    new Taunt("Quick! Up and Down!"),
                    new TimedTransition(4000, "Up And Down Again"),
                    new State("Up And Down Again North",
                        new GroundTransform("Red Open", 9, direction: 270),
                        new TimedTransition(1000, "Up And Down Again South")
                    ),
                    new State("Up And Down Again South",
                        new GroundTransform("Red Open", 9, direction: 90),
                        new TimedTransition(1000, "Up And Down Again North")
                    )
                ),
                new State("Up And Down Again",
                    new Shoot(20, count: 8, shootAngle: 10, projectilePropsId: 1, fixedAngle: 235, cooldownMS: 300),
                    new Shoot(20, count: 8, shootAngle: 10, projectilePropsId: 1, fixedAngle: 55, cooldownMS: 300),
                    new TimedTransition(4000, "Keys")
                )
            ),
            new State("Rage",
                new HpLessTransition(0.1f, "Dying"),
                new Taunt(
                    "I AM THE DOORWARDEN! YOU SHALL NOT ENTER!||" +
                    "Sorcery! Brutality! I will not falter!||" +
                    "I cast you off, fools! Do not come near."),
                new Prioritize(
                    new StayCloseToSpawn(6.29f),
                    new Wander(2.96f)
                ),
                new Shoot(20, count: 10, shootAngle: 36, cooldownMS: 550),
                new Spawn("md LightKey", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Spawn("md DarkKey", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Reproduce("md LightKey", cooldownMs: 6000, maxDensity: 2, densityRadius: 20, cooldownOffsetMs: 6000),
                new Reproduce("md DarkKey", cooldownMs: 6000, maxDensity: 2, densityRadius: 20, cooldownOffsetMs: 6000),
                new Order(30, "md LightKey", "Roam", repeat: true),
                new Order(30, "md DarkKey", "Roam", repeat: true)
            ),
            new State("Dying",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Order(40, "md LightKey", "Gone"),
                new Order(40, "md DarkKey", "Gone"),
                new Taunt("I... I am dying. I... I have failed..."),
                new SetAltTexture(9, 14, 500), // The door opens
                new Suicide(4500, killed: true)
            )
        );

    [CharacterBehavior("md LightKey")]
    public static State MdLightKey =>
        new(
            new State("Guard",
                new Shoot(12, count: 15, shootAngle: 24, cooldownMS: 1000)
            ),
            new State("Approach",
                new Follow(3.51f, 2, 20, cooldownMS: 0, targetType: BehaviorScript.TargetType.Entity,
                    target: "md Janus the Doorwarden"),
                new TimedTransition(2000, "Heal")
            ),
            new State("Heal",
                new HealGroup(20, "md Janus the Doorwarden", 99999, 2000),
                new Shoot(12, count: 8, shootAngle: 45, projectilePropsId: 1, cooldownMS: 1500)
            ),
            new State("Return",
                new ReturnToSpawn(3.51f),
                new TimedTransition(2000, "Guard")
            ),
            new State("Roam",
                new Prioritize(
                    new StayCloseToSpawn(6.29f),
                    new Wander(2.96f)
                ),
                new Shoot(12, count: 15, shootAngle: 24, cooldownMS: 1000)
            ),
            new State("Gone",
                new Decay(0)
            )
        );

    [CharacterBehavior("md DarkKey")]
    public static State MdDarkKey =>
        new(
            new State("Guard",
                new Shoot(12, count: 15, shootAngle: 24, cooldownMS: 1000)
            ),
            new State("Approach",
                new Follow(3.51f, 2, 20, cooldownMS: 0, targetType: BehaviorScript.TargetType.Entity,
                    target: "md Janus the Doorwarden"),
                new TimedTransition(2000, "Heal")
            ),
            new State("Heal",
                new HealGroup(20, "md Janus the Doorwarden", 99999, 2000),
                new Shoot(12, count: 8, shootAngle: 45, projectilePropsId: 1, cooldownMS: 1500)
            ),
            new State("Return",
                new ReturnToSpawn(3.51f),
                new TimedTransition(2000, "Guard")
            ),
            new State("Roam",
                new Prioritize(
                    new StayCloseToSpawn(6.29f),
                    new Wander(2.96f)
                ),
                new Shoot(12, count: 15, shootAngle: 24, cooldownMS: 1000)
            ),
            new State("Gone",
                new Decay(0)
            )
        );
}
