using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Aqua Artifact 1")]
    public static State AquaArtifact1 =>
        new(
            new Orbit(6.29f, 3, 30, target: "Ice Tomb Support", speedVariance: 0.56f, radiusVariance: 0.1f),
            new Shoot(16, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Aqua Artifact 2")]
    public static State AquaArtifact2 =>
        new(
            new State("Normal",
                new Orbit(6.29f, 3, 30, target: "Ice Tomb Defender", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(16, cooldownMS: 1500, targeted: true),
                new EntityNotWithinTransition("Attacker Exist?", "Ice Tomb Defender", 50)
            ),
            new State("Attacker Exist?",
                new Orbit(6.29f, 3, 30, target: "Ice Tomb Attacker", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(4, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Suicide", "Ice Tomb Attacker", 50)
            ),
            new State("Suicide",
                new Suicide()
            )
        );

    [CharacterBehavior("Aqua Artifact 3")]
    public static State AquaArtifact3 =>
        new(
            new State("Normal",
                new Orbit(6.29f, 3, 30, target: "Ice Tomb Attacker", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(16, cooldownMS: 1500, targeted: true),
                new EntityNotWithinTransition("Defender Exist?", "Ice Tomb Attacker", 50)
            ),
            new State("Defender Exist?",
                new Orbit(6.29f, 3, 30, target: "Ice Tomb Defender", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(4, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Suicide", "Ice Tomb Defender", 50)
            ),
            new State("Suicide",
                new Suicide()
            )
        );

    [CharacterBehavior("Ice Artifact 1")]
    public static State IceArtifact1 =>
        new(
            new Orbit(6.29f, 3, 30, target: "Ice Tomb Defender", speedVariance: 0.56f, radiusVariance: 0.1f),
            new Shoot(4, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Ice Artifact 2")]
    public static State IceArtifact2 =>
        new(
            new State("Normal",
                new Orbit(6.29f, 3, 30, target: "Ice Tomb Support", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(4, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Attacker Exist?", "Ice Tomb Support", 50)
            ),
            new State("Attacker Exist?",
                new Orbit(6.29f, 3, 30, target: "Ice Tomb Attacker", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(4, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Suicide", "Ice Tomb Attacker", 50)
            ),
            new State("Suicide",
                new Suicide()
            )
        );

    [CharacterBehavior("Ice Artifact 3")]
    public static State IceArtifact3 =>
        new(
            new State("Normal",
                new Orbit(6.29f, 3, 30, target: "Ice Tomb Attacker", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(4, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Support Exist?", "Ice Tomb Attacker", 50)
            ),
            new State("Support Exist?",
                new Orbit(6.29f, 3, 30, target: "Ice Tomb Support", speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(4, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Suicide", "Ice Tomb Support", 50)
            ),
            new State("Suicide",
                new Suicide()
            )
        );

    [CharacterBehavior("Ice Tomb Defender Statue")]
    public static State IceTombDefenderStatue =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("idle",
                new EntityNotWithinTransition("transform", "Activator", 999)
            ),
            new State("transform",
                new Transform("Ice Tomb Defender")
            )
        );

    [CharacterBehavior("Activator")]
    public static State Activator =>
        new(
            new State("idle",
                new HpLessTransition(0.8f, "1")
            ),
            new State("1",
                new HpLessTransition(0.6f, "2"),
                new SetAltTexture(1)
            ),
            new State("2",
                new HpLessTransition(0.4f, "3"),
                new SetAltTexture(2)
            ),
            new State("3",
                new HpLessTransition(0.2f, "4"),
                new SetAltTexture(3)
            ),
            new State("4",
                new HpLessTransition(0.1f, "5"),
                new SetAltTexture(4)
            ),
            new State("5",
                new SetAltTexture(5)
            )
        );

    [CharacterBehavior("Ice Golem")]
    public static State IceGolem =>
        new(
            new Follow(11.84f, 1, 7, cooldownMS: 0),
            new Shoot(1.4f, cooldownMS: 1950, targeted: true),
            new Shoot(1.4f, count: 5, shootAngle: 72, projectilePropsId: 1, cooldownMS: 1525, targeted: true)
        );

    [CharacterBehavior("Ice Tomb Support Statue")]
    public static State IceTombSupportStatue =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("idle",
                new EntityNotWithinTransition("transform", "Activator", 999)
            ),
            new State("transform",
                new Transform("Ice Tomb Support")
            )
        );

    [CharacterBehavior("Ice Tomb Attacker Statue")]
    public static State IceTombAttackerStatue =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new State("idle",
                new EntityNotWithinTransition("transform", "Activator", 999)
            ),
            new State("transform",
                new Transform("Ice Tomb Attacker")
            )
        );

    [CharacterBehavior("Ice Tomb Defender")]
    public static State IceTombDefender =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Potion of Life", 0.5f, 0.005f),
                new ItemLoot("Ice Crown", 0.005f, 0.01f)
            ),
            new ScaleHP(20),
            new State("idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(4.07f, 5, target: "Ice Tomb Boss Anchor", speedVariance: 0.33f, radiusVariance: 0.5f),
                new HpLessTransition(0.99f, "weakning")
            ),
            new State("weakning",
                new Orbit(4.07f, 5, target: "Ice Tomb Boss Anchor", speedVariance: 0.33f, radiusVariance: 0.5f),
                new Shoot(50, count: 24, shootAngle: 15, projectilePropsId: 3, coolDownOffset: 2000, cooldownMS: 6000,
                    targeted: true),
                new HpLessTransition(0.97f, "active")
            ),
            new State("active",
                new Orbit(4.62f, 5, target: "Ice Tomb Boss Anchor", speedVariance: 0.39f, radiusVariance: 0.5f),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, coolDownOffset: 500, cooldownMS: 1000,
                    targeted: true),
                new Shoot(50, count: 4, shootAngle: 90, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 3000,
                    targeted: true),
                new Shoot(50, count: 6, shootAngle: 60, coolDownOffset: 500, cooldownMS: 3100, targeted: true),
                new HpLessTransition(0.9f, "boomerang")
            ),
            new State("boomerang",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(4.07f, 5, target: "Ice Tomb Boss Anchor", speedVariance: 0.33f, radiusVariance: 0.5f),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, coolDownOffset: 500, cooldownMS: 1000,
                    targeted: true),
                new Shoot(50, count: 8, shootAngle: 10, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 4750,
                    targeted: true),
                new Shoot(50, coolDownOffset: 500, cooldownMS: 4750, targeted: true),
                new HpLessTransition(0.66f, "double shot")
            ),
            new State("double shot",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(4.62f, 5, target: "Ice Tomb Boss Anchor", speedVariance: 0.39f, radiusVariance: 0.5f),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, coolDownOffset: 500, cooldownMS: 1000,
                    targeted: true),
                new Shoot(50, count: 8, shootAngle: 10, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 4750,
                    targeted: true),
                new Shoot(50, count: 2, shootAngle: 10, coolDownOffset: 500, cooldownMS: 4750, targeted: true),
                new HpLessTransition(0.5f, "artifacts")
            ),
            new State("triple shot",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(4.07f, 5, target: "Ice Tomb Boss Anchor", speedVariance: 0.33f, radiusVariance: 0.5f),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, coolDownOffset: 500, cooldownMS: 1000,
                    targeted: true),
                new Shoot(50, count: 8, shootAngle: 10, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 4750,
                    targeted: true),
                new Shoot(50, count: 3, shootAngle: 10, coolDownOffset: 500, cooldownMS: 4750, targeted: true),
                new HpLessTransition(0.1f, "rage")
            ),
            new State("artifacts",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(4.07f, 5, target: "Ice Tomb Boss Anchor", speedVariance: 0.33f, radiusVariance: 0.5f),
                new Shoot(50, count: 8, shootAngle: 45, projectilePropsId: 2, coolDownOffset: 500, cooldownMS: 1000,
                    targeted: true),
                new Shoot(50, count: 8, shootAngle: 10, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 4750,
                    targeted: true),
                new Shoot(50, count: 2, shootAngle: 10, coolDownOffset: 500, cooldownMS: 4750, targeted: true),
                new Spawn("Shard Artifact 1", maxSpawnsPerReset: 9, minSpawnCount: 9, maxSpawnCount: 9),
                new Reproduce("Shard Artifact 1", cooldownMs: 1500, maxDensity: 3, densityRadius: 10,
                    cooldownOffsetMs: 1500),
                new Spawn("Shard Artifact 2", cooldownMs: 3500000, cooldownOffsetMs: 3500000, maxSpawnsPerReset: 3),
                new Reproduce("Shard Artifact 2", cooldownMs: 1500, maxDensity: 3, densityRadius: 10,
                    cooldownOffsetMs: 1500),
                new Spawn("Shard Artifact 3", cooldownMs: 3500000, cooldownOffsetMs: 3500000, maxSpawnsPerReset: 3),
                new Reproduce("Shard Artifact 3", cooldownMs: 1500, maxDensity: 3, densityRadius: 10,
                    cooldownOffsetMs: 1500),
                new HpLessTransition(0.33f, "triple shot")
            ),
            new State("rage",
                new Follow(4.07f, 1, 10, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 1000),
                new Flash(0xFF0000, 1, 9000001),
                new Shoot(50, count: 8, shootAngle: 10, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 4750,
                    targeted: true),
                new Shoot(50, count: 4, shootAngle: 10, projectilePropsId: 4, cooldownMS: 300, targeted: true),
                new Shoot(50, count: 3, shootAngle: 10, coolDownOffset: 500, cooldownMS: 4750, targeted: true)
            )
        );

    [CharacterBehavior("Ice Tomb Support")]
    public static State IceTombSupport =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Potion of Life", 0.5f, 0.005f),
                new ItemLoot("Eternal Snowflake Wand", 0.005f, 0.01f)
            ),
            new ScaleHP(20),
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new EntityNotWithinTransition("IdlePhase1", "Ice Tomb Boss Anchor", 50),
                new EntityWithinTransition("IdlePhase2", "Ice Tomb Boss Anchor", 50)
            ),
            new State("IdlePhase1",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new HpLessTransition(0.99f, "Phase1")
            ),
            new State("IdlePhase2",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new HpLessTransition(0.98f, "2Phase1")
            ),
            new State("Phase1",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Wander(2.4f),
                new HealGroup(20, "Ice Tomb Bosses", 1500),
                new HpLessTransition(0.97f, "Phase2")
            ),
            new State("Phase2",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Wander(2.4f),
                new HealGroup(1, "Ice Tomb Bosses", 1500, 1500),
                new Shoot(60, count: 15, shootAngle: 24, projectilePropsId: 7, cooldownMS: 10000),
                new HpLessTransition(0.94f, "Phase3")
            ),
            new State("Phase3",
                new Wander(2.4f),
                new HealGroup(1, "Ice Tomb Bosses", 1500, 1500),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new HpLessTransition(0.92f, "Phase4")
            ),
            new State("Phase4",
                new Wander(2.4f),
                new HealGroup(1, "Ice Tomb Bosses", 1500, 1500),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 3000, targeted: true),
                new HpLessTransition(0.8f, "Phase5")
            ),
            new State("Phase5",
                new Wander(2.96f),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2700, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 3000, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 2500, targeted: true),
                new HpLessTransition(0.6f, "Phase6")
            ),
            new State("Phase6",
                new Wander(2.96f),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 2600, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 800, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 2400, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 1500, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 1800, targeted: true),
                new Shoot(40, count: 2, shootAngle: 9, projectilePropsId: 8, fixedAngle: 135.5f, cooldownMS: 1000),
                new HpLessTransition(0.5f, "Phase7")
            ),
            new State("Phase7",
                new Wander(2.96f),
                new Spawn("Ice Artifact 1", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("Ice Artifact 2", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("Ice Artifact 3", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 2600, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 800, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 2400, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 1500, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 1800, targeted: true),
                new HpLessTransition(0.3f, "Phase8")
            ),
            new State("Phase8",
                new Wander(4.07f),
                new Spawn("Ice Artifact 1", maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 1", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 2", maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 2", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 3", maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 3", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 2300, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 800, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 1700, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 1300, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 1500, targeted: true),
                new HpLessTransition(0.1f, "Rage")
            ),
            new State("Rage",
                new Flash(0xFF0000, 0.1, 1000),
                new Follow(6.29f, 3, 10, cooldownMS: 0),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 2600, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 800, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 2400, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 1500, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 1800, targeted: true),
                new Shoot(40, count: 7, shootAngle: 12, projectilePropsId: 8, fixedAngle: 124, cooldownMS: 1500)
            ),
            new State("2Phase1",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new HealGroup(1, "Ice Tomb Bosses", 1500, 1500),
                new HpLessTransition(0.97f, "2Phase2")
            ),
            new State("2Phase2",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new HealGroup(1, "Ice Tomb Bosses", 1500, 1500),
                new Shoot(60, count: 15, shootAngle: 24, projectilePropsId: 7, cooldownMS: 10000),
                new HpLessTransition(0.94f, "2Phase3")
            ),
            new State("2Phase3",
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new HealGroup(1, "Ice Tomb Bosses", 1500, 1500),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new HpLessTransition(0.92f, "2Phase4")
            ),
            new State("2Phase4",
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new HealGroup(1, "Ice Tomb Bosses", 1500, 1500),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 3000, targeted: true),
                new HpLessTransition(0.8f, "2Phase5")
            ),
            new State("2Phase5",
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 3000, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 1000, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2700, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 3000, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 2500, targeted: true),
                new HpLessTransition(0.6f, "2Phase6")
            ),
            new State("2Phase6",
                new Orbit(2.96f, 5, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 2600, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 800, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2700, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 3000, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 2500, targeted: true),
                new Shoot(40, count: 4, shootAngle: 9, projectilePropsId: 8, fixedAngle: 126.5f, cooldownMS: 1000),
                new HpLessTransition(0.5f, "2Phase7")
            ),
            new State("2Phase7",
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new Spawn("Ice Artifact 1", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("Ice Artifact 2", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("Ice Artifact 3", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 2600, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 800, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2700, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 3000, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 2500, targeted: true),
                new HpLessTransition(0.3f, "2Phase8")
            ),
            new State("2Phase8",
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new Spawn("Ice Artifact 1", maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 1", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 2", maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 2", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 3", maxSpawnsPerReset: 1),
                new Spawn("Ice Artifact 3", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Shoot(16, projectilePropsId: 6, cooldownMS: 2300, targeted: true),
                new Shoot(32, projectilePropsId: 5, cooldownMS: 800, targeted: true),
                new Shoot(16, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 2700, targeted: true),
                new Shoot(16, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 3000, targeted: true),
                new Shoot(16, count: 6, shootAngle: 60, projectilePropsId: 4, cooldownMS: 2000, targeted: true),
                new Shoot(16, count: 5, shootAngle: 72, projectilePropsId: 3, cooldownMS: 2500, targeted: true),
                new HpLessTransition(0.1f, "Rage")
            )
        );

    [CharacterBehavior("Ice Tomb Attacker")]
    public static State IceTombAttacker =>
        new(
            new LootDrop(
                LootTemplates.StrongerDrop(0.005f),
                new ItemLoot("Potion of Life", 0.5f, 0.005f),
                new ItemLoot("Frimarra", 0.005f, 0.01f)
            ),
            new ScaleHP(20),
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new EntityNotWithinTransition("IdlePhase1", "Ice Tomb Boss Anchor", 50),
                new EntityWithinTransition("IdlePhase2", "Ice Tomb Boss Anchor", 50)
            ),
            new State("IdlePhase1",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new HpLessTransition(0.99f, "1Phase")
            ),
            new State("IdlePhase2",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new HpLessTransition(0.98f, "1Phase2")
            ),
            new State("1Phase",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Wander(2.4f),
                new Shoot(60, count: 15, shootAngle: 24, projectilePropsId: 3, cooldownMS: 10000),
                new HpLessTransition(0.97f, "2Phase")
            ),
            new State("2Phase",
                new Wander(2.96f),
                new Shoot(20, count: 2, shootAngle: 12, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500,
                    targeted: true),
                new AOE(3, 50, 3000, 7),
                new HpLessTransition(0.9f, "3Phase")
            ),
            new State("3Phase",
                new Wander(2.96f),
                new Spawn("Ice Golem", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 3500),
                new Shoot(20, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 2, shootAngle: 12, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(16, cooldownMS: 2300, targeted: true),
                new Shoot(20, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500, targeted: true),
                new AOE(3, 50, 2500, 7),
                new HpLessTransition(0.8f, "4Phase")
            ),
            new State("4Phase",
                new Wander(2.96f),
                new Spawn("Ice Golem", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 3500),
                new Shoot(20, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 2, shootAngle: 12, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(16, cooldownMS: 2300, targeted: true),
                new Shoot(20, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500, targeted: true),
                new AOE(3, 50, 2500, 7),
                new HpLessTransition(0.7f, "5Phase")
            ),
            new State("5Phase",
                new Wander(2.96f),
                new Spawn("Ice Golem", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 3500),
                new Shoot(20, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 2, shootAngle: 12, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(16, cooldownMS: 2300, targeted: true),
                new Shoot(20, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500, targeted: true),
                new AOE(3, 50, 2500, 7),
                new HpLessTransition(0.5f, "6Phase")
            ),
            new State("6Phase",
                new Wander(2.96f),
                new Spawn("Aqua Artifact 1", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("Aqua Artifact 2", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("Aqua Artifact 3", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Shoot(20, count: 5, shootAngle: 72, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(20, count: 4, shootAngle: 40, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 3, shootAngle: 10, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500,
                    targeted: true),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 5000),
                new Shoot(16, predictive: 0.5f, cooldownMS: 1500, targeted: true),
                new AOE(3, 50, 2000, 7),
                new Reproduce("Ice Golem", cooldownMs: 10000, maxDensity: 3, densityRadius: 3, cooldownOffsetMs: 10000),
                new HpLessTransition(0.3f, "7Phase")
            ),
            new State("7Phase",
                new Wander(4.07f),
                new Spawn("Aqua Artifact 1", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 1", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 2", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 2", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 3", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 3", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Shoot(20, count: 5, shootAngle: 72, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(20, count: 4, shootAngle: 40, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 3, shootAngle: 10, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500,
                    targeted: true),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 5000),
                new Shoot(16, predictive: 0.5f, cooldownMS: 1500, targeted: true),
                new AOE(3, 50, 2000, 10),
                new Reproduce("Ice Golem", cooldownMs: 10000, maxDensity: 3, densityRadius: 3, cooldownOffsetMs: 10000),
                new HpLessTransition(0.1f, "Rage")
            ),
            new State("Rage",
                new Flash(0xFF0000, 1, 1000),
                new StayAwayFrom(6.29f, 7, 7, cooldownMS: 0),
                new Spawn("Aqua Artifact 1", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 1", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 2", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 2", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 3", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 3", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Reproduce("Ice Golem", cooldownMs: 5000, maxDensity: 3, densityRadius: 3, cooldownOffsetMs: 5000),
                new AOE(4, 50, 2000, 7),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 3000),
                new Shoot(20, projectilePropsId: 5, fixedAngle: 10, cooldownMS: 1000),
                new Shoot(20, projectilePropsId: 5, fixedAngle: 350, cooldownMS: 1000),
                new Shoot(20, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500, targeted: true)
            ),
            new State("1Phase2",
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new Shoot(60, count: 15, shootAngle: 24, projectilePropsId: 3, cooldownMS: 10000),
                new HpLessTransition(0.97f, "2Phase2")
            ),
            new State("2Phase2",
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new Shoot(20, count: 2, shootAngle: 12, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500,
                    targeted: true),
                new AOE(3, 50, 3000, 7),
                new HpLessTransition(0.9f, "3Phase2")
            ),
            new State("3Phase2",
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new Spawn("Ice Golem", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 3500),
                new Shoot(20, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 2, shootAngle: 12, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(16, cooldownMS: 2300, targeted: true),
                new Shoot(20, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500, targeted: true),
                new AOE(3, 50, 2500, 7),
                new HpLessTransition(0.8f, "4Phase2")
            ),
            new State("4Phase2",
                new Orbit(2.96f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.22f, radiusVariance: 0.04f),
                new Spawn("Ice Golem", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 3500),
                new Shoot(20, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 2, shootAngle: 12, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(16, cooldownMS: 2300, targeted: true),
                new Shoot(20, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500, targeted: true),
                new AOE(3, 50, 2500, 7),
                new HpLessTransition(0.7f, "5Phase2")
            ),
            new State("5Phase2",
                new Orbit(4.07f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.33f, radiusVariance: 0.06f),
                new Spawn("Ice Golem", maxSpawnsPerReset: 2, minSpawnCount: 2, maxSpawnCount: 2),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 3500),
                new Shoot(20, count: 4, shootAngle: 90, projectilePropsId: 2, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 2, shootAngle: 12, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(16, cooldownMS: 2300, targeted: true),
                new Shoot(20, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500, targeted: true),
                new AOE(3, 50, 2500, 7),
                new HpLessTransition(0.5f, "6Phase2")
            ),
            new State("6Phase2",
                new Orbit(4.07f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.33f, radiusVariance: 0.06f),
                new Spawn("Aqua Artifact 1", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("Aqua Artifact 2", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Spawn("Aqua Artifact 3", maxSpawnsPerReset: 3, minSpawnCount: 3, maxSpawnCount: 3),
                new Shoot(20, count: 5, shootAngle: 72, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(20, count: 4, shootAngle: 40, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 3, shootAngle: 10, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500,
                    targeted: true),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 5000),
                new Shoot(16, predictive: 0.5f, cooldownMS: 1500, targeted: true),
                new AOE(3, 50, 2000, 7),
                new Reproduce("Ice Golem", cooldownMs: 10000, maxDensity: 3, densityRadius: 3, cooldownOffsetMs: 10000),
                new HpLessTransition(0.3f, "7Phase2")
            ),
            new State("7Phase2",
                new Orbit(4.07f, 3, 20, target: "Ice Tomb Boss Anchor", speedVariance: 0.33f, radiusVariance: 0.06f),
                new Spawn("Aqua Artifact 1", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 1", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 2", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 2", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 3", maxSpawnsPerReset: 1),
                new Spawn("Aqua Artifact 3", cooldownMs: 20000, cooldownOffsetMs: 20000, maxSpawnsPerReset: 1),
                new Shoot(20, count: 5, shootAngle: 72, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new Shoot(20, count: 4, shootAngle: 40, projectilePropsId: 5, cooldownMS: 1500, targeted: true),
                new Shoot(20, count: 3, shootAngle: 10, projectilePropsId: 2, predictive: 0.5f, cooldownMS: 500,
                    targeted: true),
                new Shoot(14.4f, count: 8, shootAngle: 45, projectilePropsId: 1, fixedAngle: 22.5f, cooldownMS: 5000),
                new Shoot(16, predictive: 0.5f, cooldownMS: 1500, targeted: true),
                new AOE(3, 50, 2000, 10),
                new Reproduce("Ice Golem", cooldownMs: 10000, maxDensity: 3, densityRadius: 3, cooldownOffsetMs: 10000),
                new HpLessTransition(0.1f, "Rage")
            )
        );

    [CharacterBehavior("Ice Tomb Boss Anchor")]
    public static State IceTombBossAnchor =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new DropPortalOnDeath("Realm Portal"),
            new State("Waiting",
                new EntitiesNotWithinTransition(50, "Open", "Ice Tomb Defender", "Ice Tomb Support", "Ice Tomb Attacker",
                    "Ice Tomb Defender Statue", "Ice Tomb Support Statue", "Ice Tomb Attacker Statue")
            ),
            new State("Open",
                new Suicide()
            )
        );
}
