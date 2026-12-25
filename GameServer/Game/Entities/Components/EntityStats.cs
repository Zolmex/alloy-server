using System;
using System.Buffers;
using System.Numerics;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Components;

public struct EntityStats : IEntityIdentifiable, IChangeTracked, IDisposable {
    public const int STAT_COUNT = (int)StatType.StatTypeCount;

    public EntityId Id { get; set; }
    public bool Changed { get; set; }

    public WorldPosData Pos;
    public WorldPosData PrevPos;
    public WorldPosData SpawnPos;
    public BitMask256 Flags;
    
    public readonly StatValue[] Stats;
    public readonly StatData[] StatUpdates;
    public BitMask256 PublicMask;
    public BitMask256 PrivateMask;
    public int StatUpdateCount;
    public bool PositionUpdate;

    private readonly World _world;
    private readonly EntityType _type;
    private BitMask256 _statUpdatesMask;
    private bool _spawnSet = false;

    public EntityStats(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
        _type = en.Type;
        
        Stats = ArrayPool<StatValue>.Shared.Rent(STAT_COUNT);
        Stats.AsSpan(0, STAT_COUNT).Clear();
        
        StatUpdates = ArrayPool<StatData>.Shared.Rent(STAT_COUNT);
        StatUpdates.AsSpan(0, STAT_COUNT).Clear();
        
        Set(StatType.Name, en.Desc.ObjectId);
        Set(StatType.HP, en.Desc.MaxHP);
        Set(StatType.MaxHP, en.Desc.MaxHP);
        if (en.Desc.Defense != 0)
            Set(StatType.Defense, en.Desc.Defense);
    }

    public float GetSpeed(float speed) {
        ref var conditions = ref _world.EntityConditions.Get(Id);
        if (_type != EntityType.Player && conditions.Has(ConditionEffectIndex.Paralyzed))
            return 0;

        if (conditions.Has(ConditionEffectIndex.Slowed))
            return 1;

        if (conditions.Has(ConditionEffectIndex.Speedy))
            speed *= 1.5f;

        if (_type == EntityType.Player) {
            var tile = _world.Map[(int)Pos.X, (int)Pos.Y];
            return tile.Exists ? speed * tile.Desc.Speed : speed; // Sink level is not supported so just use the tile speed
        }

        return speed;
    }
    
    public void MoveTowards(ref RealmTime time, ref WorldPosData moveTo, float tilesPerSecond) {
        var angle = this.GetAngleBetween(moveTo);
        var dist = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        var speed = GetSpeed(tilesPerSecond) * (time.ElapsedMsDelta / 1000f);
        dist *= speed;

        if (moveTo.DistSqr(Pos) < dist.LengthSquared()) {
            // If the distance we're about to move is greater than the distance to the desired position, set position to the desired position
            Move(moveTo.X, moveTo.Y);
            return;
        }

        Move(Pos + dist);
    }
    
    public void Move(in Vector2 vec) {
        Move(vec.X, vec.Y);
    }
    
    public void Move(float newX, float newY) {
        if (Id == EntityId.Null) // The entity doesn't exist anymore
            return;

        if (newX != Pos.X || newY != Pos.Y)
            _world.Map.EntityMoved(Id, newX, newY);

        Pos = new WorldPosData(newX, newY);
        PositionUpdate = true;
        _world.EntityStats.MarkChanged(Id);
        if (!_spawnSet) {
            _spawnSet = true;
            SpawnPos = Pos;
        }
    }

    public int GetInt(StatType s) {
        return Stats[(int)s].IntVal;
    }

    public float GetFloat(StatType s) {
        return Stats[(int)s].FloatVal;
    }

    public string GetString(StatType s) {
        return Stats[(int)s].StrVal;
    }

    public void Set(StatType statType, int value, bool isPrivate = false) {
        SetInternal(statType, StatValue.FromInt(value), isPrivate);
    }

    public void Set(StatType statType, float value, bool isPrivate = false) {
        SetInternal(statType, StatValue.FromFloat(value), isPrivate);
    }

    public void Set(StatType statType, string value, bool isPrivate = false) {
        SetInternal(statType, StatValue.FromString(value), isPrivate);
    }
    
    private void SetInternal(StatType statType, StatValue sv, bool isPrivate) {
        var id = (int)statType;
        if (sv == Stats[id])
            return;

        Stats[id] = sv;
        _statUpdatesMask.Set(id);
        _world.EntityStats.MarkChanged(Id);
        if (statType == StatType.HP)
            _world.EntityCombat.MarkChanged(Id); // Takes care of deaths

        if (!isPrivate)
            PublicMask.Set(id);
        PrivateMask.Set(id);
    }

    public void Tick() {
        PrevPos = Pos;
        
        StatUpdateCount = 0;
        if (!_statUpdatesMask.IsEmpty) {
            for (var i = _statUpdatesMask.NextSetBit(0); i != -1; i = _statUpdatesMask.NextSetBit(i + 1))
                StatUpdates[StatUpdateCount++] = new StatData((StatType)i, Stats[i]);
            _statUpdatesMask.Clear();
        }

        PositionUpdate = false;
    }

    public void Dispose() {
        ArrayPool<StatValue>.Shared.Return(Stats);
        ArrayPool<StatData>.Shared.Return(StatUpdates);
    }
}