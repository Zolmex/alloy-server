using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Mysterious Crystal")]
    public static State MysteriousCrystal =>
        new(
            new State("Waiting",
                new EntityWithinTransition("Idle", radius: 10)
            ),
            new State("Idle",
                new Taunt("Break the crystal for great rewards...", probability: 0.1f, range: 15),
                new Taunt("Help me...", probability: 0.1f, range: 15),
                new HpLessTransition(0.9999f, "Instructions"),
                new TimedTransition(10000, "Idle")
            ),
            new State("Instructions",
                new Flash(0xFFFFFF, 2, 100),
                new Taunt("Fire upon this crystal with all your might for 5 seconds", probability: 0.8f, range: 15),
                new Taunt("If your attacks are weak, the crystal magically heals", probability: 0.8f, range: 15),
                new Taunt("Gather a large group to smash it open", probability: 0.8f, range: 15),
                new HpLessTransition(0.998f, "Evaluation")
            ),
            new State("Evaluation",
                new State("Comment1",
                    new Taunt("Sweet treasure awaits for powerful adventurers!"),
                    new Taunt("Yes!  Smash my prison for great rewards!", probability: 0.4f, range: 15),
                    new TimedTransition(5000, "Comment2")
                ),
                new State("Comment2",
                    new Taunt(
                        "If you are not very strong, this could kill you||If you are not yet powerful, stay away from the Crystal||New adventurers should stay away||That's the spirit. Lay your fire upon me.||So close...",
                        probability: 0.3f, range: 15),
                    new TimedTransition(5000, "Comment3")
                ),
                new State("Comment3",
                    new Taunt("I think you need more people...||Call all your friends to help you break the crystal!",
                        probability: 0.4f, range: 15),
                    new TimedTransition(10000, "Comment2")
                ),
                new HealGroup(1, "Crystals", 5000),
                new HpLessTransition(0.95f, "StartBreak"),
                new TimedTransition(60000, "Fail")
            ),
            new State("Fail",
                new Taunt("Perhaps you need a bigger group. Ask others to join you!", range: 15),
                new Flash(0x000000, 5, 1),
                new Shoot(10, count: 16, shootAngle: 22.5f, fixedAngle: 11.25f, cooldownMS: 100000),
                new HealGroup(1, "Crystals", 1000),
                new TimedTransition(5000, "Idle")
            ),
            new State("StartBreak",
                new Taunt("You cracked the crystal! Soon we shall emerge!", range: 15),
                new ChangeSize(-2, 80),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0x000000, 2, 10),
                new TimedTransition(4000, "BreakCrystal")
            ),
            new State("BreakCrystal",
                new Taunt("This is your reward! Imagine what evil even Oryx needs to keep locked up!", range: 15),
                new Shoot(10, count: 16, shootAngle: 22.5f, fixedAngle: 11.25f, cooldownMS: 100000),
                new Spawn("Crystal Prisoner", maxSpawnsPerReset: 1),
                new Decay(0)
            )
        );

    [CharacterBehavior("Crystal Prisoner")]
    public static State CrystalPrisoner =>
        new(
            new LootDrop(
                new ItemLoot("Crystal Sword", 0.003f, 0.01f),
                new ItemLoot("Crystal Wand", 0.003f, 0.01f),
                LootTemplates.BasicDrop(0.005f),
                LootTemplates.BasicPots(0.005f)
            ),
            new ScaleHP(20),
            new DropPortalOnDeath("Deadwater Docks"),
            new Spawn("Crystal Prisoner Steed", cooldownMs: 200, cooldownOffsetMs: 200, maxSpawnsPerReset: 3),
            new State("pause",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new TimedTransition(2000, "start_the_fun")
            ),
            new State("start_the_fun",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Taunt("I'm finally free! Yesss!!!", range: 15),
                new TimedTransition(1500, "Daisy_attack")
            ),
            new State("Daisy_attack",
                new Prioritize(
                    new StayCloseToSpawn(6.29f, 7),
                    new Wander(2.96f)
                ),
                new State("Quadforce1",
                    new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 45, cooldownMS: 300),
                    new TimedTransition(200, "Quadforce2")
                ),
                new State("Quadforce2",
                    new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 60, cooldownMS: 300),
                    new TimedTransition(200, "Quadforce3")
                ),
                new State("Quadforce3",
                    new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 75, cooldownMS: 300),
                    new TimedTransition(200, "Quadforce4")
                ),
                new State("Quadforce4",
                    new Shoot(10, count: 4, shootAngle: 90, cooldownMS: 300),
                    new TimedTransition(200, "Quadforce5")
                ),
                new State("Quadforce5",
                    new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 15, cooldownMS: 300),
                    new TimedTransition(200, "Quadforce6")
                ),
                new State("Quadforce6",
                    new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 30, cooldownMS: 300),
                    new TimedTransition(200, "Quadforce7")
                ),
                new State("Quadforce7",
                    new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 45, cooldownMS: 300),
                    new TimedTransition(200, "Quadforce8")
                ),
                new State("Quadforce8",
                    new Shoot(10, projectilePropsId: 3, cooldownMS: 500, targeted: true),
                    new Shoot(10, count: 4, shootAngle: 90, fixedAngle: 60, cooldownMS: 300),
                    new TimedTransition(200, "Quadforce1")
                ),
                new HpLessTransition(0.3f, "Whoa_nelly"),
                new TimedTransition(18000, "Warning")
            ),
            new State("Warning",
                new Prioritize(
                    new StayCloseToSpawn(3.51f, 7),
                    new Follow(11.84f, 2, 9, cooldownMS: 0),
                    new Wander(2.96f)
                ),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0x00FF00, 0.2, 15),
                new TimedTransition(3000, "Summon_the_clones")
            ),
            new State("Summon_the_clones",
                new Prioritize(
                    new StayCloseToSpawn(6.29f, 7),
                    new Wander(2.96f)
                ),
                new Shoot(10, cooldownMS: 1000, targeted: true),
                new Spawn("Crystal Prisoner Clone", cooldownMs: 200, cooldownOffsetMs: 200, maxSpawnsPerReset: 4),
                new TossObject("Crystal Prisoner Clone", 5, 0, cooldownMS: 100000),
                new TossObject("Crystal Prisoner Clone", 5, 240, cooldownMS: 100000),
                new TossObject("Crystal Prisoner Clone", 7, 60, cooldownMS: 100000),
                new TossObject("Crystal Prisoner Clone", 7, 300, cooldownMS: 100000),
                new State("invulnerable_clone",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(3000, "vulnerable_clone")
                ),
                new State("vulnerable_clone",
                    new TimedTransition(5000, "invulnerable_clone")
                ),
                new TimedTransition(16000, "Warning2")
            ),
            new State("Warning2",
                new Prioritize(
                    new StayCloseToSpawn(5.46f, 7),
                    new Wander(2.96f)
                ),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0x00FF00, 0.2, 25),
                new TimedTransition(5000, "Whoa_nelly")
            ),
            new State("Whoa_nelly",
                new Prioritize(
                    new StayCloseToSpawn(6.29f, 7),
                    new Wander(2.96f)
                ),
                new Shoot(10, count: 3, shootAngle: 120, projectilePropsId: 3, cooldownMS: 500, targeted: true),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 2, fixedAngle: 25, cooldownMS: 800),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 2, fixedAngle: 205, cooldownMS: 800),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 2, fixedAngle: 115, coolDownOffset: 800,
                    cooldownMS: 800),
                new Shoot(10, count: 3, shootAngle: 15, projectilePropsId: 2, fixedAngle: 295, coolDownOffset: 800,
                    cooldownMS: 800),
                new State("invulnerable_whoa",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(2600, "vulnerable_whoa")
                ),
                new State("vulnerable_whoa",
                    new TimedTransition(1200, "invulnerable_whoa")
                ),
                new TimedTransition(10000, "Absolutely_Massive")
            ),
            new State("Absolutely_Massive",
                new ChangeSize(13, 260),
                new Prioritize(
                    new StayCloseToSpawn(1.85f, 7),
                    new Wander(2.96f)
                ),
                new Shoot(10, count: 9, shootAngle: 40, projectilePropsId: 2, coolDownOffset: 400, cooldownMS: 800),
                new Shoot(10, count: 9, shootAngle: 40, projectilePropsId: 2, fixedAngle: 20, coolDownOffset: 800,
                    cooldownMS: 800),
                new Shoot(10, count: 9, shootAngle: 40, projectilePropsId: 2, fixedAngle: 10, coolDownOffset: 1200,
                    cooldownMS: 800),
                new Shoot(10, count: 9, shootAngle: 40, projectilePropsId: 2, fixedAngle: 30, coolDownOffset: 1600,
                    cooldownMS: 800),
                new State("invulnerable_mass",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(2600, "vulnerable_mass")
                ),
                new State("vulnerable_mass",
                    new TimedTransition(1000, "invulnerable_mass")
                ),
                new TimedTransition(14000, "Start_over_again")
            ),
            new State("Start_over_again",
                new ChangeSize(-20, 100),
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Flash(0x00FF00, 0.2, 15),
                new TimedTransition(3000, "Daisy_attack")
            )
        );

    [CharacterBehavior("Crystal Prisoner Clone")]
    public static State CrystalPrisonerClone =>
        new(
            new Prioritize(
                new StayCloseToSpawn(5.46f, 7),
                new Wander(2.96f)
            ),
            new Shoot(10, cooldownMS: 1400, targeted: true),
            new State("taunt",
                new Taunt("I am everywhere and nowhere!", probability: 0.09f, range: 15),
                new TimedTransition(1000, "no_taunt")
            ),
            new State("no_taunt",
                new TimedTransition(1000, "taunt")
            ),
            new Decay(17000)
        );

    [CharacterBehavior("Crystal Prisoner Steed")]
    public static State CrystalPrisonerSteed =>
        new(
            new State("change_position_fast",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Prioritize(
                    new StayCloseToSpawn(20.72f, 12),
                    new Wander(9.06f)
                ),
                new TimedTransition(800, "attack")
            ),
            new State("attack",
                new Shoot(10, predictive: 0.3f, cooldownMS: 500, targeted: true),
                new State("keep_distance",
                    new Prioritize(
                        new StayCloseToSpawn(6.29f, 12),
                        new Orbit(6.29f, 9, target: "Crystal Prisoner", speedVariance: 0.56f)
                    ),
                    new TimedTransition(2000, "go_anywhere")
                ),
                new State("go_anywhere",
                    new Prioritize(
                        new StayCloseToSpawn(6.29f, 12),
                        new Wander(6.29f)
                    ),
                    new TimedTransition(2000, "keep_distance")
                )
            )
        );
}
