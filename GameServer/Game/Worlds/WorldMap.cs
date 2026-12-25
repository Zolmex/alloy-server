using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network;
using GameServer.Utilities;

namespace GameServer.Game.Worlds;

public class WorldMap {
    private static readonly Logger _log = new Logger(typeof(WorldMap));

    // The tile won't exist if it's out of bounds. Prefer the getters below in hot paths
    public WorldTile this[int x, int y] => Contains(x, y) ? new WorldTile(this, x, y) : default;

    public readonly Dictionary<TileRegion, HashSet<IntPoint>> Regions = [];

    public readonly MapData Data;

    private readonly World _world;
    private readonly ChunkMap _chunkMap;
    // What can change in each tile, indexed by GetIndex. Everything else is in Data, which is shared between worlds
    private readonly ushort[] _groundTypes;
    private readonly ushort[] _objectTypes;
    private readonly TileFlags[] _flags;
    private readonly EntityId[] _objectIds;

    private readonly SpatialQueryCache _queryCache = new();
    private bool _entitiesChanged;

    public WorldMap(World world, MapData data) {
        _world = world;
        _chunkMap = new ChunkMap(data.Width, data.Height);
        Data = data;

        var tileCount = data.Width * data.Height;
        _groundTypes = new ushort[tileCount];
        _objectTypes = new ushort[tileCount];
        _flags = new TileFlags[tileCount];
        _objectIds = new EntityId[tileCount];
        for (var y = 0; y < data.Height; y++)
            for (var x = 0; x < data.Width; x++) {
                var tile = data.Tiles[x, y];
                var index = GetIndex(x, y);
                _groundTypes[index] = tile.GroundType;
                _objectTypes[index] = tile.ObjectType;
                _flags[index] = MakeFlags(tile.BlocksSight, tile.FullOccupy, tile.EnemyOccupySquare, tile.OccupySquare);
                if (tile.Region == TileRegion.None)
                    continue;
                
                if (!Regions.TryGetValue(tile.Region, out var regions))
                    regions = Regions[tile.Region] = new HashSet<IntPoint>();
                regions.Add(new IntPoint(x, y));
            }
    }

    public int ChunkWidth => _chunkMap.Width;
    public int ChunkHeight => _chunkMap.Height;

    // Changes every time that a tile starts or stops blocking sight
    public int SightVersion { get; private set; }

    public bool Contains(int x, int y) {
        return x >= 0 && x < Data.Width && y >= 0 && y < Data.Height;
    }

    // None of these check that the tile is inside the map
    private int GetIndex(int x, int y) => y * Data.Width + x;
    public ushort GetGroundType(int x, int y) => _groundTypes[GetIndex(x, y)];
    public ushort GetObjectType(int x, int y) => _objectTypes[GetIndex(x, y)];
    public TileFlags GetFlags(int x, int y) => _flags[GetIndex(x, y)];
    public EntityId GetObjectId(int x, int y) => _objectIds[GetIndex(x, y)];
    public bool BlocksSight(int x, int y) => (_flags[GetIndex(x, y)] & TileFlags.BlocksSight) != 0;
    public void SetGroundType(int x, int y, ushort type) => _groundTypes[GetIndex(x, y)] = type;
    public void SetObjectId(int x, int y, EntityId id) => _objectIds[GetIndex(x, y)] = id;

    // Leaves the tile empty if there's no object
    public void SetObject(int x, int y, ObjectDesc desc) {
        var index = GetIndex(x, y);
        var flags = desc == null
            ? TileFlags.None
            : MakeFlags(desc.BlocksSight, desc.FullOccupy, desc.EnemyOccupySquare, desc.OccupySquare);
        if (((flags ^ _flags[index]) & TileFlags.BlocksSight) != 0)
            SightVersion++;

        _objectTypes[index] = desc?.ObjectType ?? 0;
        _flags[index] = flags;
    }

    private static TileFlags MakeFlags(bool blocksSight, bool fullOccupy, bool enemyOccupySquare, bool occupySquare) {
        return (blocksSight ? TileFlags.BlocksSight : TileFlags.None) |
               (fullOccupy ? TileFlags.FullOccupy : TileFlags.None) |
               (enemyOccupySquare ? TileFlags.EnemyOccupySquare : TileFlags.None) |
               (occupySquare ? TileFlags.OccupySquare : TileFlags.None);
    }

    public Chunk GetChunk(int x, int y) {
        return _chunkMap.Chunks[x / Chunk.CHUNK_SIZE, y / Chunk.CHUNK_SIZE];
    }

    public void Tick(ref RealmTime time) {
        // Changes made during a tick are only visible to cached queries on the next one
        if (!_entitiesChanged)
            return;

        _entitiesChanged = false;
        _queryCache.Invalidate();
    }

    public void EntityMoved(EntityId id, float x, float y) {
        _chunkMap.Update(id, x, y);
        _entitiesChanged = true;
    }

    public void EntityRemoved(EntityId id) {
        _chunkMap.Remove(id);
        _entitiesChanged = true;
    }

    public bool IsPassable(int x, int y, bool spawning = false, bool bypassNoWalk = false) {
        var tile = this[x, y];
        if (!tile.Exists)
            return false;

        if (!bypassNoWalk && tile.Desc.NoWalk)
            return false;

        if (tile.ObjectType == 0)
            return true;

        var blocking = TileFlags.FullOccupy | TileFlags.EnemyOccupySquare;
        if (!spawning)
            blocking |= TileFlags.OccupySquare;
        return (tile.Flags & blocking) == 0;
    }

    // Returns the entity of the given type that came with the set piece, if there's any
    public EntityId SpawnSetPiece(string spName, int spawnX, int spawnY, int mapIndex = -1, bool center = false,
        ushort findType = 0) {
        var ret = EntityId.Null;
        if (spawnX < 0 || spawnY < 0 || spawnX >= Data.Width || spawnY >= Data.Height)
            return ret;

        if (!WorldLibrary.MapDatas.TryGetValue(spName, out var setpiece)) {
            _log.Error($"Invalid setpiece: {spName}");
            return ret;
        }

        var map = mapIndex == -1 ? setpiece.RandomElement() : setpiece[mapIndex];
        if (center) {
            spawnX -= map.Width / 2;
            spawnY -= map.Height / 2;
        }

        for (var spY = 0; spY < map.Height; spY++)
            for (var spX = 0; spX < map.Width; spX++) {
                var x = spawnX + spX;
                var y = spawnY + spY;
                if (x < 0 || y < 0 || x >= Data.Width || y >= Data.Height)
                    continue;

                var tile = this[x, y];
                var spTile = map.Tiles[spX, spY];
                if (spTile.GroundType != 255) {
                    tile.GroundType = spTile.GroundType;
                }

                if (spTile.ObjectType != 0xff && spTile.ObjectType != 0) {
                    var entity = new Entity(spTile.ObjectType);
                    if (entity.Desc.Static) {
                        _world.LeaveWorld(tile.ObjectId);
                        tile.SetObject(entity.Desc);
                    }

                    _world.EnterWorld(ref entity);
                    if (entity.ObjectType == findType)
                        ret = entity.Id;
                    if (entity.Desc.Static)
                        tile.ObjectId = entity.Id; // The id is assigned when entering the world
                    ref var enStats = ref _world.EntityStats.Get(entity.Id);
                    enStats.Move(x + 0.5f, y + 0.5f);
                }

                var pos = new IntPoint { X = x, Y = y };
                if (spTile.Region == TileRegion.None) {
                    if (Regions.TryGetValue(Data.Tiles[x, y].Region, out var oldRegion))
                        oldRegion.Remove(pos);
                }
                else {
                    if (!Regions.TryGetValue(spTile.Region, out var newRegion))
                        newRegion = Regions[spTile.Region] = [];
                    newRegion.Add(pos);
                }

                _world.PlayerSights.TileUpdate(pos);
            }

        return ret;
    }

    // The result is shared, and only valid until the next tick
    private ArraySegment<EntityId> GetEntityIdsWithin(float x, float y, float radiusSqr) {
        if (_queryCache.TryGet(x, y, radiusSqr, out var ids))
            return ids;

        var chunkX = (int)x / Chunk.CHUNK_SIZE;
        var chunkY = (int)y / Chunk.CHUNK_SIZE;
        if (chunkX < 0 || chunkX >= _chunkMap.Width || chunkY < 0 || chunkY >= _chunkMap.Height)
            return ArraySegment<EntityId>.Empty;

        // Every chunk touched by the radius, capped to the map so the largest ones don't overflow
        var radius = MathF.Min(MathF.Sqrt(radiusSqr), Math.Max(Data.Width, Data.Height));
        var minX = Math.Max(0, (int)(x - radius) / Chunk.CHUNK_SIZE);
        var maxX = Math.Min(_chunkMap.Width - 1, (int)(x + radius) / Chunk.CHUNK_SIZE);
        var minY = Math.Max(0, (int)(y - radius) / Chunk.CHUNK_SIZE);
        var maxY = Math.Min(_chunkMap.Height - 1, (int)(y + radius) / Chunk.CHUNK_SIZE);
        for (var cY = minY; cY <= maxY; cY++)
            for (var cX = minX; cX <= maxX; cX++)
                foreach (var enId in _chunkMap.Chunks[cX, cY].Entities) {
                    ref var stats = ref _world.EntityStats.Get(enId);
                    if (stats.Id != EntityId.Null && stats.DistSqr(x, y) <= radiusSqr)
                        _queryCache.Write(enId);
                }

        return _queryCache.FinishWriting(x, y, radiusSqr);
    }

    public RefEnumerator<Entity> GetEntitiesWithin(WorldPosData pos, float radiusSqr)
        => GetEntitiesWithin(pos.X, pos.Y, radiusSqr);

    public RefEnumerator<Entity> GetEntitiesWithin(float x, float y, float radiusSqr) {
        return new RefEnumerator<Entity>(_world.Entities.Set, GetEntityIdsWithin(x, y, radiusSqr).AsSpan());
    }
    
    // Players that can't be seen are ignored by anything that looks for a target
    private bool IsTargetable(EntityId playerId) {
        return !_world.EntityConditions.Get(playerId).Has(ConditionEffectIndex.Invisible);
    }

    public EntityId GetRandomPlayer(WorldPosData pos, float radiusSqr) {
        var ret = EntityId.Null;
        var count = 0;
        foreach (var (id, _) in _world.Users) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null || stats.DistSqr(pos.X, pos.Y) > radiusSqr || !IsTargetable(id))
                continue;

            // Every player ends up with the same chance of being picked, without having to store them
            if (Random.Shared.Next(++count) == 0)
                ret = id;
        }

        return ret;
    }

    public EntityId GetNearestPlayer(WorldPosData pos, float radiusSqr)
        => GetNearestPlayer(pos.X, pos.Y, radiusSqr);
    
    public EntityId GetNearestPlayer(float x, float y, float radiusSqr) {
        var min = float.MaxValue;
        var ret = EntityId.Null;
        foreach (var (id, _) in _world.Users) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null || !IsTargetable(id))
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr && dist < min) {
                min = dist;
                ret = stats.Id;
            }
        }

        return ret;
    }

    public bool AnyPlayerWithin(WorldPosData pos, float radiusSqr) {
        foreach (var (id, _) in _world.Users) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id != EntityId.Null && stats.DistSqr(pos.X, pos.Y) <= radiusSqr)
                return true;
        }

        return false;
    }

    // The ones that return an IEnumerable allocate, there are cheaper methods to only check if there's any or count them
    public IEnumerable<EntityId> GetPlayersWithin(WorldPosData pos, float radiusSqr)
        => GetPlayersWithin(pos.X, pos.Y, radiusSqr);

    public IEnumerable<EntityId> GetPlayersWithin(float x, float y, float radiusSqr) {
        foreach (var (id, _) in _world.Users) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null)
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr)
                yield return stats.Id;
        }
    }
    
    public IEnumerable<User> GetUsersWithin(WorldPosData pos, float radiusSqr)
        => GetUsersWithin(pos.X, pos.Y, radiusSqr);

    public IEnumerable<User> GetUsersWithin(float x, float y, float radiusSqr) {
        foreach (var (id, user) in _world.Users) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null)
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr)
                yield return user;
        }
    }

    public EntityId GetNearestEntityByName(string name, WorldPosData pos, float radiusSqr)
        => GetNearestEntityByName(name, pos.X, pos.Y, radiusSqr);
    
    public EntityId GetNearestEntityByName(string name, float x, float y, float radiusSqr) {
        var min = float.MaxValue;
        var ret = EntityId.Null;
        foreach (var id in GetEntityIdsWithin(x, y, radiusSqr)) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null)
                continue;
            
            if (stats.GetString(StatType.Name) != name)
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr && dist < min) {
                min = dist;
                ret = stats.Id;
            }
        }

        return ret;
    }
    
    public EntityId GetNearestOtherEntityByName(WorldPosData pos, EntityId entityId, string name, float radiusSqr)
        => GetNearestOtherEntityByName(pos.X, pos.Y, entityId, name, radiusSqr);
    
    public EntityId GetNearestOtherEntityByName(float x, float y, EntityId entityId, string name, float radiusSqr) {
        var min = float.MaxValue;
        var ret = EntityId.Null;
        foreach (var id in GetEntityIdsWithin(x, y, radiusSqr)) {
            if (id == entityId)
                continue;
            
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null)
                continue;
            
            if (name != null && stats.GetString(StatType.Name) != name)
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr && dist < min) {
                min = dist;
                ret = stats.Id;
            }
        }

        return ret;
    }
    
    public bool AnyEntityByName(WorldPosData pos, string name, float radiusSqr)
        => CountEntitiesByName(pos, new ReadOnlySpan<string>(in name), radiusSqr, 1) != 0;

    public bool AnyEntityByName(WorldPosData pos, string[] names, float radiusSqr)
        => CountEntitiesByName(pos, names, radiusSqr, 1) != 0;

    public int CountEntitiesByName(WorldPosData pos, string name, float radiusSqr)
        => CountEntitiesByName(pos, new ReadOnlySpan<string>(in name), radiusSqr, int.MaxValue);

    public int CountEntitiesByName(WorldPosData pos, string[] names, float radiusSqr)
        => CountEntitiesByName(pos, names, radiusSqr, int.MaxValue);

    // Stops as soon as it finds the given amount
    private int CountEntitiesByName(WorldPosData pos, ReadOnlySpan<string> names, float radiusSqr, int maxCount) {
        var count = 0;
        foreach (var id in GetEntityIdsWithin(pos.X, pos.Y, radiusSqr).AsSpan()) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null || stats.DistSqr(pos.X, pos.Y) > radiusSqr ||
                names.IndexOf(stats.GetString(StatType.Name)) == -1)
                continue;

            if (++count >= maxCount)
                break;
        }

        return count;
    }

    public IEnumerable<EntityId> GetEntitiesByName(WorldPosData pos, string name, float radiusSqr)
        => GetEntitiesByName(pos.X, pos.Y, name, radiusSqr);
    
    public IEnumerable<EntityId> GetEntitiesByName(float x, float y, string name, float radiusSqr) {
        foreach (var id in GetEntityIdsWithin(x, y, radiusSqr)) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null)
                continue;
            
            if (stats.GetString(StatType.Name) != name)
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr)
                yield return id;
        }
    }
    
    public IEnumerable<EntityId> GetEntitiesByName(WorldPosData pos, string[] names, float radiusSqr)
        => GetEntitiesByName(pos.X, pos.Y, names, radiusSqr);
    
    public IEnumerable<EntityId> GetEntitiesByName(float x, float y, string[] names, float radiusSqr) {
        foreach (var id in GetEntityIdsWithin(x, y, radiusSqr)) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null)
                continue;
            
            if (!names.Contains(stats.GetString(StatType.Name)))
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr)
                yield return id;
        }
    }

    public EntityId GetFarthestPlayer(WorldPosData pos, float radiusSqr)
        => GetFarthestPlayer(pos.X, pos.Y, radiusSqr);
    
    public EntityId GetFarthestPlayer(float x, float y, float radiusSqr) {
        var max = -1f;
        var ret = EntityId.Null;
        foreach (var id in _world.Users.Keys) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null || !IsTargetable(id))
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr && dist > max) {
                max = dist;
                ret = stats.Id;
            }
        }

        return ret;
    }

    public void BroadcastNearby(WorldPosData pos, float radiusSqr, Action<User> act)
        => BroadcastNearby(pos.X, pos.Y, radiusSqr, act);

    public void BroadcastNearby(float x, float y, float radiusSqr, Action<User> act) {
        foreach (var (id, user) in _world.Users) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null)
                continue;
            
            var dist = stats.DistSqr(x, y);
            if (dist <= radiusSqr)
                act(user);
        }
    }
}