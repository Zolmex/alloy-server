using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Area 3 Controller")]
    public static State Area3Controller =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new DropPortalOnDeath("Haunted Cemetery Final Rest Portal"),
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
                new Taunt("Your prowess in battle is impressive... and most annoying. This round shall crush you.",
                    range: 15),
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
                new Order(100, "Arena 1 South Gate Spawner", "Stage 11"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 11"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 11"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 11"),
                new EntityWithinTransition("Check 1", "Arena Risen Warrior", 999)
            ),
            new State("Check 1",
                new EntitiesNotWithinTransition(100, "8", "Arena Risen Archer", "Arena Risen Mage",
                    "Arena Risen Brawler", "Arena Risen Warrior")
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
                new TimedTransition(100, "25")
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
                new Order(100, "Arena 1 South Gate Spawner", "Stage 12"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 12"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 12"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 12"),
                new EntityWithinTransition("Check 2", "Arena Risen Warrior", 999)
            ),
            new State("Check 2",
                new EntitiesNotWithinTransition(100, "28", "Arena Risen Archer", "Arena Risen Mage",
                    "Arena Risen Brawler", "Arena Risen Warrior")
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
                new TimedTransition(100, "45")
            ),
            new State("45",
                new SetAltTexture(1),
                new TimedTransition(100, "46")
            ),
            new State("46",
                new SetAltTexture(2),
                new TimedTransition(100, "47")
            ),
            new State("47",
                new SetAltTexture(0),
                new Order(100, "Arena 1 South Gate Spawner", "Stage 13"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 13"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 13"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 13"),
                new EntityWithinTransition("Check 3", "Arena Risen Warrior", 999)
            ),
            new State("Check 3",
                new EntitiesNotWithinTransition(100, "48", "Arena Risen Archer", "Arena Risen Mage",
                    "Arena Risen Brawler", "Arena Risen Warrior")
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
                new Order(100, "Arena 1 South Gate Spawner", "Stage 14"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 14"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 14"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 14"),
                new EntityWithinTransition("Check 4", "Arena Risen Warrior", 999)
            ),
            new State("Check 4",
                new EntitiesNotWithinTransition(100, "68", "Arena Risen Archer", "Arena Risen Mage",
                    "Arena Risen Brawler", "Arena Risen Warrior")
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
                new Order(100, "Arena 1 South Gate Spawner", "Stage 15"),
                new Order(100, "Arena 1 West Gate Spawner", "Stage 15"),
                new Order(100, "Arena 1 East Gate Spawner", "Stage 15"),
                new Order(100, "Arena 1 North Gate Spawner", "Stage 15"),
                new EntityWithinTransition("Check 5", "Arena Grave Caretaker", 999)
            ),
            new State("Check 5",
                new EntitiesNotWithinTransition(100, "88", "Arena Blue Flame", "Arena Grave Caretaker")
            ),
            new State("88",
                new Suicide()
            )
        );

    [CharacterBehavior("Arena Risen Brawler")]
    public static State ArenaRisenBrawler =>
        new(
            new Shoot(10, count: 3, shootAngle: 10, cooldownMS: 2000, targeted: true),
            new Prioritize(
                new Orbit(4.62f, 1, 14, speedVariance: 0.39f, radiusVariance: 0.07f),
                new Follow(4.07f, 7, 10, cooldownMS: 0)
            )
        );

    [CharacterBehavior("Arena Risen Warrior")]
    public static State ArenaRisenWarrior =>
        new(
            new Shoot(4, cooldownMS: 1200, targeted: true),
            new Prioritize(
                new Follow(5.74f, 1.2f, 10, cooldownMS: 0),
                new Orbit(2.96f, 3, 10, speedVariance: 0.22f, radiusVariance: 0.04f)
            )
        );

    [CharacterBehavior("Arena Risen Mage")]
    public static State ArenaRisenMage =>
        new(
            new Shoot(10, cooldownMS: 1000, targeted: true),
            new Prioritize(
                new Follow(5.74f, 7, 10, cooldownMS: 0),
                new Orbit(2.96f, 3, 10, speedVariance: 0.22f, radiusVariance: 0.04f)
            ),
            new HealGroup(7, "Hallowrena", 2500, 175)
        );

    [CharacterBehavior("Arena Risen Archer")]
    public static State ArenaRisenArcher =>
        new(
            new Shoot(10, count: 3, shootAngle: 33, cooldownMS: 3000, targeted: true),
            new Shoot(10, projectilePropsId: 1, cooldownMS: 1300, targeted: true),
            new Prioritize(
                new Orbit(2.96f, 6, 10, speedVariance: 0.22f, radiusVariance: 0.04f),
                new Follow(5.18f, 7, 10, cooldownMS: 0)
            )
        );

    [CharacterBehavior("Arena Blue Flame")]
    public static State ArenaBlueFlame =>
        new(
            new State("Ini",
                new Orbit(9.62f, 1.5f, 15, target: "Arena Grave Caretaker", speedVariance: 0.89f,
                    radiusVariance: 0.16f),
                new EntityWithinTransition("AttackPlayer", radius: 3)
            ),
            new State("AttackPlayer",
                new Charge(23.49f, 9, 2000),
                new EntityWithinTransition("Explode", radius: 1),
                new EntityWithinTransition("Follow", radius: 4)
            ),
            new State("Follow",
                new Follow(6.29f, 0.5f, 6, cooldownMS: 0),
                new EntityWithinTransition("Explode", radius: 1)
            ),
            new State("Explode",
                new Shoot(6, count: 10, shootAngle: 36, cooldownMS: 1000),
                new Suicide()
            )
        );

    [CharacterBehavior("Arena Grave Caretaker")]
    public static State ArenaGraveCaretaker =>
        new(
            new LootDrop(
                LootTemplates.BasicDrop(0.005f),
                new ItemLoot("RogueST2", 0.008f, 0.01f),
                new ItemLoot("Potion of Speed", 0.3f, 0.01f),
                new ItemLoot("Potion of Wisdom", 0.3f, 0.01f)
            ),
            new ScaleHP(35),
            new State("Ini",
                new Prioritize(
                    new StayAwayFrom(4.07f, 4, 4, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new Shoot(8, cooldownMS: 1000, targeted: true),
                new Shoot(8, count: 2, shootAngle: 45, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                new Spawn("Arena Blue Flame", cooldownMs: 1000, cooldownOffsetMs: 1000, maxSpawnsPerReset: 5),
                new TimedTransition(10000, "Circle")
            ),
            new State("Circle",
                new Orbit(5.18f, 3, 10, speedVariance: 0.44f, radiusVariance: 0.08f),
                new Shoot(8, count: 2, shootAngle: 45, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
                new Spawn("Arena Blue Flame", cooldownMs: 2000, cooldownOffsetMs: 2000, maxSpawnsPerReset: 5),
                new TimedTransition(8000, "Ini")
            )
        );
}
