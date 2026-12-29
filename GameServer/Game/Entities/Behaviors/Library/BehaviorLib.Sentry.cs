using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("LH Lost Sentry")]
    public static State LHLostSentry =>
        new(
            new State("Wait",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible, persist: true),
                new EntityWithinTransition("Spookyboi", radius: 10)
            ),
            new State("Spookyboi",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new Spawn("LH Spectral Sentry", maxSpawnsPerReset: 1),
                new TimedTransition(3000, "100%")
            ),
            new State("100%",
                new TimedTransition(0, TransitionType.Random, "Red_Circle_100", "4Yellow+Bombs_100_0",
                    "Purple_Black_Yellow_Wiggle_100", "3Green_2White_100")
            ),
            new State("Red_Circle_100",
                new TimedTransition(0, TransitionType.Random, "Red_Circle_100_0", "Red_Circle_100_2",
                    "Red_Circle_100_4", "Red_Circle_100_6")
            ),
            new State("4Yellow+Bombs_100_0",
                new Shoot(25, count: 4, shootAngle: 90, projectilePropsId: 7, fixedAngle: 45, rotateAngle: 10,
                    cooldownMS: 200),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 45),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 90),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 135),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 180),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 225),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 270),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 315),
                new TimedTransition(2501, "4Yellow+Bombs_100_1")
            ),
            new State("4Yellow+Bombs_100_1",
                new Shoot(25, count: 4, shootAngle: 90, projectilePropsId: 7, fixedAngle: 45, rotateAngle: 10,
                    cooldownMS: 200),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 45),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 90),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 135),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 180),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 225),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 270),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 315),
                new TimedTransition(2501, "4Yellow+Bombs_100_2")
            ),
            new State("4Yellow+Bombs_100_2",
                new Shoot(25, count: 4, shootAngle: 90, projectilePropsId: 7, fixedAngle: 45, rotateAngle: 10,
                    cooldownMS: 200),
                new AOE(3, 200, 10000, 9, targetType: BehaviorScript.TargetType.FixedAngle),
                new AOE(3, 200, 10000, 9, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 45),
                new AOE(3, 200, 10000, 9, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 90),
                new AOE(3, 200, 10000, 9, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 135),
                new AOE(3, 200, 10000, 9, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 180),
                new AOE(3, 200, 10000, 9, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 225),
                new AOE(3, 200, 10000, 9, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 270),
                new AOE(3, 200, 10000, 9, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 315),
                new TimedTransition(2501, "4Yellow+Bombs_100_3")
            ),
            new State("4Yellow+Bombs_100_3",
                new Shoot(25, count: 4, shootAngle: 90, projectilePropsId: 7, fixedAngle: 45, rotateAngle: 10,
                    cooldownMS: 200),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 45),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 90),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 135),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 180),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 225),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 270),
                new AOE(3, 200, 10000, 6, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 315),
                new TimedTransition(2501, "4Yellow+Bombs_100_4")
            ),
            new State("4Yellow+Bombs_100_4",
                new Shoot(25, count: 4, shootAngle: 90, projectilePropsId: 7, fixedAngle: 45, rotateAngle: 10,
                    cooldownMS: 200),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 45),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 90),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 135),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 180),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 225),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 270),
                new AOE(3, 200, 10000, 3, targetType: BehaviorScript.TargetType.FixedAngle, fixedAngle: 315),
                new TimedTransition(2501, "100%")
            ),
            new State("Red_Circle_100_0",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: -168, cooldownMS: 50000),
                new TimedTransition(1000, "Red_Circle_100_1")
            ),
            new State("Red_Circle_100_1",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: -123, cooldownMS: 50000),
                new TimedTransition(1000, "Red_Circle_100_2")
            ),
            new State("Red_Circle_100_2",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: -78, cooldownMS: 50000),
                new TimedTransition(1000, TransitionType.Random, "Red_Circle_100_3", "100%")
            ),
            new State("Red_Circle_100_3",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: -33, cooldownMS: 50000),
                new TimedTransition(1000, "Red_Circle_100_4")
            ),
            new State("Red_Circle_100_4",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: 12, cooldownMS: 50000),
                new TimedTransition(1000, TransitionType.Random, "Red_Circle_100_5", "100%")
            ),
            new State("Red_Circle_100_5",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: 57, cooldownMS: 50000),
                new TimedTransition(1000, "Red_Circle_100_6")
            ),
            new State("Red_Circle_100_6",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: 102, cooldownMS: 50000),
                new TimedTransition(1000, TransitionType.Random, "Red_Circle_100_7", "100%")
            ),
            new State("Red_Circle_100_7",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: 147, cooldownMS: 50000),
                new TimedTransition(1000, "Red_Circle_100_8")
            ),
            new State("Red_Circle_100_8",
                new Shoot(25, count: 33, shootAngle: 10.5f, fixedAngle: 192, cooldownMS: 50000),
                new TimedTransition(1000, TransitionType.Random, "Red_Circle_100_0", "100%")
            ),
            new State("Purple_Black_Yellow_Wiggle_100",
                new Shoot(25, count: 12, shootAngle: 30, projectilePropsId: 12, fixedAngle: 15, cooldownMS: 250),
                new TimedTransition(1745, "Purple_Black_Yellow_Wiggle_100_WarteZeit")
            ),
            new State("Purple_Black_Yellow_Wiggle_100_WarteZeit",
                new TimedTransition(250, "Purple_Black_Yellow_Wiggle_100_1")
            ),
            new State("Purple_Black_Yellow_Wiggle_100_1",
                new Shoot(25, count: 12, shootAngle: 30, projectilePropsId: 13, fixedAngle: 15, cooldownMS: 250),
                new TimedTransition(1745, "Purple_Black_Yellow_Wiggle_100_2_WarteZeit")
            ),
            new State("Purple_Black_Yellow_Wiggle_100_2_WarteZeit",
                new TimedTransition(250, "Purple_Black_Yellow_Wiggle_100_2")
            ),
            new State("Purple_Black_Yellow_Wiggle_100_2",
                new Shoot(25, count: 12, shootAngle: 30, projectilePropsId: 14, fixedAngle: 15, cooldownMS: 250),
                new TimedTransition(1745, TransitionType.Random, "Purple_Black_Yellow_Wiggle_100_3_WarteZeit", "100%")
            ),
            new State("Purple_Black_Yellow_Wiggle_100_3_WarteZeit",
                new TimedTransition(250, TransitionType.Random, "Purple_Black_Yellow_Wiggle_100", "100%")
            ),
            new State("White_Red_Blue_100",
                new Shoot(25, count: 16, shootAngle: 22, projectilePropsId: 2, fixedAngle: -165, cooldownMS: 1500),
                new Shoot(25, count: 3, shootAngle: 120, projectilePropsId: 1, rotateAngle: 23, cooldownMS: 250),
                new Shoot(25, count: 3, shootAngle: 120, fixedAngle: 45, rotateAngle: 23, cooldownMS: 250),
                new TimedTransition(7500, "100%")
            ),
            new State("3Green_2White_100",
                new Shoot(25, count: 3, shootAngle: 22, projectilePropsId: 10, fixedAngle: -22, rotateAngle: 45,
                    cooldownMS: 750),
                new Shoot(25, count: 2, shootAngle: 22, projectilePropsId: 11, fixedAngle: 169, rotateAngle: 45,
                    cooldownMS: 750),
                new TimedTransition(3000, TransitionType.Random, "3Green_2White_100", "100%")
            ),
            new State("Black_Green_100",
                new Taunt("2", range: 15),
                new TimedTransition(250, "100%")
            ),
            new State("White_Blue_Red_100",
                new Taunt("3", range: 15),
                new TimedTransition(250, "100%")
            ),
            new State("4Yellow+Bombs",
                new Taunt("4", range: 15),
                new TimedTransition(250, "100%")
            )
        );
}
