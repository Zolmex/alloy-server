using System;
using Common;
using Common.Game;
using Common.Projectiles.ProjectilePaths;
using Common.Resources.Xml.Descriptors;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class RingAttackInfo {
    public float AngleToIncrement;
    public int CoolDownLeft;
    public float FixedAngle;
    public float SavedAngle;
    public bool Targeted;
}

public record RingAttack : BehaviorScript {
    private static readonly Logger _log = new(typeof(RingAttack));

    private readonly float _angleOffset;
    private readonly float _angleToIncrement;
    private readonly int _coolDownMS;
    private readonly int _count;
    private readonly float _fixedAngle;
    private readonly byte _projectileIndex;
    private readonly float _radius;
    private readonly bool _seeInvis;
    private readonly bool _targeted;
    private readonly bool _useSavedAngle;

    public RingAttack(float radius, int count, float offset, byte projectileIndex, float angleToIncrement,
        float fixedAngle = 0, bool targeted = false, int coolDownMS = 0, bool seeInvis = false,
        bool useSavedAngle = false) {
        _count = count;
        _radius = radius;
        _angleOffset = offset.Deg2Rad();
        _projectileIndex = projectileIndex;
        _angleToIncrement = angleToIncrement.Deg2Rad();
        _fixedAngle = fixedAngle.Deg2Rad();
        _coolDownMS = coolDownMS;
        _seeInvis = seeInvis;
        _useSavedAngle = useSavedAngle;
        _targeted = targeted;
    }

    public override void Setup(ObjectDesc desc) {
        if (!desc.Projectiles.TryGetValue(_projectileIndex, out _))
            _log.Error($"(ObjId {desc.ObjectId}) projectile id {_projectileIndex} not found. It won't shoot.");
    }

    public override void Start(ref EntityView host) {
        var state = host.Behavior.Resources.ResolveResource<RingAttackInfo>(this);
        state.AngleToIncrement = _angleToIncrement;
        state.FixedAngle = _fixedAngle;
        state.SavedAngle = _fixedAngle;
        state.CoolDownLeft = _coolDownMS;
        state.Targeted = _targeted;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var state = host.Behavior.Resources.ResolveResource<RingAttackInfo>(this);

        if (host.Conditions.Has(ConditionEffectIndex.Stunned))
            return BehaviorTickState.BehaviorFailed;

        if (state.CoolDownLeft > 0) {
            state.CoolDownLeft -= time.ElapsedMsDelta;
            return BehaviorTickState.OnCooldown;
        }

        if (!host.Entity.Desc.Projectiles.TryGetValue(_projectileIndex, out var containerProps))
            return BehaviorTickState.BehaviorFailed;

        var projProps = containerProps.Props;
        var angle = _angleOffset;
        if (state.Targeted) {
            var targetId = host.World.Map.GetNearestTarget(host.Stats.Pos, _radius * _radius);
            if (targetId == EntityId.Null)
                return BehaviorTickState.BehaviorFailed;

            angle += host.Stats.GetAngleBetween(ref host.World.EntityStats.Get(targetId));
        }
        else {
            if (_useSavedAngle)
                state.FixedAngle = state.SavedAngle;

            angle += state.FixedAngle;
            state.FixedAngle += state.AngleToIncrement; // Rotates on each attack
            state.SavedAngle = state.FixedAngle;
        }

        var count = _count;
        if (host.Conditions.Has(ConditionEffectIndex.Dazed))
            count = Math.Max(1, count / 2);

        var angleInc = 2 * MathF.PI / count;
        var dmg = host.Combat.GetProjectileDamage(projProps.MinDamage, projProps.MaxDamage);
        var path = ProjectilePathSegment.ParsePath(projProps).ToPath();
        host.World.EnemyShootProjectiles(default, host.Id, 
            _projectileIndex, angle.Rad2Deg(), dmg, (byte)count,
            angleInc.Rad2Deg(), path, path.LifetimeMs, projProps.MultiHit, projProps.PassesCover, projProps.ArmorPiercing,
            projProps.Effects);

        state.CoolDownLeft = _coolDownMS;
        return BehaviorTickState.BehaviorActive;
    }
}
