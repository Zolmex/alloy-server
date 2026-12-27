using Common;
using Common.Game;
using GameServer.Game.Entities.Components;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Gives condition effects to every player that's close enough, or removes them. They last until something else removes them
public record AffectPlayers : BehaviorScript {
    private readonly ConditionEffectIndex[] _effects;
    private readonly float _radiusSqr;
    private readonly bool _remove;

    public AffectPlayers(float radius, bool remove, params ConditionEffectIndex[] effects) {
        _radiusSqr = radius * radius;
        _remove = remove;
        _effects = effects;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        foreach (var playerId in host.World.Map.GetPlayersWithin(host.Stats.Pos, _radiusSqr)) {
            ref var conditions = ref host.World.EntityConditions.Get(playerId);
            if (_remove) {
                foreach (var effect in _effects)
                    conditions.Remove(effect);
                continue;
            }

            if (conditions.Has(ConditionEffectIndex.Paused) || conditions.Has(ConditionEffectIndex.Invincible) ||
                conditions.Has(ConditionEffectIndex.Stasis))
                continue;

            foreach (var effect in _effects)
                conditions.Apply(effect, EntityConditions.PERMANENT);
        }

        return BehaviorTickState.BehaviorActive;
    }
}
