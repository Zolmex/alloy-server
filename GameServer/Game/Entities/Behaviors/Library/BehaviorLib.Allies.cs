using Common;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

// What the items of players summon. All of these have to make themselves disappear
public partial class BehaviorLib {
    // Abilities. The numbers are the ones that the tooltips of their items have
    [CharacterBehavior("Spirit Prism Bomb")]
    public static State SpiritPrismBomb =>
        new(
            new AllyAOE(320, 480, 3, 400, 400, 0x9000FF),
            new Suicide(2500)
        );

    [CharacterBehavior("Divinity Effect")]
    public static State DivinityEffect =>
        new(
            new AllyAOE(600, 800, 2.25f, delay: 100, color: 0xFFFF00, scalesWithAttack: true),
            new Suicide(400)
        );

    [CharacterBehavior("Killer Shroom")]
    public static State KillerShroom =>
        new(
            new AllyAOE(1000, 1000, 3, 1200, 1200, 0xFF1919),
            new SetAltTexture(1, 2, 500, true),
            new Suicide(4900)
        );

    [CharacterBehavior("Healing Shroom")]
    public static State HealingShroom =>
        new(
            new AllyHeal(55, 6.5f, 1000, 500, 10, 0xFFFFFF),
            new Suicide(3000)
        );

    [CharacterBehavior("CR Friendly Cnidarian")]
    public static State FriendlyCnidarian =>
        new(
            new AllyAOE(600, 600, 4, 1000, 500, 0xFFA447),
            new SetAltTexture(0, 1, 500, true),
            new Suicide(3000)
        );

    [CharacterBehavior("Cranium Effect")]
    public static State CraniumEffect =>
        new(
            new AllyFollow(6, enemyRange: 10),
            new AllyAOE(150, 150, 6, 200),
            new AllyZap(150, 6, 1000, color: 0x9F2B68),
            new Suicide(5000)
        );

    [CharacterBehavior("Perennial Cranium Flower")]
    public static State PerennialCraniumFlower =>
        new(
            new AllyAOE(125, 125, 3.5f, 800, 800, 0xFF1919),
            new AllyHeal(25, 3.5f, 800, 800, 5),
            new SetAltTexture(1, 2, 400, true),
            new Suicide(5000)
        );

    [CharacterBehavior("Hanagasaku Bud Bomb")]
    public static State HanagasakuBudBomb =>
        new(
            new SetAltTexture(1, 6, 250),
            new AllyAOE(900, 900, 3, delay: 1500, color: 0xFF1919),
            new Suicide(1700)
        );

    [CharacterBehavior("Slurp Spell Explosion")]
    public static State SlurpSpellExplosion =>
        new(
            new AllyAOE(650, 950, 3, color: 0x01FFFF),
            new Suicide(300)
        );

    [CharacterBehavior("Chaotic Scripture Effect")]
    public static State ChaoticScriptureEffect =>
        new(
            new AllyAOE(1800, 2200, 2.5f, color: 0xFF0000, armorPiercing: true),
            new Suicide(300)
        );

    [CharacterBehavior("Oryx's Escutcheon Effect 1")]
    public static State EscutcheonEffect =>
        new(
            new AllyAOE(850, 950, 2.25f, color: 0xFFD700, effects: [(ConditionEffectIndex.Stunned, 1400)]),
            new Suicide(300)
        );

    [CharacterBehavior("Genesis Spell Portal 1")]
    public static State GenesisSpellPortal1 =>
        new(
            new AllyOffset(2.5f, 45),
            new AllyAOE(250, 250, 6, 400, 400),
            new Suicide(4100)
        );

    [CharacterBehavior("Genesis Spell Portal 2")]
    public static State GenesisSpellPortal2 =>
        new(
            new AllyOffset(2.5f, 135),
            new AllyAOE(250, 250, 6, 400, 400),
            new Suicide(4100)
        );

    [CharacterBehavior("Genesis Spell Portal 3")]
    public static State GenesisSpellPortal3 =>
        new(
            new AllyOffset(2.5f, 225),
            new AllyAOE(250, 250, 6, 400, 400),
            new Suicide(4100)
        );

    [CharacterBehavior("Genesis Spell Portal 4")]
    public static State GenesisSpellPortal4 =>
        new(
            new AllyOffset(2.5f, 315),
            new AllyAOE(250, 250, 6, 400, 400),
            new Suicide(4100)
        );

    [CharacterBehavior("Genesis Spell Portal Rand")]
    public static State GenesisSpellPortalRand =>
        new(
            new AllyOffset(2),
            new AllyAOE(250, 250, 5, 400, 400, 0xC800FF),
            new Suicide(4100)
        );

    [CharacterBehavior("Battalion Banner Effect")]
    public static State BattalionBannerEffect =>
        new(
            new AllyAOE(400, 600, 6, 1000, 500, 0xFF0000),
            new AllyEffect(3, false, 500, effects: [(ConditionEffectIndex.Damaging, 1000)]),
            new Suicide(4000)
        );

    [CharacterBehavior("Eye of Marble")]
    public static State EyeOfMarble =>
        new(
            new AllyEffect(4, false, 500,
                effects: [(ConditionEffectIndex.Armored, 1000), (ConditionEffectIndex.Damaging, 1000)]),
            new Suicide(4500)
        );

    // Only the radius of each effect is known, not how long they last
    [CharacterBehavior("Aether Trap")]
    public static State AetherTrap =>
        new(
            new SetAltTexture(1, 5, 200),
            new AllyEffect(4.5f, true, delay: 500, color: 0x00FFFF, effects: [(ConditionEffectIndex.Slowed, 4000)]),
            new AllyEffect(2.5f, true, delay: 500, color: 0xFFFFFF, effects: [(ConditionEffectIndex.Paralyzed, 3000)]),
            new Suicide(1500)
        );

    [CharacterBehavior("Crystal Sentry")]
    public static State CrystalSentry =>
        new(
            new AllyZap(350, 8, 800, 400, 0x68A0B0),
            new SetAltTexture(1, 4, 200, true),
            new Suicide(5000)
        );

    [CharacterBehavior("Friendly Neighborhood Gemstone")]
    public static State FriendlyGemstone =>
        new(
            new AllyOrbit(1, 2),
            new AllyAOE(350, 350, 1, 400, effects: [(ConditionEffectIndex.Exposed, 4000)]),
            new Suicide(5000)
        );

    [CharacterBehavior("Mimicry Decoy")]
    public static State MimicryDecoy =>
        new(
            new Suicide(1000)
        );

    [CharacterBehavior("ST Huntress Trap")]
    public static State StHuntressTrap =>
        new(
            new AllyEffect(4, false, delay: 200, color: 0x00FF00,
                effects: [(ConditionEffectIndex.Healing, 4000), (ConditionEffectIndex.Berserk, 4000)]),
            new Suicide(1000)
        );

    [CharacterBehavior("EH Trap Helper")]
    public static State HoneytombTrap =>
        new(
            new AllyAOE(125, 125, 6.5f, 1000, 1000, 0xFFC300, effects: [(ConditionEffectIndex.Slowed, 1200)]),
            new Suicide(6100)
        );

    [CharacterBehavior("EH Ability Bee 1")]
    public static State AbilityBee1 =>
        new(
            new AllyOrbit(0.5f, 1.5f, 0),
            new AllyZap(120, 4, 600, 300, 0xFFC300, 0.5f, effects: [(ConditionEffectIndex.Curse, 4000)]),
            new Suicide(6000)
        );

    [CharacterBehavior("EH Ability Bee 2")]
    public static State AbilityBee2 =>
        new(
            new AllyOrbit(0.5f, 1.5f, 120),
            new AllyZap(120, 4, 600, 300, 0xFFC300),
            new Suicide(6000)
        );

    [CharacterBehavior("EH Ability Bee 3")]
    public static State AbilityBee3 =>
        new(
            new AllyOrbit(0.5f, 1.5f, 240),
            new AllyZap(120, 4, 600, 300, 0xFFC300),
            new Suicide(6000)
        );

    // Decoys disappear by themselves, this has to happen right before that
    [CharacterBehavior("Golem Decoy 2")]
    public static State GolemDecoy =>
        new(
            new AllyEffect(1.75f, true, delay: 6800, color: 0xB23C11, effects: [(ConditionEffectIndex.Dazed, 2000)])
        );

    [CharacterBehavior("HGolem Decoy 2")]
    public static State PumpkinDecoy =>
        new(
            new AllyEffect(1.75f, true, delay: 6800, color: 0xB23C11, effects: [(ConditionEffectIndex.Dazed, 2000)])
        );

    [CharacterBehavior("Concertina Big Parrot")]
    public static State ConcertinaBigParrot =>
        new(
            new AllyFollow(4, enemyRange: 5),
            new AllyAOE(450, 450, 2, 1000, 300, 0xFFFFFF),
            new Suicide(3300)
        );

    [CharacterBehavior("Concertina Small Parrot")]
    public static State ConcertinaSmallParrot =>
        new(
            new AllyFollow(6),
            new AllyAOE(450, 450, 2, 1000, 300, 0xFFFFFF),
            new Suicide(3300)
        );

    [CharacterBehavior("Lullaby Pharaoh Mask")]
    public static State PharaohMask =>
        new(
            new AllyFollow(6),
            new AllyEffect(2.5f, true, 1000, color: 0x808080, effects: [(ConditionEffectIndex.Weak, 3000)]),
            new Suicide(5000)
        );

    [CharacterBehavior("Painbow Bomb")]
    public static State PainbowBomb =>
        new(
            new AllyAOE(10, 60, 4, 600, 600, 0xFFC300),
            new Suicide(7300)
        );

    [CharacterBehavior("Bottled Lightning")]
    public static State BottledLightning =>
        new(
            new AllyAOE(300, 300, 3, color: 0xFFFF00, effects: [(ConditionEffectIndex.Stasis, 1800)]),
            new Suicide(600)
        );

    [CharacterBehavior("Gambler's Fate Effect")]
    public static State GamblersFateEffect =>
        new(
            new State("Gold",
                new SetAltTexture(0, 3, 250, true),
                new TimedTransition(1000, TransitionType.Random, "Gold", "Silver")
            ),
            new State("Silver",
                new SetAltTexture(4, 7, 250, true),
                new TimedTransition(1000, TransitionType.Random, "Silver", "Gone")
            ),
            new State("Gone",
                new Suicide(0)
            )
        );

    [CharacterBehavior("AoOLute Banner")]
    public static State WarHornBanner =>
        new(
            new AllyEffect(4, false, 500, color: 0x6E0400, effects: [(ConditionEffectIndex.Berserk, 1000)]),
            new Suicide(5000)
        );

    [CharacterBehavior("AoO Skull Minion")]
    public static State AoOSkullMinion =>
        new(
            new AllyFollow(6, enemyRange: 8),
            new AllyAOE(250, 250, 1.5f, 400),
            new Suicide(6000)
        );

    [CharacterBehavior("AoOTomeHelper")]
    public static State AoOTomeHelper =>
        new(
            new AllyFollow(6),
            new AllyHeal(60, 5, 1000, 500, 15, 0xFFFFFF),
            new Suicide(6000)
        );

    [CharacterBehavior("AoOTomeHelperTwo")]
    public static State AoOTomeHelperTwo =>
        new(
            new AllyFollow(6),
            new AllyAOE(350, 350, 6, 1000, 500, 0xFF0000),
            new Suicide(6000)
        );

    [CharacterBehavior("AoO Trap Snare")]
    public static State AoOTrapSnare =>
        new(
            new AllyAOE(150, 150, 4, 1000, 1000, 0x1D1E29),
            new Suicide(5100)
        );

    [CharacterBehavior("AoO Beacon Of Blight")]
    public static State BeaconOfBlight =>
        new(
            new AllyAOE(400, 400, 5, delay: 600, color: 0xA31026, effects: [(ConditionEffectIndex.Curse, 3000)]),
            new AllyAOE(500, 500, 4, delay: 1200, color: 0xA31026, effects: [(ConditionEffectIndex.Curse, 6000)]),
            new AllyAOE(600, 600, 3, delay: 1800, color: 0xA31026, effects: [(ConditionEffectIndex.Curse, 9000)]),
            new Suicide(2000)
        );

    [CharacterBehavior("AoOPoison Cluster 1")]
    public static State AoOPoisonCluster1 =>
        new(
            new AllyOffset(1.5f, 90),
            new AllyAOE(550, 550, 2.5f, delay: 200, color: 0xA31026),
            new Suicide(500)
        );

    [CharacterBehavior("AoOPoison Cluster 2")]
    public static State AoOPoisonCluster2 =>
        new(
            new AllyOffset(1.5f, 210),
            new AllyAOE(550, 550, 2.5f, delay: 200, color: 0xA31026),
            new Suicide(500)
        );

    [CharacterBehavior("AoOPoison Cluster 3")]
    public static State AoOPoisonCluster3 =>
        new(
            new AllyOffset(1.5f, 330),
            new AllyAOE(550, 550, 2.5f, delay: 200, color: 0xA31026),
            new Suicide(500)
        );

    // Equipment that summons something when the player is hit
    [CharacterBehavior("Energized Tree")]
    public static State EnergizedTree =>
        new(
            new AllyAOE(50, 50, 4, 200),
            new AllyEffect(4, false, 500, effects: [(ConditionEffectIndex.Energized, 1000)]),
            new Suicide(4000)
        );

    [CharacterBehavior("Weak Tree")]
    public static State WeakTree =>
        new(
            new AllyAOE(50, 50, 4, 200),
            new AllyEffect(4, true, 500, effects: [(ConditionEffectIndex.Weak, 1000)]),
            new Suicide(4000)
        );

    [CharacterBehavior("Exposed Tree")]
    public static State ExposedTree =>
        new(
            new AllyAOE(50, 50, 4, 200),
            new AllyEffect(4, true, 500, effects: [(ConditionEffectIndex.Exposed, 1000)]),
            new Suicide(4000)
        );

    [CharacterBehavior("Combined Tree")]
    public static State CombinedTree =>
        new(
            new AllyAOE(50, 50, 4, 200),
            new AllyEffect(4, false, 500, effects: [(ConditionEffectIndex.Energized, 1000)]),
            new AllyEffect(4, true, 500,
                effects: [(ConditionEffectIndex.Weak, 1000), (ConditionEffectIndex.Exposed, 1000)]),
            new Suicide(4000)
        );

    [CharacterBehavior("Guided Forgotten Soul")]
    public static State GuidedForgottenSoul =>
        new(
            new Suicide(8200),
            new State("Drain",
                new AllyFollow(5, enemyRange: 8),
                new AllyAOE(100, 100, 1.5f, 1000),
                new TimedTransition(5000, "Detonate")
            ),
            new State("Detonate",
                new AllyFollow(3, 0, 8),
                new AllyAOE(100, 100, 3, delay: 3000, color: 0x5A8FB0, effects: [(ConditionEffectIndex.Curse, 4000)])
            )
        );

    [CharacterBehavior("Magic Dove")]
    public static State MagicDove =>
        new(
            new AllyFollow(6),
            new AllyAOE(200, 200, 5, 500, 500),
            new Suicide(5100)
        );

    // There are no numbers for these anywhere, only what they do
    [CharacterBehavior("Easter Bunny")]
    public static State EasterBunny =>
        new(
            new AllyFollow(6),
            new AllyHeal(50, 5, 1000, 500, color: 0xFFFFFF),
            new Suicide(5000)
        );

    [CharacterBehavior("Moral Support")]
    public static State MoralSupport =>
        new(
            new AllyFollow(6),
            new AllyEffect(5, false, 1000, color: 0xFFFFFF, effects: [(ConditionEffectIndex.Healing, 2000)]),
            new Suicide(5000)
        );

    [CharacterBehavior("Epiphany Mind")]
    public static State EpiphanyMind =>
        new(
            new AllyFollow(6, enemyRange: 8),
            new AllyAOE(200, 200, 2, 500),
            new Suicide(6000)
        );

    [CharacterBehavior("White Drake")]
    public static State WhiteDrake =>
        new(
            new AllyFollow(8),
            new AllyHeal(30, 5, 1000, 1000, color: 0xFFFFFF),
            new Suicide(20_000)
        );

    [CharacterBehavior("Purple Drake")]
    public static State PurpleDrake =>
        new(
            new AllyFollow(8),
            new AllyZap(150, 7, 1000, 1000, 0x9000FF),
            new Suicide(20_000)
        );

    [CharacterBehavior("Blue Drake")]
    public static State BlueDrake =>
        new(
            new AllyFollow(8),
            new AllyZap(75, 7, 3000, 1000, 0x0080FF, effects: [(ConditionEffectIndex.Paralyzed, 1000)]),
            new Suicide(20_000)
        );

    [CharacterBehavior("Orange Drake")]
    public static State OrangeDrake =>
        new(
            new AllyFollow(8),
            new AllyZap(50, 7, 6000, 1000, 0xFFA500, effects: [(ConditionEffectIndex.Stasis, 2000)]),
            new Suicide(20_000)
        );

    [CharacterBehavior("Green Drake")]
    public static State GreenDrake =>
        new(
            new AllyFollow(8),
            new AllyZap(75, 7, 2000, 1000, 0x00FF00, effects: [(ConditionEffectIndex.Slowed, 2000)]),
            new Suicide(20_000)
        );

    [CharacterBehavior("Yellow Drake")]
    public static State YellowDrake =>
        new(
            new AllyFollow(8),
            new AllyZap(75, 7, 2000, 1000, 0xFFFF00, effects: [(ConditionEffectIndex.Bleeding, 2000)]),
            new Suicide(20_000)
        );

    [CharacterBehavior("Lil Firecracker")]
    public static State LilFirecracker =>
        new(
            new AllyAOE(50, 150, 2, 300, color: 0xFF0000, spread: 2.5f),
            new Suicide(3000)
        );

    [CharacterBehavior("Big Firecracker")]
    public static State BigFirecracker =>
        new(
            new AllyAOE(50, 150, 2, 300, color: 0x0000FF, spread: 2.5f),
            new Suicide(8000)
        );

    [CharacterBehavior("Rock Candy Grenade")]
    public static State RockCandyGrenade =>
        new(
            new AllyAOE(100, 200, 2, 200, color: 0xFF6633, spread: 2),
            new Suicide(2000)
        );

    [CharacterBehavior("Sand Castle")]
    public static State SandCastle =>
        new(
            new AllyHeal(20, 4, 1000, 1000, color: 0xFFFFFF),
            new Suicide(20_000)
        );

    [CharacterBehavior("Ice Pail")]
    public static State IceCastle =>
        new(
            new Suicide(20_000)
        );

    [CharacterBehavior("Trick in a Box")]
    public static State TrickInABox =>
        new(
            new Suicide(20_000)
        );

    [CharacterBehavior("Fake White Bag")]
    public static State FakeWhiteBag =>
        new(
            new Suicide(20_000)
        );

    [CharacterBehavior("Fake Orange Bag")]
    public static State FakeOrangeBag =>
        new(
            new Suicide(20_000)
        );
}
