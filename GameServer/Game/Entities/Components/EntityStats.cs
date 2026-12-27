using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Numerics;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Resources.Xml;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Projectiles;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Components;

public struct EntityStats : IEntityIdentifiable, IChangeTracked, IDisposable {
    public const int STAT_COUNT = (int)StatType.StatTypeCount;

    // What entities start with, by object type and the size they have in the map (0 for the normal one). Realms have
    // hundreds of thousands of objects that never change
    private static readonly ConcurrentDictionary<(ushort ObjectType, int Size), DefaultStats> _defaults = new();

    private const int ENEMY_HISTORY = 160; // One for each tick that it moves, has to cover how late clients can be
    private const int PLAYER_HISTORY = 512; // Also has to cover how long projectiles last
    private const float WALK_STEP = 0.4f; // Has to be under half a tile, or it could skip walls

    private record DefaultStats(StatValue[] Values, BitMask256 Mask);

    public EntityId Id { get; set; }
    public bool Changed { get; set; }

    public WorldPosData Pos;
    public WorldPosData PrevPos;
    public WorldPosData SpawnPos;
    public PositionHistory History { get; private set; } // Null if it has never moved, except for players
    public BitMask256 Flags;
    
    public StatValue[] Stats { get; private set; } // Shared with every entity of the same type until one of them changes
    public StatData[] StatUpdates { get; private set; } // Null when there aren't any
    public BitMask256 PublicMask;
    public BitMask256 PrivateMask;
    public int StatUpdateCount;
    public bool PositionUpdate;
    public readonly EntityType Type;

    private readonly World _world;
    private BitMask256 _statUpdatesMask;
    private bool _ownsStats = false;
    private bool _spawnSet = false;
    private bool _hasPrevPos = false;

    public EntityStats(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
        Type = en.Type;
        if (Type == EntityType.Player)
            History = new PositionHistory(PLAYER_HISTORY);

        // Players get all of these when they first see the entity, so they don't count as updates
        UseDefaults(en.ObjectType, 0);
    }

    // To be called right after adding it to the world. Trees that have the same size share their stats, a copy for each one
    // would take a lot of memory
    public void SetMapSize(ushort objectType, int size) {
        if (_ownsStats)
            Set(StatType.Size, size);
        else
            UseDefaults(objectType, size);
    }

    private void UseDefaults(ushort objectType, int size) {
        var defaults = _defaults.GetOrAdd((objectType, size), CreateDefaults);
        Stats = defaults.Values;
        PublicMask = PrivateMask = defaults.Mask;
    }

    private static DefaultStats CreateDefaults((ushort ObjectType, int Size) key) {
        var desc = XmlLibrary.ObjectDescs[key.ObjectType];
        var values = new StatValue[STAT_COUNT];
        values[(int)StatType.Name] = StatValue.FromString(desc.ObjectId);
        values[(int)StatType.HP] = StatValue.FromInt(desc.MaxHP);
        values[(int)StatType.MaxHP] = StatValue.FromInt(desc.MaxHP);
        if (desc.Defense != 0)
            values[(int)StatType.Defense] = StatValue.FromInt(desc.Defense);
        if (key.Size != 0)
            values[(int)StatType.Size] = StatValue.FromInt(key.Size);

        var mask = new BitMask256();
        for (var i = 0; i < STAT_COUNT; i++)
            if (values[i].HasValue)
                mask.Set(i);
        return new DefaultStats(values, mask);
    }

    public float GetSpeed(float speed) {
        ref var conditions = ref _world.EntityConditions.Get(Id);
        if (Type != EntityType.Player && conditions.Has(ConditionEffectIndex.Paralyzed))
            return 0;

        if (conditions.Has(ConditionEffectIndex.Slowed))
            return 1;

        if (conditions.Has(ConditionEffectIndex.Speedy) || conditions.Has(ConditionEffectIndex.NinjaSpeedy))
            speed *= 1.5f;

        if (Type == EntityType.Player) {
            var tile = _world.Map[(int)Pos.X, (int)Pos.Y];
            return tile.Exists ? speed * tile.Desc.Speed : speed; // Sink level is not supported so just use the tile speed
        }

        return speed;
    }
    
    public void MoveTowards(ref RealmTime time, ref WorldPosData moveTo, float tilesPerSecond,
        bool throughWalls = false) {
        var angle = this.GetAngleBetween(moveTo);
        var dist = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        var speed = GetSpeed(tilesPerSecond) * (time.ElapsedMsDelta / 1000f);
        dist *= speed;

        if (moveTo.DistSqr(Pos) < dist.LengthSquared()) {
            // If the distance we're about to move is greater than the distance to the desired position, set position to the desired position
            if (throughWalls)
                Move(moveTo.X, moveTo.Y);
            else
                Walk(moveTo.X, moveTo.Y);
            return;
        }

        if (throughWalls)
            Move(Pos + dist);
        else
            Walk(Pos + dist);
    }

    public void Walk(in Vector2 vec) {
        Walk(vec.X, vec.Y);
    }

    // Same as Move, but walls and objects that occupy their tile are in the way. It slides along them
    public void Walk(float newX, float newY) {
        var x = Pos.X;
        var y = Pos.Y;
        var dx = newX - x;
        var dy = newY - y;
        if (!float.IsFinite(dx) || !float.IsFinite(dy))
            return;

        var steps = (int)MathF.Ceiling(MathF.Max(MathF.Abs(dx), MathF.Abs(dy)) / WALK_STEP);
        for (var i = 0; i < steps; i++)
            _world.Map.WalkStep(ref x, ref y, x + dx / steps, y + dy / steps);
        Move(x, y);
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

        if (!_ownsStats) {
            var stats = ArrayPool<StatValue>.Shared.Rent(STAT_COUNT);
            Stats.AsSpan(0, STAT_COUNT).CopyTo(stats);
            Stats = stats;
            _ownsStats = true;
        }

        Stats[id] = sv;
        _statUpdatesMask.Set(id);
        _world.EntityStats.MarkChanged(Id);
        if (statType == StatType.HP)
            _world.EntityCombat.MarkChanged(Id); // Takes care of deaths

        if (!isPrivate)
            PublicMask.Set(id);
        PrivateMask.Set(id);
    }

    // Players were already told about its position on this tick
    private void UpdateHistory(ref RealmTime time) {
        if (_hasPrevPos && PrevPos == Pos)
            return;

        if (History == null && _hasPrevPos && Type is EntityType.Enemy or EntityType.Character or EntityType.Ally) {
            History = new PositionHistory(ENEMY_HISTORY);
            History.Add(long.MinValue, PrevPos);
        }

        History?.Add(time.TotalElapsedMs, Pos);
        PrevPos = Pos;
        _hasPrevPos = true;
    }

    public void Tick(ref RealmTime time) {
        UpdateHistory(ref time);

        StatUpdateCount = 0;
        if (_statUpdatesMask.IsEmpty)
            ReturnStatUpdates();
        else {
            StatUpdates ??= ArrayPool<StatData>.Shared.Rent(STAT_COUNT);
            for (var i = _statUpdatesMask.NextSetBit(0); i != -1; i = _statUpdatesMask.NextSetBit(i + 1))
                StatUpdates[StatUpdateCount++] = new StatData((StatType)i, Stats[i]);
            _statUpdatesMask.Clear();
        }

        PositionUpdate = false;
    }

    public void Dispose() {
        if (_ownsStats)
            ArrayPool<StatValue>.Shared.Return(Stats);
        ReturnStatUpdates();
    }

    private void ReturnStatUpdates() {
        if (StatUpdates != null)
            ArrayPool<StatData>.Shared.Return(StatUpdates);
        StatUpdates = null;
    }
}