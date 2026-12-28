using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Resources.Xml;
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
    // What was in each tile before its object was removed or replaced, by index. Clients take a while to find out
    private readonly Dictionary<int, (TileFlags Flags, long RemovedAt)> _oldFlags = [];

    public const ushort EMPTY_GROUND = 0xFF; // There's nothing on the tile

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

    // Includes the flags of the last object if it was still there at the given world time
    public TileFlags GetFlagsSince(int x, int y, long worldTime) {
        var index = GetIndex(x, y);
        var flags = _flags[index];
        return _oldFlags.TryGetValue(index, out var old) && old.RemovedAt >= worldTime ? flags | old.Flags : flags;
    }

    public EntityId GetObjectId(int x, int y) => _objectIds[GetIndex(x, y)];

    // Empty tiles do too, some walls (like the ones in ice caves) don't and other rooms could be seen through them
    public bool BlocksSight(int x, int y) {
        var index = GetIndex(x, y);
        return _groundTypes[index] == EMPTY_GROUND || (_flags[index] & TileFlags.BlocksSight) != 0;
    }

    public void SetGroundType(int x, int y, ushort type) {
        var index = GetIndex(x, y);
        if ((type == EMPTY_GROUND) != (_groundTypes[index] == EMPTY_GROUND))
            SightVersion++;

        _groundTypes[index] = type;
    }

    public void SetObjectId(int x, int y, EntityId id) => _objectIds[GetIndex(x, y)] = id;

    // Leaves the tile empty if there's no object
    public void SetObject(int x, int y, ObjectDesc desc) {
        var index = GetIndex(x, y);
        var flags = desc == null
            ? TileFlags.None
            : MakeFlags(desc.BlocksSight, desc.FullOccupy, desc.EnemyOccupySquare, desc.OccupySquare);
        if (((flags ^ _flags[index]) & TileFlags.BlocksSight) != 0)
            SightVersion++;

        if ((_flags[index] & ~flags) != 0)
            _oldFlags[index] = (_flags[index], GameLogic.WorldTime.TotalElapsedMs);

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

    public Chunk GetChunkAt(int chunkX, int chunkY) => _chunkMap.Chunks[chunkX, chunkY];

    // Has to be called every time that the position of an entity changes
    public void EntityMoved(EntityId id, float x, float y) {
        _chunkMap.Update(ref _world.Entities.Get(id), x, y);
    }

    public void EntityRemoved(EntityId id) {
        _chunkMap.Remove(id);
    }

    public int SceneryVersion => _chunkMap.SceneryVersion;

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

    private bool IsOccupied(float x, float y, TileFlags flags) {
        return x < 0 || y < 0 || !Contains((int)x, (int)y) || (GetFlags((int)x, (int)y) & flags) != 0;
    }

    // Whether there's enough space to stand here. Walls and anything else with FullOccupy need half a tile of distance
    private bool HasSpace(float x, float y) {
        if (IsOccupied(x, y, TileFlags.FullOccupy | TileFlags.EnemyOccupySquare | TileFlags.OccupySquare))
            return false;

        var fracX = x - (int)x;
        var fracY = y - (int)y;
        var sideX = fracX < 0.5f ? -1 : fracX > 0.5f ? 1 : 0; // Closest neighbors, there aren't any from the middle
        var sideY = fracY < 0.5f ? -1 : fracY > 0.5f ? 1 : 0;
        return (sideX == 0 || !IsOccupied(x + sideX, y, TileFlags.FullOccupy)) &&
               (sideY == 0 || !IsOccupied(x, y + sideY, TileFlags.FullOccupy)) &&
               (sideX == 0 || sideY == 0 || !IsOccupied(x + sideX, y + sideY, TileFlags.FullOccupy));
    }

    // Moves less than half a tile, stopping at what's in the way. The space only changes between halves of a tile
    public void WalkStep(ref float x, ref float y, float newX, float newY) {
        var crossesX = (x % 0.5f == 0 && newX != x) || MathF.Floor(x * 2) != MathF.Floor(newX * 2);
        var crossesY = (y % 0.5f == 0 && newY != y) || MathF.Floor(y * 2) != MathF.Floor(newY * 2);
        if ((!crossesX && !crossesY) || HasSpace(newX, newY) ||
            IsOccupied(x, y, TileFlags.FullOccupy | TileFlags.EnemyOccupySquare | TileFlags.OccupySquare)) { // Let it out
            x = newX;
            y = newY;
            return;
        }

        var edgeX = crossesX ? GetEdge(x, newX) : newX;
        var edgeY = crossesY ? GetEdge(y, newY) : newY;
        if (crossesX && crossesY) { // Slide towards the side that it's moving to the most, if possible
            var preferX = MathF.Abs(newX - edgeX) > MathF.Abs(newY - edgeY);
            if (preferX && HasSpace(newX, edgeY))
                edgeX = newX;
            else if (HasSpace(edgeX, newY))
                edgeY = newY;
            else if (!preferX && HasSpace(newX, edgeY))
                edgeX = newX;
        }

        x = edgeX;
        y = edgeY;
    }

    // Last position before entering the next half of a tile
    private static float GetEdge(float from, float to) {
        var edge = (int)(MathF.Max(from, to) * 2) / 2f;
        return to > from && (int)edge > (int)from ? edge - 0.01f : edge;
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

                    var size = map.GetObjectSize(spX, spY);
                    if (size != 0)
                        enStats.SetMapSize(entity.ObjectType, size);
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

    // Doesn't include scenery
    public EntityQuery GetEntitiesWithin(WorldPosData pos, float radiusSqr)
        => new(_chunkMap, false, pos.X, pos.Y, radiusSqr);

    public EntityQuery GetSceneryWithin(WorldPosData pos, float radiusSqr)
        => new(_chunkMap, true, pos.X, pos.Y, radiusSqr);

    // Finds entities by the name of their type, players and anything else with a custom name can't be found with it
    private EntityQuery GetEntitiesOfType(string name, float x, float y, float radiusSqr) {
        var desc = name == null ? null : XmlLibrary.Id2Object(name);
        if (desc == null)
            return default;

        var scenery = Entity.ResolveType(desc.ObjectType) == EntityType.StaticObject;
        return new EntityQuery(_chunkMap, scenery, x, y, radiusSqr, desc.ObjectType);
    }

    // Players that can't be seen are ignored by anything that looks for a target
    private bool IsTargetable(EntityId playerId) {
        return !_world.EntityConditions.Get(playerId).Has(ConditionEffectIndex.Invisible) && !_world.IsHidden(playerId);
    }

    public EntityId GetNearestTarget(WorldPosData pos, float radiusSqr) => GetTarget(pos, radiusSqr, TargetOrder.Nearest);

    public EntityId GetFarthestTarget(WorldPosData pos, float radiusSqr) => GetTarget(pos, radiusSqr, TargetOrder.Farthest);

    public EntityId GetRandomTarget(WorldPosData pos, float radiusSqr) => GetTarget(pos, radiusSqr, TargetOrder.Random);

    // What enemies go after. Players are only targeted when there isn't any decoy in range
    private EntityId GetTarget(WorldPosData pos, float radiusSqr, TargetOrder order) {
        var picker = new TargetPicker(order);
        foreach (var id in _world.AllyEntities.Decoys) {
            var dist = _world.EntityStats.Get(id).DistSqr(pos.X, pos.Y);
            if (dist <= radiusSqr)
                picker.Add(id, dist);
        }

        if (picker.Target != EntityId.Null)
            return picker.Target;

        foreach (var id in GetPlayersWithin(pos, radiusSqr))
            if (IsTargetable(id))
                picker.Add(id, _world.EntityStats.Get(id).DistSqr(pos.X, pos.Y));

        return picker.Target;
    }

    private enum TargetOrder {
        Nearest,
        Farthest,
        Random
    }

    private struct TargetPicker(TargetOrder order) {
        private float _bestDist;
        private int _count;

        public EntityId Target { get; private set; } = EntityId.Null;

        public void Add(EntityId id, float dist) {
            _count++;
            var isBetter = order switch {
                TargetOrder.Nearest => dist < _bestDist,
                TargetOrder.Farthest => dist > _bestDist,
                // Every target ends up with the same chance of being picked, without having to store them
                _ => Random.Shared.Next(_count) == 0
            };
            if (_count != 1 && !isBetter)
                return;

            _bestDist = dist;
            Target = id;
        }
    }

    public bool AnyPlayerWithin(WorldPosData pos, float radiusSqr) {
        foreach (var _ in GetPlayersWithin(pos, radiusSqr))
            return true;

        return false;
    }

    public PlayerQuery GetPlayersWithin(WorldPosData pos, float radiusSqr)
        => GetPlayersWithin(pos.X, pos.Y, radiusSqr);

    public PlayerQuery GetPlayersWithin(float x, float y, float radiusSqr)
        => new(_chunkMap, _world.EntityStats, x, y, radiusSqr);

    // The ones that return an IEnumerable allocate, there are cheaper methods to only check if there's any or count them
    public IEnumerable<User> GetUsersWithin(WorldPosData pos, float radiusSqr)
        => GetUsersWithin(pos.X, pos.Y, radiusSqr);

    public IEnumerable<User> GetUsersWithin(float x, float y, float radiusSqr) {
        foreach (var id in GetPlayersWithin(x, y, radiusSqr))
            if (_world.Users.TryGetValue(id, out var user))
                yield return user;
    }

    public EntityId GetNearestEntityByName(string name, WorldPosData pos, float radiusSqr)
        => GetNearestEntityByName(name, pos.X, pos.Y, radiusSqr);
    
    public EntityId GetNearestEntityByName(string name, float x, float y, float radiusSqr)
        => GetNearest(GetEntitiesOfType(name, x, y, radiusSqr), x, y, EntityId.Null, out _);

    private static EntityId GetNearest(EntityQuery query, float x, float y, EntityId except, out float distSqr) {
        distSqr = float.MaxValue;
        var ret = EntityId.Null;
        foreach (var en in query) {
            var dx = en.X - x;
            var dy = en.Y - y;
            var dist = dx * dx + dy * dy;
            if (dist < distSqr && en.Id != except) {
                distSqr = dist;
                ret = en.Id;
            }
        }

        return ret;
    }

    public EntityId GetNearestOtherEntityByName(WorldPosData pos, EntityId entityId, string name, float radiusSqr)
        => GetNearestOtherEntityByName(pos.X, pos.Y, entityId, name, radiusSqr);
    
    // Looks for any entity when there's no name
    public EntityId GetNearestOtherEntityByName(float x, float y, EntityId entityId, string name, float radiusSqr) {
        if (name != null)
            return GetNearest(GetEntitiesOfType(name, x, y, radiusSqr), x, y, entityId, out _);

        var entity = GetNearest(new EntityQuery(_chunkMap, false, x, y, radiusSqr), x, y, entityId, out var entityDist);
        var scenery = GetNearest(new EntityQuery(_chunkMap, true, x, y, radiusSqr), x, y, entityId, out var sceneryDist);
        return sceneryDist < entityDist ? scenery : entity;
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
        foreach (var name in names)
            foreach (var _ in GetEntitiesOfType(name, pos.X, pos.Y, radiusSqr))
                if (++count >= maxCount)
                    return count;

        return count;
    }

    // These return a copy, so the entities can be moved or removed while going through them
    public List<EntityId> GetEntitiesByName(WorldPosData pos, string name, float radiusSqr)
        => GetEntitiesByName(pos, new ReadOnlySpan<string>(in name), radiusSqr);

    public List<EntityId> GetEntitiesByName(WorldPosData pos, string[] names, float radiusSqr)
        => GetEntitiesByName(pos, names.AsSpan(), radiusSqr);

    private List<EntityId> GetEntitiesByName(WorldPosData pos, ReadOnlySpan<string> names, float radiusSqr) {
        var ret = new List<EntityId>();
        foreach (var name in names)
            foreach (var en in GetEntitiesOfType(name, pos.X, pos.Y, radiusSqr))
                ret.Add(en.Id);

        return ret;
    }

    public void BroadcastNearby(WorldPosData pos, float radiusSqr, Action<User> act)
        => BroadcastNearby(pos.X, pos.Y, radiusSqr, act);

    public void BroadcastNearby(float x, float y, float radiusSqr, Action<User> act) {
        foreach (var id in GetPlayersWithin(x, y, radiusSqr))
            if (_world.Users.TryGetValue(id, out var user))
                act(user);
    }
}