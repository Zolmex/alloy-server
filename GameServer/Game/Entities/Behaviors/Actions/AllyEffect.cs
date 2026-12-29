using Common;
using GameServer.Game.Entities.Abilities;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Applies effects to every player around it, or to every enemy
public record AllyEffect : AllyPulse {
    private readonly int _color;
    private readonly (ConditionEffectIndex, int)[] _effects;
    private readonly bool _onEnemies;
    private readonly float _radius;

    public AllyEffect(float radius, bool onEnemies, int cooldown = 0, int delay = 0, int color = 0,
        params (ConditionEffectIndex, int)[] effects) : base(cooldown, delay) {
        _radius = radius;
        _onEnemies = onEnemies;
        _color = color;
        _effects = effects;
    }

    protected override void Pulse(ref EntityView host) {
        var world = host.World;
        var pos = host.Stats.Pos;
        if (_color != 0)
            world.ShowNova(host.Id, host.Ally.OwnerId, _color, _radius);

        if (_onEnemies) {
            foreach (var en in world.Map.GetEntitiesWithin(pos, _radius * _radius))
                if (en.Type == EntityType.Enemy && !world.IsUntouchable(en.Id))
                    foreach (var (effect, durationMs) in _effects)
                        world.EntityConditions.Get(en.Id).Apply(effect, durationMs);
        }
        else {
            foreach (var id in world.Map.GetPlayersWithin(pos, _radius * _radius))
                foreach (var (effect, durationMs) in _effects)
                    world.EntityConditions.Get(id).Apply(effect, durationMs);
        }
    }
}
