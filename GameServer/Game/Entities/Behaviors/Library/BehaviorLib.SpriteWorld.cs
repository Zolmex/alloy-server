using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("Native Fire Sprite")]
    public static State NativeFireSprite =>
        new(
            new LootDrop(
                new TierLoot(5, ItemType.Weapon, 0.02f, 0.01f),
                new ItemLoot("Magic Potion", 0.05f, 0.01f)
            ),
            new Prioritize(
                new StayAbove(2.96f, 95),
                new Wander(2.96f)
            ),
            new Shoot(10, count: 2, shootAngle: 7, cooldownMS: 300, targeted: true)
        );

    [CharacterBehavior("Native Ice Sprite")]
    public static State NativeIceSprite =>
        new(
            new LootDrop(
                new TierLoot(2, ItemType.Ability, 0.04f, 0.01f),
                new ItemLoot("Magic Potion", 0.05f, 0.01f)
            ),
            new Prioritize(
                new StayAbove(2.96f, 105),
                new Wander(2.96f)
            ),
            new Shoot(10, count: 3, shootAngle: 7, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Native Magic Sprite")]
    public static State NativeMagicSprite =>
        new(
            new LootDrop(
                new TierLoot(6, ItemType.Armor, 0.01f, 0.01f),
                new ItemLoot("Magic Potion", 0.05f, 0.01f)
            ),
            new Prioritize(
                new StayAbove(2.96f, 115),
                new Wander(2.96f)
            ),
            new Shoot(10, count: 4, shootAngle: 7, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Native Nature Sprite")]
    public static State NativeNatureSprite =>
        new(
            new LootDrop(
                new ItemLoot("Magic Potion", 0.015f, 0.01f),
                new ItemLoot("Sprite Wand", 0.015f, 0.01f),
                new ItemLoot("Ring of Greater Magic", 0.01f, 0.01f)
            ),
            new Shoot(10, count: 5, shootAngle: 7, cooldownMS: 1000, targeted: true),
            new Wander(4.07f)
        );

    [CharacterBehavior("Native Darkness Sprite")]
    public static State NativeDarknessSprite =>
        new(
            new LootDrop(
                new ItemLoot("Health Potion", 0.015f, 0.01f),
                new ItemLoot("Ring of Dexterity", 0.01f, 0.01f)
            ),
            new Shoot(10, count: 5, shootAngle: 7, cooldownMS: 1000, targeted: true),
            new Wander(4.07f)
        );

    [CharacterBehavior("Native Sprite God")]
    public static State NativeSpriteGod =>
        new(
            new LootDrop(
                new TierLoot(6, ItemType.Weapon, 0.02f, 0.01f),
                new TierLoot(7, ItemType.Weapon, 0.01f, 0.01f),
                new TierLoot(8, ItemType.Weapon, 0.005f, 0.01f),
                new TierLoot(7, ItemType.Armor, 0.02f, 0.01f),
                new TierLoot(8, ItemType.Armor, 0.01f, 0.01f),
                new TierLoot(9, ItemType.Armor, 0.005f, 0.01f),
                new TierLoot(4, ItemType.Ring, 0.01f, 0.01f),
                new TierLoot(4, ItemType.Ability, 0.01f, 0.01f),
                new ItemLoot("Potion of Attack", 0.02f, 0.01f)
            ),
            new Prioritize(
                new StayAbove(2.96f, 200),
                new Wander(2.96f)
            ),
            new Shoot(12, count: 4, shootAngle: 10, cooldownMS: 1000, targeted: true),
            new Shoot(12, projectilePropsId: 1, predictive: 1, cooldownMS: 1000, targeted: true)
        );

    [CharacterBehavior("Limon the Sprite God")]
    public static State LimonTheSpriteGod =>
        new(
            new DropPortalOnDeath("Realm Portal"),
            new LootDrop(
                new ItemLoot("Potion of Dexterity", 1, 0.01f),
                new ItemLoot("Sprite World Key", 0.1f, 0.01f),
                new ItemLoot("Potion of Defense", 1, 0.01f),
                new ItemLoot("Sprite Wand", 0.01f, 0.01f),
                new ItemLoot("Cloak of the Planewalker", 0.009f, 0.01f),
                new ItemLoot("Staff of Extreme Prejudice", 0.009f, 0.01f),
                new TierLoot(5, ItemType.Ring, 0.12f, 0.01f),
                new TierLoot(12, ItemType.Armor, 0.12f, 0.01f),
                new TierLoot(5, ItemType.Ability, 0.07f, 0.01f)
            ),
            new ScaleHP(20),
            new State("start_the_fun",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("begin_teleport1", radius: 11)
            ),
            new State("begin_teleport1",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new Prioritize(
                    new StayCloseToSpawn(3.51f, 7),
                    new Wander(3.51f)
                ),
                new Flash(0x00FF00, 0.25, 8),
                new TimedTransition(2000, "teleport1")
            ),
            new State("teleport1",
                new Prioritize(
                    new StayCloseToSpawn(9.62f, 7),
                    new Follow(34.04f, 2, 10, cooldownMS: 0),
                    new Follow(2.4f, 0.2f, 10, cooldownMS: 0)
                ),
                new TimedTransition(300, "circle_player")
            ),
            new State("circle_player",
                new Shoot(12, count: 2, shootAngle: 10, angleOffset: 0.7f, predictive: 0.4f, cooldownMS: 400,
                    targeted: true),
                new Shoot(12, count: 2, shootAngle: 180, angleOffset: 0.7f, predictive: 0.4f, cooldownMS: 400,
                    targeted: true),
                new Prioritize(
                    new StayCloseToSpawn(7.96f, 7),
                    new Orbit(3, 4, 5, speedVariance: 0.3f, radiusVariance: 0.3f),
                    new Follow(34.04f, 2, 10, cooldownMS: 0),
                    new Follow(2.4f, 0.2f, 10, cooldownMS: 0)
                ),
                new State("check_if_not_moving",
                    new NotMovingTransition("boom", 500)
                ),
                new State("boom",
                    new Shoot(8, count: 18, shootAngle: 20, angleOffset: 0.4f, predictive: 0.4f, cooldownMS: 1500,
                        targeted: true),
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                    new TimedTransition(1000, "check_if_not_moving")
                ),
                new TimedTransition(10000, "set_up_the_box")
            ),
            new State("set_up_the_box",
                new TossObject("Limon Element 1", 9.5f, 315, cooldownMS: 1000000),
                new TossObject("Limon Element 2", 9.5f, 225, cooldownMS: 1000000),
                new TossObject("Limon Element 3", 9.5f, 135, cooldownMS: 1000000),
                new TossObject("Limon Element 4", 9.5f, 45, cooldownMS: 1000000),
                new TossObject("Limon Element 1", 14, 315, cooldownMS: 1000000),
                new TossObject("Limon Element 2", 14, 225, cooldownMS: 1000000),
                new TossObject("Limon Element 3", 14, 135, cooldownMS: 1000000),
                new TossObject("Limon Element 4", 14, 45, cooldownMS: 1000000),
                new State("shielded1",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 1500),
                    new Shoot(12, predictive: 0.1f, cooldownMS: 1000, targeted: true),
                    new Shoot(2, count: 3, shootAngle: 120, angleOffset: 0.3f, predictive: 0.1f, cooldownMS: 500,
                        targeted: true),
                    new TimedTransition(1500, "shielded2")
                ),
                new State("shielded2",
                    new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable, 0),
                    new Shoot(12, count: 3, shootAngle: 120, angleOffset: 0.3f, predictive: 0.2f, cooldownMS: 800,
                        targeted: true),
                    new TimedTransition(3500, "shielded1")
                ),
                new TimedTransition(20000, "Summon_the_sprites")
            ),
            new State("Summon_the_sprites",
                new Prioritize(
                    new StayCloseToSpawn(3.51f, 8),
                    new Wander(3.51f)
                ),
                new ConditionEffectBehavior(ConditionEffectIndex.Armored),
                new Shoot(8, count: 3, shootAngle: 15, cooldownMS: 1300, targeted: true),
                new Spawn("Magic Sprite", cooldownMs: 500, cooldownOffsetMs: 500, maxSpawnsPerReset: 2),
                new Spawn("Ice Sprite", cooldownMs: 500, cooldownOffsetMs: 500, maxSpawnsPerReset: 1),
                new TimedTransition(11000, "begin_teleport1"),
                new HpLessTransition(0.2f, "begin_teleport1")
            )
        );

    [CharacterBehavior("Limon Element 1")]
    public static State LimonElement1 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new EntityNotWithinTransition("Suicide", "Limon the Sprite God", 999),
            new State("Setup",
                new TimedTransition(2000, "Attacking1")
            ),
            new State("Attacking1",
                new Shoot(999, fixedAngle: 180, cooldownMS: 300),
                new Shoot(999, fixedAngle: 90, cooldownMS: 300),
                new TimedTransition(6000, "Attacking2")
            ),
            new State("Attacking2",
                new Shoot(999, fixedAngle: 180, cooldownMS: 300),
                new Shoot(999, fixedAngle: 90, cooldownMS: 300),
                new Shoot(999, fixedAngle: 135, cooldownMS: 300),
                new TimedTransition(6000, "Attacking3")
            ),
            new State("Attacking3",
                new Shoot(999, fixedAngle: 180, cooldownMS: 300),
                new Shoot(999, fixedAngle: 90, cooldownMS: 300),
                new TimedTransition(6000, "Setup")
            ),
            new State("Suicide",
                new Suicide()
            ),
            new Decay(20000)
        );

    [CharacterBehavior("Limon Element 2")]
    public static State LimonElement2 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new EntityNotWithinTransition("Suicide", "Limon the Sprite God", 999),
            new State("Setup",
                new TimedTransition(2000, "Attacking1")
            ),
            new State("Attacking1",
                new Shoot(999, fixedAngle: 90, cooldownMS: 300),
                new Shoot(999, cooldownMS: 300),
                new TimedTransition(6000, "Attacking2")
            ),
            new State("Attacking2",
                new Shoot(999, fixedAngle: 90, cooldownMS: 300),
                new Shoot(999, cooldownMS: 300),
                new Shoot(999, fixedAngle: 45, cooldownMS: 300),
                new TimedTransition(6000, "Attacking3")
            ),
            new State("Attacking3",
                new Shoot(999, fixedAngle: 90, cooldownMS: 300),
                new Shoot(999, cooldownMS: 300),
                new TimedTransition(6000, "Setup")
            ),
            new State("Suicide",
                new Suicide()
            ),
            new Decay(20000)
        );

    [CharacterBehavior("Limon Element 3")]
    public static State LimonElement3 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new EntityNotWithinTransition("Suicide", "Limon the Sprite God", 999),
            new State("Setup",
                new TimedTransition(2000, "Attacking1")
            ),
            new State("Attacking1",
                new Shoot(999, cooldownMS: 300),
                new Shoot(999, fixedAngle: 270, cooldownMS: 300),
                new TimedTransition(6000, "Attacking2")
            ),
            new State("Attacking2",
                new Shoot(999, cooldownMS: 300),
                new Shoot(999, fixedAngle: 270, cooldownMS: 300),
                new Shoot(999, fixedAngle: 315, cooldownMS: 300),
                new TimedTransition(6000, "Attacking3")
            ),
            new State("Attacking3",
                new Shoot(999, cooldownMS: 300),
                new Shoot(999, fixedAngle: 270, cooldownMS: 300),
                new TimedTransition(6000, "Setup")
            ),
            new State("Suicide",
                new Suicide()
            ),
            new Decay(20000)
        );

    [CharacterBehavior("Limon Element 4")]
    public static State LimonElement4 =>
        new(
            new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
            new EntityNotWithinTransition("Suicide", "Limon the Sprite God", 999),
            new State("Setup",
                new TimedTransition(2000, "Attacking1")
            ),
            new State("Attacking1",
                new Shoot(999, fixedAngle: 270, cooldownMS: 300),
                new Shoot(999, fixedAngle: 180, cooldownMS: 300),
                new TimedTransition(6000, "Attacking2")
            ),
            new State("Attacking2",
                new Shoot(999, fixedAngle: 270, cooldownMS: 300),
                new Shoot(999, fixedAngle: 180, cooldownMS: 300),
                new Shoot(999, fixedAngle: 225, cooldownMS: 300),
                new TimedTransition(6000, "Attacking3")
            ),
            new State("Attacking3",
                new Shoot(999, fixedAngle: 270, cooldownMS: 300),
                new Shoot(999, fixedAngle: 180, cooldownMS: 300),
                new TimedTransition(6000, "Setup")
            ),
            new State("Suicide",
                new Suicide()
            ),
            new Decay(20000)
        );
}
