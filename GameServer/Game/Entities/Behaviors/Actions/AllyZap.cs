using Common;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Strikes the closest enemy with lightning
public record AllyZap : AllyPulse {
    private readonly int _color;
    private readonly int _damage;
    private readonly float _effectChance;
    private readonly (ConditionEffectIndex, int)[] _effects;
    private readonly float _range;

    public AllyZap(int damage, float range, int cooldown = 0, int delay = 0, int color = 0xFFFFFF,
        float effectChance = 1, params (ConditionEffectIndex, int)[] effects) : base(cooldown, delay) {
        _damage = damage;
        _range = range;
        _color = color;
        _effectChance = effectChance;
        _effects = effects;
    }

    protected override void Pulse(ref EntityView host) {
        var world = host.World;
        var targetId = world.GetNearestEnemy(host.Stats.Pos, _range);
        if (targetId == EntityId.Null)
            return;

        var ownerId = host.Ally.OwnerId;
        var targetPos = world.EntityStats.Get(targetId).Pos;
        world.ShowEffectNearby(targetPos, ownerId,
            new ShowEffect((byte)ShowEffectIndex.Lightning, host.Id, _color, 0, targetPos, default));
        world.HitEntity(targetId, ownerId, host.Ally.OwnerAccId, _damage,
            Random.Shared.NextSingle() < _effectChance ? _effects : null, true);
    }
}
