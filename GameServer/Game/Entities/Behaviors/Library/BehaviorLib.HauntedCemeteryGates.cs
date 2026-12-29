using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Area 2 Controller")]
    public static State Area2Controller =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new DropPortalOnDeath("Haunted Cemetery Graves Portal"),
            new State("Start",
                new EntityWithinTransition("1", radius: 4)
            ),
            new State("1",
                new TimedTransition(0, "2")
            ),
            new State("2",
                new SetAltTexture(2),
                new TimedTransition(100, "3")
            ),
            new State("3",
                new SetAltTexture(1),
                new Taunt("Congratulations on making it past the first area! This area will not be so easy!"),
                new TimedTransition(500, "4")
            ),
            new State("4",
                new Taunt(
                    "Say,'READY' when you are ready to face your opponeants.||Prepare yourself...Say, 'READY' when you wish the battle to begin!"),
                new TimedTransition(0, "5")
            ),
            new State("5",
                new PlayerTextTransition("7", "ready"),
                new SetAltTexture(3),
                new TimedTransition(150, "6")
            ),
            new State("6",
                new PlayerTextTransition("7", "ready"),
                new SetAltTexture(4),
                new TimedTransition(150, "6_1")
            ),
            new State("6_1",
                new PlayerTextTransition("7", "ready"),
                new SetAltTexture(3),
                new TimedTransition(150, "6_2")
            ),
            new State("6_2",
                new PlayerTextTransition("7", "ready"),
                new SetAltTexture(4),
                new TimedTransition(150, "6_3")
            ),
            new State("6_3",
                new PlayerTextTransition("7", "ready"),
                new SetAltTexture(3),
                new TimedTransition(150, "6_4")
            ),
            new State("6_4",
                new SetAltTexture(1),
                new PlayerTextTransition("7", "ready")
            ),
            new State("7",
                new SetAltTexture(0),
                new Order(100, "Arena 1 South Gate Spawner", "Stage 6"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 6"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 6"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 6"),
                new EntityWithinTransition("Check 1", "Arena Ghost 2", 999)
            ),
            new State("Check 1",
                new EntitiesNotWithinTransition(100, "8", "Arena Ghost 1", "Arena Ghost 2", "Arena Possessed Girl")
            ),
            new State("8",
                new SetAltTexture(2),
                new TimedTransition(0, "9")
            ),
            new State("9",
                new SetAltTexture(1),
                new TimedTransition(500, "10")
            ),
            new State("10",
                new Taunt(
                    "The next wave will appear in 3 seconds. Prepare yourself!||l hope you're prepared because the next wave is in 3 seconds.||The next onslaught will begin in 3 seconds!||You have 3 seconds until your next challenge!||3 seconds until the next attack!"),
                new TimedTransition(0, "11")
            ),
            new State("11",
                new SetAltTexture(3),
                new TimedTransition(150, "12")
            ),
            new State("12",
                new SetAltTexture(4),
                new TimedTransition(150, "13")
            ),
            new State("13",
                new SetAltTexture(3),
                new TimedTransition(150, "14")
            ),
            new State("14",
                new SetAltTexture(4),
                new TimedTransition(150, "15")
            ),
            new State("15",
                new SetAltTexture(3),
                new TimedTransition(150, "16")
            ),
            new State("16",
                new SetAltTexture(4),
                new TimedTransition(150, "17")
            ),
            new State("17",
                new SetAltTexture(3),
                new TimedTransition(150, "18")
            ),
            new State("18",
                new SetAltTexture(4),
                new TimedTransition(150, "19")
            ),
            new State("19",
                new SetAltTexture(3),
                new TimedTransition(150, "20")
            ),
            new State("20",
                new SetAltTexture(4),
                new TimedTransition(150, "21")
            ),
            new State("21",
                new SetAltTexture(3),
                new TimedTransition(150, "22")
            ),
            new State("22",
                new SetAltTexture(4),
                new TimedTransition(150, "23")
            ),
            new State("23",
                new SetAltTexture(3),
                new TimedTransition(150, "24")
            ),
            new State("24",
                new SetAltTexture(4),
                new TimedTransition(150, "25")
            ),
            new State("25",
                new SetAltTexture(1),
                new TimedTransition(100, "26")
            ),
            new State("26",
                new SetAltTexture(2),
                new TimedTransition(100, "27")
            ),
            new State("27",
                new SetAltTexture(0),
                new Order(100, "Arena 1 South Gate Spawner", "Stage 7"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 7"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 7"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 7"),
                new EntityWithinTransition("Check 2", "Arena Ghost 2", 999)
            ),
            new State("Check 2",
                new EntitiesNotWithinTransition(100, "28", "Arena Ghost 1", "Arena Ghost 2", "Arena Possessed Girl")
            ),
            new State("28",
                new SetAltTexture(2),
                new TimedTransition(0, "29")
            ),
            new State("29",
                new SetAltTexture(1),
                new TimedTransition(500, "30")
            ),
            new State("30",
                new Taunt(
                    "The next wave will appear in 3 seconds. Prepare yourself!||l hope you're prepared because the next wave is in 3 seconds.||The next onslaught will begin in 3 seconds!||You have 3 seconds until your next challenge!||3 seconds until the next attack!"),
                new TimedTransition(0, "31")
            ),
            new State("31",
                new SetAltTexture(3),
                new TimedTransition(150, "32")
            ),
            new State("32",
                new SetAltTexture(4),
                new TimedTransition(150, "33")
            ),
            new State("33",
                new SetAltTexture(3),
                new TimedTransition(150, "34")
            ),
            new State("34",
                new SetAltTexture(4),
                new TimedTransition(150, "35")
            ),
            new State("35",
                new SetAltTexture(3),
                new TimedTransition(150, "36")
            ),
            new State("36",
                new SetAltTexture(4),
                new TimedTransition(150, "37")
            ),
            new State("37",
                new SetAltTexture(3),
                new TimedTransition(150, "38")
            ),
            new State("38",
                new SetAltTexture(4),
                new TimedTransition(150, "39")
            ),
            new State("39",
                new SetAltTexture(3),
                new TimedTransition(150, "40")
            ),
            new State("40",
                new SetAltTexture(4),
                new TimedTransition(150, "41")
            ),
            new State("41",
                new SetAltTexture(3),
                new TimedTransition(150, "42")
            ),
            new State("42",
                new SetAltTexture(4),
                new TimedTransition(150, "43")
            ),
            new State("43",
                new SetAltTexture(3),
                new TimedTransition(150, "44")
            ),
            new State("44",
                new SetAltTexture(4),
                new TimedTransition(150, "45")
            ),
            new State("45",
                new SetAltTexture(1),
                new TimedTransition(150, "46")
            ),
            new State("46",
                new SetAltTexture(2),
                new TimedTransition(150, "47")
            ),
            new State("47",
                new SetAltTexture(0),
                new Order(100, "Arena 1 South Gate Spawner", "Stage 8"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 8"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 8"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 8"),
                new EntityWithinTransition("Check 3", "Arena Ghost 2", 999)
            ),
            new State("Check 3",
                new EntitiesNotWithinTransition(100, "48", "Arena Ghost 1", "Arena Ghost 2", "Arena Possessed Girl")
            ),
            new State("48",
                new SetAltTexture(2),
                new TimedTransition(0, "49")
            ),
            new State("49",
                new SetAltTexture(1),
                new TimedTransition(500, "50")
            ),
            new State("50",
                new Taunt(
                    "The next wave will appear in 3 seconds. Prepare yourself!||l hope you're prepared because the next wave is in 3 seconds.||The next onslaught will begin in 3 seconds!||You have 3 seconds until your next challenge!||3 seconds until the next attack!"),
                new TimedTransition(0, "51")
            ),
            new State("51",
                new SetAltTexture(3),
                new TimedTransition(150, "52")
            ),
            new State("52",
                new SetAltTexture(4),
                new TimedTransition(150, "53")
            ),
            new State("53",
                new SetAltTexture(3),
                new TimedTransition(150, "54")
            ),
            new State("54",
                new SetAltTexture(4),
                new TimedTransition(150, "55")
            ),
            new State("55",
                new SetAltTexture(3),
                new TimedTransition(150, "56")
            ),
            new State("56",
                new SetAltTexture(4),
                new TimedTransition(150, "57")
            ),
            new State("57",
                new SetAltTexture(3),
                new TimedTransition(150, "58")
            ),
            new State("58",
                new SetAltTexture(4),
                new TimedTransition(150, "59")
            ),
            new State("59",
                new SetAltTexture(3),
                new TimedTransition(150, "60")
            ),
            new State("60",
                new SetAltTexture(4),
                new TimedTransition(150, "61")
            ),
            new State("61",
                new SetAltTexture(3),
                new TimedTransition(150, "62")
            ),
            new State("62",
                new SetAltTexture(4),
                new TimedTransition(150, "63")
            ),
            new State("63",
                new SetAltTexture(3),
                new TimedTransition(150, "64")
            ),
            new State("64",
                new SetAltTexture(4),
                new TimedTransition(150, "65")
            ),
            new State("65",
                new SetAltTexture(1),
                new TimedTransition(100, "66")
            ),
            new State("66",
                new SetAltTexture(2),
                new TimedTransition(100, "67")
            ),
            new State("67",
                new SetAltTexture(0),
                new Order(100, "Arena 1 South Gate Spawner", "Stage 9"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 9"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 9"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 9"),
                new EntityWithinTransition("Check 4", "Arena Ghost 2", 999)
            ),
            new State("Check 4",
                new EntitiesNotWithinTransition(100, "68", "Arena Ghost 1", "Arena Ghost 2", "Arena Possessed Girl")
            ),
            new State("68",
                new SetAltTexture(2),
                new TimedTransition(0, "69")
            ),
            new State("69",
                new SetAltTexture(1),
                new TimedTransition(500, "70")
            ),
            new State("70",
                new Taunt(
                    "The next wave will appear in 3 seconds. Prepare yourself!||l hope you're prepared because the next wave is in 3 seconds.||The next onslaught will begin in 3 seconds!||You have 3 seconds until your next challenge!||3 seconds until the next attack!"),
                new TimedTransition(0, "71")
            ),
            new State("71",
                new SetAltTexture(3),
                new TimedTransition(150, "72")
            ),
            new State("72",
                new SetAltTexture(4),
                new TimedTransition(150, "73")
            ),
            new State("73",
                new SetAltTexture(3),
                new TimedTransition(150, "74")
            ),
            new State("74",
                new SetAltTexture(4),
                new TimedTransition(150, "75")
            ),
            new State("75",
                new SetAltTexture(3),
                new TimedTransition(150, "76")
            ),
            new State("76",
                new SetAltTexture(4),
                new TimedTransition(150, "77")
            ),
            new State("77",
                new SetAltTexture(3),
                new TimedTransition(150, "78")
            ),
            new State("78",
                new SetAltTexture(4),
                new TimedTransition(150, "79")
            ),
            new State("79",
                new SetAltTexture(3),
                new TimedTransition(150, "80")
            ),
            new State("80",
                new SetAltTexture(4),
                new TimedTransition(150, "81")
            ),
            new State("81",
                new SetAltTexture(3),
                new TimedTransition(150, "82")
            ),
            new State("82",
                new SetAltTexture(4),
                new TimedTransition(150, "83")
            ),
            new State("83",
                new SetAltTexture(3),
                new TimedTransition(150, "84")
            ),
            new State("84",
                new SetAltTexture(4),
                new TimedTransition(150, "85")
            ),
            new State("85",
                new SetAltTexture(1),
                new TimedTransition(100, "86")
            ),
            new State("86",
                new SetAltTexture(2),
                new TimedTransition(100, "87")
            ),
            new State("87",
                new SetAltTexture(0),
                new Order(100, "Arena 1 South Gate Spawner", "Stage 10"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 10"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 10"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 10"),
                new EntityWithinTransition("Check 5", "Arena Possessed Girl", 999)
            ),
            new State("Check 5",
                new EntitiesNotWithinTransition(100, "88", "Arena Ghost Bride", "Arena Possessed Girl")
            ),
            new State("88",
                new Suicide()
            )
        );

    [CharacterBehavior("Arena Ghost 1")]
    public static State ArenaGhost1 =>
        new(
            new Prioritize(
                new Orbit(3.51f, 2.8f, 10, speedVariance: 0.28f, radiusVariance: 0.05f),
                new Charge(5.18f, 11, 2000),
                new Wander(4.07f)
            ),
            new Shoot(5.5f, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Arena Ghost 2")]
    public static State ArenaGhost2 =>
        new(
            new State("Ini",
                new SetAltTexture(0),
                new Prioritize(
                    new Charge(15.17f, 12, 2000),
                    new StayAwayFrom(5.18f, 4, 4, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Shoot(5, count: 3, shootAngle: 20, cooldownMS: 1000, targeted: true),
                new TimedTransition(2000, "Disappear")
            ),
            new State("Disappear",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new SetAltTexture(1, 2, 300, loop: true),
                new Wander(3.51f),
                new TimedTransition(1500, "Ini")
            )
        );

    [CharacterBehavior("Arena Possessed Girl")]
    public static State ArenaPossessedGirl =>
        new(
            new Prioritize(
                new Follow(3.51f, 3, 15, cooldownMS: 0, followTimeMS: 5000, restTimeMS: 3000),
                new Wander(2.4f)
            ),
            new Shoot(24, count: 8, shootAngle: 45, cooldownMS: 600)
        );

    [CharacterBehavior("Arena Ghost Bride")]
    public static State ArenaGhostBride =>
        new(
            new LootDrop(
                LootTemplates.BasicDrop(0.005f),
                new ItemLoot("Potion of Speed", 0.3f, 0.01f),
                new ItemLoot("Potion of Wisdom", 0.3f, 0.01f),
                new ItemLoot("RogueST3", 0.008f, 0.01f)
            ),
            new ScaleHP(35),
            new State("Ini",
                new Prioritize(
                    new Follow(4.07f, 3, 8, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 4000),
                    new StayAwayFrom(2.96f, 4, 4, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Shoot(8, predictive: 0.9f, cooldownMS: 3000, targeted: true),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: -15, cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 165, cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 75, coolDownOffset: 300,
                    cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 255, coolDownOffset: 300,
                    cooldownMS: 1500),
                new HpLessTransition(0.75f, "ActivateBigDemon")
            ),
            new State("ActivateBigDemon",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new SetAltTexture(1),
                new Order(100, "Arena Statue Left", "Active"),
                new EntityNotWithinTransition("Attack1", "Arena Statue Left", 100)
            ),
            new State("Attack1",
                new SetAltTexture(0),
                new Prioritize(
                    new Follow(4.07f, 3, 8, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 4000),
                    new StayAwayFrom(2.96f, 4, 4, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Shoot(8, predictive: 0.9f, cooldownMS: 3000, targeted: true),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: -15, cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 165, cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 75, coolDownOffset: 300,
                    cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 255, coolDownOffset: 300,
                    cooldownMS: 1500),
                new HpLessTransition(0.5f, "ActivateWerewolf")
            ),
            new State("ActivateWerewolf",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new SetAltTexture(1),
                new Order(100, "Arena Statue Right", "Active"),
                new EntityNotWithinTransition("Attack2", "Arena Statue Right", 100)
            ),
            new State("Attack2",
                new SetAltTexture(0),
                new Prioritize(
                    new Follow(4.07f, 3, 8, cooldownMS: 0, followTimeMS: 3000, restTimeMS: 4000),
                    new StayAwayFrom(2.96f, 4, 4, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Shoot(8, predictive: 0.9f, cooldownMS: 3000, targeted: true),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: -15, cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 165, cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 75, coolDownOffset: 300,
                    cooldownMS: 1500),
                new Shoot(8, count: 2, shootAngle: 30, projectilePropsId: 1, fixedAngle: 255, coolDownOffset: 300,
                    cooldownMS: 1500)
            )
        );

    [CharacterBehavior("Arena Statue Right")]
    public static State ArenaStatueRight =>
        new(
            new ScaleHP(35),
            new State("Ini",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new SetAltTexture(1)
            ),
            new State("Active",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(0, "Active_fix")
            ),
            new State("Active_fix",
                new SetAltTexture(0),
                new Prioritize(
                    new Follow(4.62f, 2, 10, cooldownMS: 0, followTimeMS: 6000, restTimeMS: 3000),
                    new Orbit(4.07f, 3, 10, speedVariance: 0.33f, radiusVariance: 0.06f)
                ),
                new Shoot(8, predictive: 1, cooldownMS: 700, targeted: true),
                new Shoot(9, count: 2, shootAngle: 35, projectilePropsId: 1, predictive: 1, cooldownMS: 1500,
                    targeted: true),
                new HpLessTransition(0.75f, "Phase2")
            ),
            new State("Phase2",
                new Prioritize(
                    new Follow(4.62f, 2, 10, cooldownMS: 0, followTimeMS: 6000, restTimeMS: 3000),
                    new Orbit(4.07f, 3, 10, speedVariance: 0.33f, radiusVariance: 0.06f)
                ),
                new Shoot(8, predictive: 1, cooldownMS: 700, targeted: true),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 35, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 70, coolDownOffset: 200, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 105, coolDownOffset: 400, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 140, coolDownOffset: 600, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 175, coolDownOffset: 800, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 210, coolDownOffset: 1000, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 245, coolDownOffset: 1200, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 280, coolDownOffset: 1400, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 315, coolDownOffset: 1600, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 359, coolDownOffset: 1800, cooldownMS: 1500),
                new HpLessTransition(0.5f, "Active2")
            ),
            new State("Active2",
                new SetAltTexture(0),
                new Prioritize(
                    new Follow(4.62f, 2, 10, cooldownMS: 0, followTimeMS: 6000, restTimeMS: 3000),
                    new Orbit(4.07f, 3, 10, speedVariance: 0.33f, radiusVariance: 0.06f)
                ),
                new Shoot(8, predictive: 1, cooldownMS: 700, targeted: true),
                new Shoot(9, count: 2, shootAngle: 35, projectilePropsId: 1, predictive: 1, cooldownMS: 1500,
                    targeted: true),
                new HpLessTransition(0.25f, "Phase4")
            ),
            new State("Phase4",
                new Prioritize(
                    new Follow(4.62f, 2, 10, cooldownMS: 0, followTimeMS: 6000, restTimeMS: 3000),
                    new Orbit(4.07f, 3, 10, speedVariance: 0.33f, radiusVariance: 0.06f)
                ),
                new Shoot(8, predictive: 1, cooldownMS: 700, targeted: true),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 35, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 70, coolDownOffset: 200, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 105, coolDownOffset: 400, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 140, coolDownOffset: 600, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 175, coolDownOffset: 800, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 210, coolDownOffset: 1000, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 245, coolDownOffset: 1200, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 280, coolDownOffset: 1400, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 315, coolDownOffset: 1600, cooldownMS: 1500),
                new Shoot(9, projectilePropsId: 1, fixedAngle: 359, coolDownOffset: 1800, cooldownMS: 1500)
            )
        );

    [CharacterBehavior("Arena Statue Left")]
    public static State ArenaStatueLeft =>
        new(
            new ScaleHP(35),
            new State("Ini",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new SetAltTexture(1)
            ),
            new State("Active",
                new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
                new TimedTransition(0, "Active_fix")
            ),
            new State("Active_fix",
                new SetAltTexture(0),
                new ChangeSize(1, 200),
                new Prioritize(
                    new Follow(4.62f, 2, 10, cooldownMS: 0, followTimeMS: 6000, restTimeMS: 3000),
                    new Orbit(4.07f, 3, 10, speedVariance: 0.33f, radiusVariance: 0.06f)
                ),
                new Shoot(9, count: 2, shootAngle: 35, predictive: 0.7f, cooldownMS: 1000, targeted: true),
                new EntityWithinTransition("SpiralBlast", radius: 1),
                new TimedTransition(2000, "SpiralBlast")
            ),
            new State("SpiralBlast",
                new Shoot(24, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 45, coolDownOffset: 100, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 90, coolDownOffset: 200, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 135, coolDownOffset: 300, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 180, coolDownOffset: 400, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 225, coolDownOffset: 500, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 270, coolDownOffset: 600, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 315, coolDownOffset: 700, cooldownMS: 10000),
                new Shoot(24, coolDownOffset: 800, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 45, coolDownOffset: 900, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 90, coolDownOffset: 1000, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 135, coolDownOffset: 1100, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 180, coolDownOffset: 1200, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 225, coolDownOffset: 1300, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 270, coolDownOffset: 1400, cooldownMS: 10000),
                new Shoot(24, fixedAngle: 315, coolDownOffset: 1500, cooldownMS: 10000),
                new TimedTransition(1800, "Active")
            )
        );
}
