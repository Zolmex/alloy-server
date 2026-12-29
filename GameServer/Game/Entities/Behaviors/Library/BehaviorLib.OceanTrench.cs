using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Coral Gift")]
    public static State CoralGift =>
        new(
            new LootDrop(
                new ItemLoot("Coral Juice", 0.3f, 0.01f),
                new ItemLoot("Potion of Mana", 0.04f, 0.01f),
                new ItemLoot("Coral Bow", 0.01f, 0.01f),
                new ItemLoot("Coral Venom Trap", 0.012f, 0.01f),
                new ItemLoot("Wine Cellar Incantation", 0.02f, 0.01f),
                new ItemLoot("Coral Silk Armor", 0.04f, 0.01f),
                new ItemLoot("Coral Ring", 0.04f, 0.01f)
            ),
            new State("Texture1",
                new SetAltTexture(1),
                new TimedTransition(500, "Texture2")
            ),
            new State("Texture2",
                new SetAltTexture(2),
                new TimedTransition(500, "Texture0")
            ),
            new State("Texture0",
                new SetAltTexture(0),
                new TimedTransition(500, "Texture1")
            )
        );

    [CharacterBehavior("Coral Bomb Big")]
    public static State CoralBombBig =>
        new(
            new State("Spawning",
                new TossObject("Coral Bomb Small", 1, 30, cooldownMS: 500),
                new TossObject("Coral Bomb Small", 1, 90, cooldownMS: 500),
                new TossObject("Coral Bomb Small", 1, 150, cooldownMS: 500),
                new TossObject("Coral Bomb Small", 1, 210, cooldownMS: 500),
                new TossObject("Coral Bomb Small", 1, 270, cooldownMS: 500),
                new TossObject("Coral Bomb Small", 1, 330, cooldownMS: 500),
                new TimedTransition(500, "Attack")
            ),
            new State("Attack",
                new Shoot(4.4f, count: 5, shootAngle: 70, fixedAngle: -140, cooldownMS: 1000),
                new Suicide()
            )
        );

    [CharacterBehavior("Coral Bomb Small")]
    public static State CoralBombSmall =>
        new(
            new Shoot(3.8f, count: 5, shootAngle: 70, fixedAngle: -140, cooldownMS: 1000),
            new Suicide()
        );

    [CharacterBehavior("Deep Sea Beast")]
    public static State DeepSeaBeast =>
        new(
            new ChangeSize(11, 100),
            new Prioritize(
                new StayCloseToSpawn(1.85f, 2),
                new Follow(1.85f, 1, 4, cooldownMS: 0)
            ),
            new Shoot(1.8f, cooldownMS: 1000, targeted: true),
            new Shoot(2.5f, projectilePropsId: 1, cooldownMS: 1000, targeted: true),
            new Shoot(3.3f, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
            new Shoot(4.2f, projectilePropsId: 3, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Thessal the Mermaid Goddess")]
    public static State ThessalTheMermaidGoddess =>
        new(
            new DropPortalOnDeath("Realm Portal"),
            new LootDrop(
                new ItemLoot("Coral Bow", 0.01f, 0.01f),
                new ItemLoot("Coral Venom Trap", 0.0013f, 0.01f),
                new ItemLoot("Coral Silk Armor", 0.01f, 0.01f),
                new ItemLoot("Coral Ring", 0.01f, 0.01f),
                new ItemLoot("Ocean Trench Key", 0.01f, 0.01f),
                new ItemLoot("Potion of Mana", 1, 0.02f),
                new ItemLoot("Potion of Wisdom", 0.5f, 0.02f),
                LootTemplates.BasicDrop(0.005f)
            ),
            new ScaleHP(20),
            new TransformOnDeath("Thessal the Mermaid Goddess Wounded", probability: 0.1f),
            new TransformOnDeath("Thessal Dropper"),
            new State("Start",
                new Prioritize(
                    new Follow(2.4f, 2, 10, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new EntityNotWithinTransition("Spawning Deep", "Deep Sea Beast", 20),
                new HpLessTransition(1, "Attack1")
            ),
            new State("Main",
                new Prioritize(
                    new Follow(2.4f, 2, 10, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new TimedTransition(100, "Attack1")
            ),
            new State("Main 2",
                new Prioritize(
                    new Follow(2.4f, 2, 10, cooldownMS: 0),
                    new Wander(2.4f)
                ),
                new TimedTransition(100, "Attack2")
            ),
            new State("Spawning Bomb",
                new TossObject("Coral Bomb Big", 5, 45, cooldownMS: 1000),
                new TossObject("Coral Bomb Big", 5, 135, cooldownMS: 1000),
                new TossObject("Coral Bomb Big", 5, 225, cooldownMS: 1000),
                new TossObject("Coral Bomb Big", 5, 315, cooldownMS: 1000),
                new TimedTransition(1000, "Main")
            ),
            new State("Spawning Bomb Attack2",
                new TossObject("Coral Bomb Big", 5, 45, cooldownMS: 1000),
                new TossObject("Coral Bomb Big", 5, 135, cooldownMS: 1000),
                new TossObject("Coral Bomb Big", 5, 225, cooldownMS: 1000),
                new TossObject("Coral Bomb Big", 5, 315, cooldownMS: 1000),
                new TimedTransition(1000, "Attack2")
            ),
            new State("Spawning Deep",
                new TossObject("Deep Sea Beast", 14, 0, cooldownMS: 1000),
                new TossObject("Deep Sea Beast", 14, 90, cooldownMS: 1000),
                new TossObject("Deep Sea Beast", 14, 180, cooldownMS: 1000),
                new TossObject("Deep Sea Beast", 14, 270, cooldownMS: 1000),
                new TimedTransition(1000, "Start")
            ),
            new State("Attack1",
                new HpLessTransition(0.5f, "Attack2"),
                new TimedTransition(3000, true, "Yellow Wall"),
                new TimedTransition(3000, true, "Super Trident"),
                new TimedTransition(3000, true, "Thunder Swirl"),
                new TimedTransition(3000, true, "Spawning Bomb")
            ),
            new State("Thunder Swirl",
                new Shoot(8.8f, count: 8, shootAngle: 45, cooldownMS: 1000, targeted: true),
                new TimedTransition(500, "Thunder Swirl 2")
            ),
            new State("Thunder Swirl 2",
                new Shoot(8.8f, count: 8, shootAngle: 45, cooldownMS: 1000, targeted: true),
                new TossObject("Coral Bomb Big", 5, cooldownMS: 1000),
                new TimedTransition(500, "Thunder Swirl 3")
            ),
            new State("Thunder Swirl 3",
                new Shoot(8.8f, count: 8, shootAngle: 45, cooldownMS: 1000, targeted: true),
                new TimedTransition(100, "Main")
            ),
            new State("Thunder Swirl Attack2",
                new Shoot(8.8f, count: 16, shootAngle: 22, cooldownMS: 1000, targeted: true),
                new TimedTransition(500, "Thunder Swirl 2 Attack2")
            ),
            new State("Thunder Swirl 2 Attack2",
                new Shoot(8.8f, count: 16, shootAngle: 22, cooldownMS: 1000, targeted: true),
                new TossObject("Coral Bomb Big", 5, cooldownMS: 1000),
                new TimedTransition(500, "Thunder Swirl 3 Attack2")
            ),
            new State("Thunder Swirl 3 Attack2",
                new Shoot(8.8f, count: 16, shootAngle: 22, cooldownMS: 1000, targeted: true),
                new TimedTransition(100, "Main 2")
            ),
            new State("Super Trident",
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 90, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 180, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 270, cooldownMS: 1000,
                    targeted: true),
                new TossObject("Coral Bomb Big", 5, cooldownMS: 1000),
                new TimedTransition(250, "Super Trident 2")
            ),
            new State("Super Trident 2",
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 45, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 135, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 225, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 315, cooldownMS: 1000,
                    targeted: true),
                new TossObject("Coral Bomb Big", 5, cooldownMS: 1000),
                new TimedTransition(100, "Main")
            ),
            new State("Super Trident Attack2",
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 90, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 180, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 270, cooldownMS: 1000,
                    targeted: true),
                new TossObject("Coral Bomb Big", 5, cooldownMS: 1000),
                new TimedTransition(250, "Super Trident 2 Attack2")
            ),
            new State("Super Trident 2 Attack2",
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 45, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 135, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 225, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 315, cooldownMS: 1000,
                    targeted: true),
                new TimedTransition(250, "Super Trident 3 Attack2")
            ),
            new State("Super Trident 3 Attack2",
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, cooldownMS: 1000, targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 90, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 180, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 270, cooldownMS: 1000,
                    targeted: true),
                new TossObject("Coral Bomb Big", 5, cooldownMS: 1000),
                new TimedTransition(250, "Super Trident 4 Attack2")
            ),
            new State("Super Trident 4 Attack2",
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 45, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 135, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 225, cooldownMS: 1000,
                    targeted: true),
                new Shoot(21, count: 2, shootAngle: 25, projectilePropsId: 2, angleOffset: 315, cooldownMS: 1000,
                    targeted: true),
                new TimedTransition(100, "Main 2")
            ),
            new State("Yellow Wall",
                new Flash(0xFFFF00, 0.1, 15),
                new StayCloseToSpawn(2.4f, 1),
                new Shoot(18, count: 30, shootAngle: 12, projectilePropsId: 3, cooldownMS: 1000),
                new TimedTransition(500, "Yellow Wall 2")
            ),
            new State("Yellow Wall 2",
                new Flash(0xFFFF00, 0.1, 15),
                new Shoot(18, count: 30, shootAngle: 12, projectilePropsId: 3, cooldownMS: 1000),
                new TimedTransition(500, "Yellow Wall 3")
            ),
            new State("Yellow Wall 3",
                new Flash(0xFFFF00, 0.1, 15),
                new Shoot(18, count: 30, shootAngle: 12, projectilePropsId: 3, cooldownMS: 1000),
                new TimedTransition(100, "Main")
            ),
            new State("Yellow Wall Attack2",
                new Flash(0xFFFF00, 0.1, 15),
                new StayCloseToSpawn(2.4f, 1),
                new Shoot(18, count: 30, shootAngle: 12, projectilePropsId: 3, cooldownMS: 1000),
                new TimedTransition(500, "Yellow Wall 2 Attack2")
            ),
            new State("Yellow Wall 2 Attack2",
                new Flash(0xFFFF00, 0.1, 15),
                new Shoot(18, count: 30, shootAngle: 12, projectilePropsId: 3, cooldownMS: 1000),
                new TimedTransition(500, "Yellow Wall 3 Attack2")
            ),
            new State("Yellow Wall 3 Attack2",
                new Flash(0xFFFF00, 0.1, 15),
                new Shoot(18, count: 30, shootAngle: 12, projectilePropsId: 3, cooldownMS: 1000),
                new TimedTransition(100, "Main 2")
            ),
            new State("Attack2",
                new TimedTransition(500, true, "Yellow Wall Attack2"),
                new TimedTransition(500, true, "Super Trident Attack2"),
                new TimedTransition(500, true, "Thunder Swirl Attack2"),
                new TimedTransition(500, true, "Spawning Bomb")
            )
        );

    [CharacterBehavior("Thessal Dropper")]
    public static State ThessalDropper =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new TransformOnDeath("Ocean Vent"),
            new State("Idle",
                new EntityNotWithinTransition("Suicide", "Thessal the Mermaid Goddess", 100)
            ),
            new State("Suicide",
                new Suicide()
            )
        );

    [CharacterBehavior("Thessal the Mermaid Goddess Wounded")]
    public static State ThessalTheMermaidGoddessWounded =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new Taunt("Is King Alexander alive?", range: 15),
            new PlayerTextTransition("Prize", "He lives and reigns and conquers the world"),
            new PlayerTextTransition("Prize", "He lives and reigns and conquers the world."),
            new TimedTransition(12000, "Fail"),
            new State("Texture1",
                new SetAltTexture(1),
                new TimedTransition(250, "Texture2")
            ),
            new State("Texture2",
                new SetAltTexture(0),
                new TimedTransition(250, "Texture1")
            ),
            new State("Prize",
                new Taunt("Thank you kind sailor.", range: 15),
                new TossObject("Coral Gift", 5, 45, cooldownMS: 1000),
                new TossObject("Coral Gift", 5, 135, cooldownMS: 1000),
                new TossObject("Coral Gift", 5, 235, cooldownMS: 1000),
                new TimedTransition(100, "Suicide")
            ),
            new State("Fail",
                new Taunt("You speak LIES!!", range: 15),
                new TimedTransition(0, "Suicide")
            ),
            new State("Suicide",
                new Suicide()
            )
        );

    [CharacterBehavior("Fishman Warrior")]
    public static State FishmanWarrior =>
        new(
            new State("Start",
                new Follow(4.07f, 2, 9, cooldownMS: 0),
                new Orbit(6.29f, 5, 9, speedVariance: 0.56f, radiusVariance: 0.1f),
                new Shoot(9, count: 3, shootAngle: 10, cooldownMS: 500, targeted: true),
                new Shoot(9, count: 6, shootAngle: 60, projectilePropsId: 2, fixedAngle: 30, cooldownMS: 2000),
                new EntityNotWithinTransition("Range Shoot", radius: 9)
            ),
            new State("Range Shoot",
                new Prioritize(
                    new StayCloseToSpawn(1.85f, 3),
                    new Wander(2.4f)
                ),
                new Shoot(12, projectilePropsId: 1, coolDownOffset: 250, cooldownMS: 1000, targeted: true),
                new EntityWithinTransition("Start", radius: 9)
            )
        );

    [CharacterBehavior("Fishman")]
    public static State Fishman =>
        new(
            new Follow(4.62f, 1, 9, cooldownMS: 0),
            new Shoot(9, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
            new Shoot(9, coolDownOffset: 250, cooldownMS: 1000, targeted: true),
            new Shoot(9, count: 3, shootAngle: 10, coolDownOffset: 500, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Sea Mare")]
    public static State SeaMare =>
        new(
            new Prioritize(
                new Charge(11.84f, 8, 4000),
                new Wander(2.96f)
            ),
            new State("Shoot 1",
                new Shoot(9, count: 3, shootAngle: 120, projectilePropsId: 1, cooldownMS: 500, targeted: true),
                new TimedTransition(5000, "Shoot 2")
            ),
            new State("Shoot 2",
                new Shoot(10, count: 8, shootAngle: 10, coolDownOffset: 500, cooldownMS: 1000, targeted: true),
                new Shoot(10, count: 8, shootAngle: 10, angleOffset: 45, coolDownOffset: 1000, cooldownMS: 1000,
                    targeted: true),
                new Shoot(10, count: 8, shootAngle: 10, angleOffset: 135, coolDownOffset: 1500, cooldownMS: 1000,
                    targeted: true),
                new TimedTransition(3000, "Shoot 1")
            )
        );

    [CharacterBehavior("Sea Horse")]
    public static State SeaHorse =>
        new(
            new Prioritize(
                new Orbit(1.85f, 2, 10, target: "Sea Mare", speedVariance: 0.11f, radiusVariance: 0.02f),
                new Wander(1.85f)
            ),
            new State("Shoot 1",
                new Shoot(9, coolDownOffset: 250, cooldownMS: 1000, targeted: true),
                new Shoot(9, count: 2, shootAngle: 5, coolDownOffset: 500, cooldownMS: 1000, targeted: true),
                new Shoot(9, count: 3, shootAngle: 5, coolDownOffset: 750, cooldownMS: 1000, targeted: true)
            )
        );

    [CharacterBehavior("Giant Squid")]
    public static State GiantSquid =>
        new(
            new Shoot(10, cooldownMS: 200, targeted: true),
            new Follow(5.18f, 1, 12, cooldownMS: 0),
            new State("Toss",
                new TossObject("Ink Bubble", 5, cooldownMS: 1000),
                new TimedTransition(100, "Toss 2")
            ),
            new State("Toss 2",
                new TossObject("Ink Bubble", 5, cooldownMS: 1000),
                new TimedTransition(100, "Attack 1")
            ),
            new State("Attack 1",
                new Shoot(10, count: 4, shootAngle: 15, projectilePropsId: 1, cooldownMS: 250, targeted: true),
                new TimedTransition(20000, "Toss")
            )
        );

    [CharacterBehavior("Ink Bubble")]
    public static State InkBubble =>
        new(
            new Shoot(10, cooldownMS: 200, targeted: true)
        );

    [CharacterBehavior("Sea Slurp Home")]
    public static State SeaSlurpHome =>
        new(
            new Spawn("Grey Sea Slurp", maxSpawnsPerReset: 4, minSpawnCount: 4, maxSpawnCount: 4)
        );

    [CharacterBehavior("Grey Sea Slurp")]
    public static State GreySeaSlurp =>
        new(
            new StayCloseToSpawn(3.51f, 10),
            new State("Shoot and Move",
                new Prioritize(
                    new Follow(2.4f, 4, 10, cooldownMS: 0),
                    new Wander(1.85f)
                ),
                new Shoot(8, cooldownMS: 300, targeted: true),
                new TimedTransition(900, "Wall Shoot")
            ),
            new State("Wall Shoot",
                new Shoot(8, count: 6, shootAngle: 60, projectilePropsId: 1, fixedAngle: 32, cooldownMS: 750),
                new TimedTransition(1500, "Shoot and Move")
            )
        );
}
