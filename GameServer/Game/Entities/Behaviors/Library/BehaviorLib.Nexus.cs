using Common;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

// What's in the safe maps
public partial class BehaviorLib {
    [CharacterBehavior("White Fountain")]
    public static State WhiteFountain =>
        new(
            new AllyHeal(100, 5, 1000, mana: 100)
        );

    [CharacterBehavior("Winter Fountain Frozen")]
    public static State WinterFountainFrozen =>
        new(
            new AllyHeal(100, 5, 1000, mana: 100)
        );

    [CharacterBehavior("Sheep")]
    public static State Sheep =>
        new(
            new Prioritize(
                new StayCloseToSpawn(1.29f, 2),
                new Wander(1.29f)
            ),
            // They're all together, so it's less often than it looks
            new Taunt("baa||baa baa", 10000, 0.1f, 15)
        );

    [CharacterBehavior("Winter Bunny")]
    public static State WinterBunny =>
        new(
            new State("Idle",
                new Prioritize(
                    new ReturnToSpawn(1.5f, 2),
                    new Wander(0.6f)
                ),
                new EntityWithinTransition("Follow", radius: 3)
            ),
            // Takes turns between following and moving around. Goes back once everyone is far enough
            new State("Follow",
                new Follow(1.5f, 1, 6, cooldownMS: 200),
                new TimedTransition(2000, "Play"),
                new EntityNotWithinTransition("Idle", radius: 6)
            ),
            new State("Play",
                new Wander(0.8f),
                new TimedTransition(1250, "Follow"),
                new EntityNotWithinTransition("Idle", radius: 6)
            )
        );

    private static State NexusButterfly =>
        new(
            new Prioritize(
                new StayCloseToSpawn(0.6f, 4),
                new Wander(0.6f)
            )
        );

    [CharacterBehavior("Hanami White Butterfly")]
    public static State HanamiWhiteButterfly => NexusButterfly;

    [CharacterBehavior("Hanami Purple Butterfly")]
    public static State HanamiPurpleButterfly => NexusButterfly;

    [CharacterBehavior("Hanami Cyan Butterfly")]
    public static State HanamiCyanButterfly => NexusButterfly;

    [CharacterBehavior("Hanami Orange Butterfly")]
    public static State HanamiOrangeButterfly => NexusButterfly;

    [CharacterBehavior("Hanami Red Butterfly")]
    public static State HanamiRedButterfly => NexusButterfly;
}
