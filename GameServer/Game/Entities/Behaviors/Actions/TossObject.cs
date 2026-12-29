using GameServer.Game.Entities.Systems;
using System;
using System.Collections.Generic;
using System.Linq;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Resources.Xml;
using GameServer.Game.Entities.Extensions;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Entities.Behaviors.Actions;

public class TossObjectInfo {
    public int CooldownLeft;
    public List<IntPoint> Regions;
}

public record TossObject : BehaviorScript {
    private const int THROW_TIME_MS = 1500;

    private readonly float? _angle;
    private readonly string[] _children;
    private readonly int _cooldownMS;
    private readonly int _cooldownOffsetMS;
    private readonly float _densityRange;
    private readonly string _group;
    private readonly float? _maxAngle;
    private readonly int _maxDensity;
    private readonly float _maxRange;
    private readonly float _minAngle;
    private readonly float _minRange;
    private readonly float _probability;
    private readonly float _range;
    private readonly TileRegion _region;
    private readonly double _regionRange;
    private readonly bool _tossInvis;

    // Without an angle, it's tossed at the closest player in range. With a max angle, it's a random one up to it
    public TossObject(string child, float range = 5, float? angle = null,
        int cooldownMS = 1000, int cooldownOffsetMS = 0,
        bool tossInvis = false, float probability = 1, string group = null,
        float minAngle = 0, float? maxAngle = null,
        float minRange = 0, float maxRange = 0,
        float densityRange = 0, int maxDensity = 1,
        TileRegion region = TileRegion.None, float regionRange = 10) {
        if (group == null)
            _children = new[] { child };
        else
            _children = XmlLibrary.ObjectDescs.Values
                .Where(x => x.Group == group)
                .Select(x => x.ObjectId).ToArray();

        _range = range;
        _angle = angle?.Deg2Rad();
        _cooldownMS = cooldownMS;
        _cooldownOffsetMS = cooldownOffsetMS;
        _tossInvis = tossInvis;
        _probability = probability;
        _minRange = minRange;
        _maxRange = maxRange;
        _minAngle = minAngle.Deg2Rad();
        _maxAngle = maxAngle?.Deg2Rad();
        _densityRange = densityRange;
        _maxDensity = maxDensity;
        _group = group;
        _region = region;
        _regionRange = regionRange;
    }

    public override void Start(ref EntityView host) {
        var tossObjectInfo = host.Behavior.Resources.ResolveResource<TossObjectInfo>(this);
        tossObjectInfo.CooldownLeft = _cooldownOffsetMS;

        if (_region == TileRegion.None)
            return;

        // The behavior is shared by every host, and they can be in different worlds
        tossObjectInfo.Regions = host.World.Map.Regions.TryGetValue(_region, out var regions) ? regions.ToList() : [];
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var tossObjectInfo = host.Behavior.Resources.ResolveResource<TossObjectInfo>(this);
        if (tossObjectInfo.CooldownLeft <= 0) {
            if (host.Conditions.Has(ConditionEffectIndex.Stunned))
                return BehaviorTickState.BehaviorFailed;

            if (Random.Shared.NextDouble() > _probability) {
                tossObjectInfo.CooldownLeft = _cooldownMS;
                return BehaviorTickState.BehaviorDeactivate;
            }

            if (_densityRange != 0 && _maxDensity != 0) {
                var cnt = host.World.Map.CountEntitiesByName(host.Stats.Pos, _children, _densityRange * _densityRange);

                if (cnt >= _maxDensity) {
                    tossObjectInfo.CooldownLeft = _cooldownMS;
                    return BehaviorTickState.BehaviorDeactivate;
                }
            }

            var r = _range;
            if (_minRange != 0 && _maxRange != 0)
                r = (float)(_minRange + Random.Shared.NextDouble() * (_maxRange - _minRange));

            var angle = _angle;
            if (angle == null && _maxAngle is { } maxAngle)
                angle = _minAngle + Random.Shared.NextSingle() * (maxAngle - _minAngle);

            WorldPosData target;
            if (tossObjectInfo.Regions != null && tossObjectInfo.Regions.Count > 0) {
                var sx = (int)host.Stats.Pos.X;
                var sy = (int)host.Stats.Pos.Y;
                var regions = tossObjectInfo.Regions
                    .Where(p => Math.Abs(sx - p.X) <= _regionRange &&
                                Math.Abs(sy - p.Y) <= _regionRange).ToList();
                if (regions.Count == 0)
                    return BehaviorTickState.BehaviorFailed;

                var tile = regions[Random.Shared.Next(regions.Count)];
                target = new WorldPosData { X = tile.X, Y = tile.Y };
            }
            else if (angle is { } a)
                target = new WorldPosData {
                    X = host.Stats.Pos.X + r * MathF.Cos(a), Y = host.Stats.Pos.Y + r * MathF.Sin(a)
                };
            else {
                var playerId = host.World.Map.GetNearestTarget(host.Stats.Pos, _range * _range);
                if (playerId == EntityId.Null)
                    return BehaviorTickState.BehaviorFailed;

                target = host.World.EntityStats.Get(playerId).Pos;
            }

            var hostId = host.Id;
            if (!_tossInvis)
                host.World.Map.BroadcastNearby(host.Stats.Pos, PlayerSightManager.SIGHT_RADIUS_SQR, user =>
                    user.SendPacket(new ShowEffect(
                        (byte)ShowEffectIndex.Throw,
                        hostId,
                        0xFFBF00,
                        THROW_TIME_MS,
                        target,
                        default
                    )));

            var objType = XmlLibrary.Id2Object(_children[Random.Shared.Next(_children.Length)]).ObjectType;
            var isSpawned = host.Stats.Flags.IsSet((int)EntityFlags.Spawned);

            // The host can be gone by the time it lands
            host.World.AddTimedAction(THROW_TIME_MS, world => {
                if (!world.Map.IsPassable((int)target.X, (int)target.Y, true))
                    return;

                var child = new Entity(objType);
                world.EnterWorld(ref child);
                ref var childStats = ref world.EntityStats.Get(child.Id);
                child.Init(world, new WorldPosData(target.X, target.Y));
                if (isSpawned)
                    childStats.Flags.Set((int)EntityFlags.Spawned);
            });

            tossObjectInfo.CooldownLeft = _cooldownMS;
        }
        else {
            tossObjectInfo.CooldownLeft -= time.ElapsedMsDelta;
        }

        return BehaviorTickState.BehaviorActive;
    }
}