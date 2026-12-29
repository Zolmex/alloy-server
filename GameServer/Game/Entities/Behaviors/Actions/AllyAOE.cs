using Common;
using Common.Structs;
using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Damages every enemy around it, in the name of its owner. There's no visual effect without a color
public record AllyAOE : AllyPulse {
    private readonly bool _armorPiercing;
    private readonly int _color;
    private readonly float _effectChance;
    private readonly (ConditionEffectIndex, int)[] _effects;
    private readonly int _maxDamage;
    private readonly int _minDamage;
    private readonly float _radius;
    private readonly bool _scalesWithAttack;
    private readonly float _spread;

    // The spread is how far from it the explosion can be
    public AllyAOE(int minDamage, int maxDamage, float radius, int cooldown = 0, int delay = 0, int color = 0,
        bool armorPiercing = false, bool scalesWithAttack = false, float spread = 0, float effectChance = 1,
        params (ConditionEffectIndex, int)[] effects) : base(cooldown, delay) {
        _minDamage = minDamage;
        _maxDamage = maxDamage;
        _radius = radius;
        _color = color;
        _armorPiercing = armorPiercing;
        _scalesWithAttack = scalesWithAttack;
        _spread = spread;
        _effectChance = effectChance;
        _effects = effects;
    }

    protected override void Pulse(ref EntityView host) {
        var world = host.World;
        var ownerId = host.Ally.OwnerId;
        var accId = host.Ally.OwnerAccId;
        var pos = host.Stats.Pos;
        if (_spread > 0)
            pos = new WorldPosData(pos.X + (Random.Shared.NextSingle() * 2 - 1) * _spread,
                pos.Y + (Random.Shared.NextSingle() * 2 - 1) * _spread);

        if (_color != 0 && _spread > 0)
            world.ShowBurst(pos, ownerId, _color, _radius);
        else if (_color != 0)
            world.ShowNova(host.Id, ownerId, _color, _radius);

        foreach (var en in world.Map.GetEntitiesWithin(pos, _radius * _radius)) {
            if (en.Type != EntityType.Enemy)
                continue;

            var damage = _scalesWithAttack
                ? world.EntityCombat.Get(ownerId).GetProjectileDamage(_minDamage, _maxDamage)
                : Random.Shared.Next(_minDamage, _maxDamage + 1);
            var effects = Random.Shared.NextSingle() < _effectChance ? _effects : null;
            world.HitEntity(en.Id, ownerId, accId, damage, effects, true, _armorPiercing);
        }
    }
}
