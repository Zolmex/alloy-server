using Common;
using Common.Resources.Xml.Descriptors;
using GameServer.Game.Entities.Behaviors.Actions;
using GameServer.Game.Entities.Behaviors.Loot;
using GameServer.Game.Entities.Behaviors.Transitions;

namespace GameServer.Game.Entities.Behaviors.Library;

public partial class BehaviorLib {
    [CharacterBehavior("EH Large Yellow Bee")]
    public static State EHLargeYellowBee =>
        new(
            new State("wait",
                new ConditionEffectBehavior(ConditionEffectIndex.Invulnerable),
                new EntityWithinTransition("charge", radius: 10)
            ),
            new State("charge",
                new Charge(17.39f, 10, 2000)
            )
        );
}
