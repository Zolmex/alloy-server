using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Great Coil Snake")]
    public static State GreatCoilSnake =>
        new(
            new DropPortalOnDeath("Forbidden Jungle Portal", 0.25f),
            new Prioritize(
                new StayCloseToSpawn(6.29f),
                new Wander(6.29f)
            ),
            new State("Waiting",
                new EntityWithinTransition("Attacking", radius: 15)
            ),
            new State("Attacking",
                new Shoot(10, coolDownOffset: 600, cooldownMS: 700, targeted: true),
                new Shoot(10, count: 10, shootAngle: 36, projectilePropsId: 1, cooldownMS: 2000, targeted: true),
                new TossObject("Great Snake Egg", 4, 0, cooldownMS: 5000),
                new TossObject("Great Snake Egg", 4, 90, cooldownMS: 5000, cooldownOffsetMS: 600),
                new TossObject("Great Snake Egg", 4, 180, cooldownMS: 5000, cooldownOffsetMS: 1200),
                new TossObject("Great Snake Egg", 4, 270, cooldownMS: 5000, cooldownOffsetMS: 1800),
                new EntityNotWithinTransition("Waiting", radius: 30)
            )
        );

    [CharacterBehavior("Great Snake Egg")]
    public static State GreatSnakeEgg =>
        new(
            new TransformOnDeath("Great Temple Snake", max: 2),
            new State("Wait",
                new TimedTransition(2500, "Explode"),
                new EntityWithinTransition("Explode", radius: 2)
            ),
            new State("Explode",
                new Suicide()
            )
        );

    [CharacterBehavior("Great Temple Snake")]
    public static State GreatTempleSnake =>
        new(
            new Prioritize(
                new Follow(9.06f, 6, 10, cooldownMS: 0),
                new Wander(6.29f)
            ),
            new Shoot(10, count: 2, shootAngle: 7, cooldownMS: 1000, targeted: true),
            new Shoot(10, count: 6, shootAngle: 60, projectilePropsId: 1, coolDownOffset: 600, cooldownMS: 2000,
                targeted: true)
        );

    [CharacterBehavior("Mask Shaman")]
    public static State MaskShaman =>
        new(
            new HealGroup(8, "Jungle Men", 2000),
            new Shoot(7, count: 8, shootAngle: 45, cooldownMS: 1500, targeted: true),
            new State("Around The Fire",
                new Orbit(2.96f, 3, 10, "Jungle Fire"),
                new EntityNotWithinTransition("Wandering", "Jungle Fire", 5)
            ),
            new State("Wandering",
                new Wander(2.96f)
            )
        );

    [CharacterBehavior("Mask Warrior")]
    public static State MaskWarrior =>
        new(
            new Prioritize(
                new Protect(2.4f, "Mask Shaman", protectionRange: 2, reprotectRange: 1),
                new Wander(2.4f)
            ),
            new Shoot(7, count: 8, shootAngle: 45, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Mask Hunter")]
    public static State MaskHunter =>
        new(
            new Prioritize(
                new Follow(5.18f, 1, 8, cooldownMS: 0),
                new Wander(3.51f)
            ),
            new Shoot(8, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Basilisk")]
    public static State Basilisk =>
        new(
            new Prioritize(
                new Follow(4.07f, 1, 6, cooldownMS: 0),
                new Wander(3.51f)
            ),
            new Shoot(6, cooldownMS: 750, targeted: true),
            new Shoot(6, projectilePropsId: 1, cooldownMS: 750, targeted: true),
            new Shoot(6, projectilePropsId: 2, cooldownMS: 750, targeted: true),
            new Shoot(6, projectilePropsId: 3, cooldownMS: 750, targeted: true)
        );

    [CharacterBehavior("Basilisk Baby")]
    public static State BasiliskBaby =>
        new(
            new Prioritize(
                new Protect(2.96f, "Basilisk", 8, 5, 4),
                new Wander(2.4f)
            ),
            new Shoot(7, cooldownMS: 750, targeted: true)
        );

    [CharacterBehavior("Totem Spirit")]
    public static State TotemSpirit =>
        new(
            new Prioritize(
                new StayCloseToSpawn(3.51f, 3),
                new Wander(2.96f)
            ),
            new Shoot(8, cooldownMS: 750, targeted: true)
        );

    [CharacterBehavior("Jungle Totem")]
    public static State JungleTotem =>
        new(
            new LootDrop(
                LootTemplates.BasicDrop(0.01f)
            ),
            new Spawn("Totem Spirit", maxSpawnsPerReset: 3),
            new Shoot(9, count: 9, shootAngle: 15, cooldownMS: 1500, targeted: true)
        );

    [CharacterBehavior("Boss Totem")]
    public static State BossTotem =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invincible),
            new State("Idle"),
            new State("Fire!",
                new Shoot(10, count: 6, shootAngle: 60, cooldownMS: 400),
                new EntityNotWithinTransition("Idle", "Mixcoatl the Masked God", 40),
                new TimedTransition(4000, "Idle")
            )
        );

    [CharacterBehavior("Jungle Fire")]
    public static State JungleFire =>
        new(
            new State("Idle",
                new EntityWithinTransition("Burning", radius: 7)
            ),
            new State("Burning",
                new Shoot(1, cooldownMS: 1000),
                new Shoot(7, projectilePropsId: 1, coolDownOffset: 500, cooldownMS: 1000, targeted: true),
                new Shoot(7, projectilePropsId: 1, coolDownOffset: 600, cooldownMS: 1000, targeted: true),
                new Shoot(7, projectilePropsId: 1, coolDownOffset: 700, cooldownMS: 1000, targeted: true),
                new Shoot(7, projectilePropsId: 1, coolDownOffset: 800, cooldownMS: 1000, targeted: true),
                new EntityNotWithinTransition("Idle", radius: 9)
            )
        );

    [CharacterBehavior("Mixcoatl the Masked God")]
    public static State MixcoatlTheMaskedGod =>
        new(
            new LootDrop(
                LootTemplates.BasicDrop(0.005f),
                new ItemLoot("Potion of Vitality", 1, 0.005f),
                new ItemLoot("Robe of the Tlatoani", 0.02f, 0.01f),
                new ItemLoot("Cracked Crystal Skull", 0.02f, 0.01f),
                new ItemLoot("Staff of the Crystal Serpent", 0.02f, 0.01f),
                new ItemLoot("Crystal Bone Ring", 0.02f, 0.01f)
            ),
            new DropPortalOnDeath("Realm Portal"),
            new ScaleHP(20),
            new State("Idle",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Wander(3.51f),
                new EntityWithinTransition("Mask Change", radius: 10)
            ),
            new State("Mask Change",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new ReturnToSpawn(11.84f),
                new SetAltTexture(3, 6, 200),
                new TimedTransition(1000, "Spiral")
            ),
            new State("Spiral",
                new ReturnToSpawn(11.84f),
                new SetAltTexture(6),
                new Shoot(20, count: 3, shootAngle: 5, projectilePropsId: 1, rotateAngle: 45, coolDownOffset: 200,
                    cooldownMS: 200),
                new Shoot(20, count: 3, shootAngle: 5, projectilePropsId: 1, rotateAngle: 45, coolDownOffset: 1200,
                    cooldownMS: 200),
                new TimedTransition(4000, "Powerwaves")
            ),
            new State("Powerwaves",
                new Order(50, "Boss Totem", "Fire!"),
                new SetAltTexture(1),
                new Shoot(20, count: 8, shootAngle: 45, cooldownMS: 400),
                new TimedTransition(5000, "Charge")
            ),
            new State("Charge",
                new Order(50, "Boss Totem", "Fire!"),
                new Prioritize(
                    new Follow(3.51f, 1, cooldownMS: 0),
                    new Wander(3.51f)
                ),
                new Shoot(20, count: 8, shootAngle: 45, cooldownMS: 400),
                new Shoot(12, projectilePropsId: 2, cooldownMS: 2000, targeted: true),
                new TimedTransition(8000, "Spiral")
            )
        );
}
