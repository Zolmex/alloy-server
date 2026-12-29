using System.Buffers;
using Common;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

// Condition effects currently applied to an entity
public struct EntityConditions : IEntityIdentifiable, IChangeTracked, IDisposable {
    public const int PERMANENT = -1;
    private const int EFFECT_COUNT = (int)ConditionEffectIndex.ConditionCount; // Has to fit in _active

    public EntityId Id { get; set; }
    public bool Changed { get; set; } // Has effects that could expire

    public readonly bool HasEffects => _active != 0;

    public readonly bool CanBeDamaged => !Has(ConditionEffectIndex.Invincible) &&
                                         !Has(ConditionEffectIndex.Invulnerable) &&
                                         !Has(ConditionEffectIndex.Stasis);

    public readonly bool CanTakeGroundDamage => !Has(ConditionEffectIndex.Invincible) &&
                                                !Has(ConditionEffectIndex.Stasis) &&
                                                !Has(ConditionEffectIndex.Paused);

    private readonly World _world;
    private long[] _endTimes; // Most entities never have any, so it's only created when needed
    private ulong _active;

    public EntityConditions(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
    }

    public readonly bool Has(ConditionEffectIndex effect) {
        return (_active & Mask(effect)) != 0;
    }

    // Applying an effect that's already active only makes it last longer
    public void Apply(ConditionEffectIndex effect, int durationMs) {
        if (Id == EntityId.Null || durationMs == 0 || IsImmune(effect))
            return;

        if (effect is ConditionEffectIndex.Nothing or >= ConditionEffectIndex.ConditionCount)
            return;

        var endTime = durationMs == PERMANENT ? long.MaxValue : GameLogic.WorldTime.TotalElapsedMs + durationMs;
        if (Has(effect))
            endTime = Math.Max(endTime, _endTimes[(int)effect]);

        _endTimes ??= ArrayPool<long>.Shared.Rent(EFFECT_COUNT);
        _endTimes[(int)effect] = endTime;
        _active |= Mask(effect);
        _world.EntityConditions.MarkChanged(Id);
        UpdateStats();
    }

    public void Remove(ConditionEffectIndex effect) {
        if (!Has(effect))
            return;

        _active &= ~Mask(effect);
        UpdateStats();
    }

    public void Tick() {
        if (_active == 0)
            return;

        var now = GameLogic.WorldTime.TotalElapsedMs;
        var expired = 0ul;
        for (var i = 1; i < EFFECT_COUNT; i++)
            if ((_active & (1ul << i)) != 0 && _endTimes[i] <= now)
                expired |= 1ul << i;

        if (expired == 0)
            return;

        _active &= ~expired;
        UpdateStats();
    }

    public readonly bool IsImmune(ConditionEffectIndex effect) {
        return effect switch {
            ConditionEffectIndex.Stunned => Has(ConditionEffectIndex.StunImmune),
            ConditionEffectIndex.Slowed => Has(ConditionEffectIndex.SlowedImmune),
            ConditionEffectIndex.Dazed => Has(ConditionEffectIndex.DazedImmune),
            ConditionEffectIndex.Paralyzed => Has(ConditionEffectIndex.ParalyzedImmune),
            ConditionEffectIndex.Stasis => Has(ConditionEffectIndex.StasisImmune),
            ConditionEffectIndex.ArmorBroken => Has(ConditionEffectIndex.ArmorBrokenImmune),
            ConditionEffectIndex.Petrify => Has(ConditionEffectIndex.PetrifiedImmune),
            ConditionEffectIndex.Curse => Has(ConditionEffectIndex.CurseImmune),
            _ => false
        };
    }

    // The client reads the first 32 effects from one stat, and the rest from another one
    private readonly void UpdateStats() {
        ref var stats = ref _world.EntityStats.Get(Id);
        if (stats.Id == EntityId.Null)
            return;

        stats.Set(StatType.Condition1, unchecked((int)(uint)_active));
        stats.Set(StatType.Condition2, unchecked((int)(uint)(_active >> 32)));
    }

    private static ulong Mask(ConditionEffectIndex effect) {
        return 1ul << (int)effect;
    }

    public void Dispose() {
        if (_endTimes != null)
            ArrayPool<long>.Shared.Return(_endTimes);
    }
}
