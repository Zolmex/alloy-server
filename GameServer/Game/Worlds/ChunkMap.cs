using System.Runtime.InteropServices;
using Common.Utilities.Collections;
using GameServer.Game.Entities;

namespace GameServer.Game.Worlds;

public class ChunkMap {

    public readonly int Width;
    public readonly int Height;
    public readonly Chunk[,] Chunks;

    // Changes every time that scenery is added or moved
    public int SceneryVersion { get; private set; }

    private Membership[] _memberships = new Membership[256];

    public ChunkMap(int mapWidth, int mapHeight) {
        Width = (int)MathF.Ceiling((float)mapWidth / Chunk.CHUNK_SIZE);
        Height = (int)MathF.Ceiling((float)mapHeight / Chunk.CHUNK_SIZE);
        Chunks = new Chunk[Width, Height];
        for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++) {
                Chunks[x, y] = new Chunk();
            }
    }

    // Sets the position of an entity, adding it if it wasn't in the map
    public void Update(ref Entity en, float x, float y) {
        var id = en.Id;
        if (id == EntityId.Null) // Already left the world
            return;

        var chunk = Chunks[Chunk.GetIndex(x, Width), Chunk.GetIndex(y, Height)];
        if (id.Index >= _memberships.Length)
            Array.Resize(ref _memberships, Math.Max(id.Index + 1, _memberships.Length * 2));

        ref var membership = ref _memberships[id.Index];
        if (membership.Chunk == chunk) {
            ref var entry = ref CollectionsMarshal.AsSpan(chunk.GetList(membership.Type))[membership.Slot];
            entry.X = x;
            entry.Y = y;
            if (membership.Type == EntityType.StaticObject)
                SceneryVersion++;
            return;
        }

        Remove(id);

        var list = chunk.GetList(en.Type);
        membership = new Membership { Chunk = chunk, Slot = list.Count, Type = en.Type };
        list.Add(new ChunkEntity { Id = id, X = x, Y = y, ObjectType = en.ObjectType, Type = en.Type });

        if (en.Type == EntityType.Player)
            (chunk.Players ??= []).Add(id);
        else if (en.Type == EntityType.StaticObject)
            SceneryVersion++;
    }

    public void Remove(EntityId id) {
        if (id.Index >= _memberships.Length)
            return;

        var membership = _memberships[id.Index];
        if (membership.Chunk == null)
            return;

        var list = membership.Chunk.GetList(membership.Type);
        if (list[membership.Slot].Id != id) // Stale id, its index belongs to another entity now
            return;

        // Swap with the last element to avoid shifting the list
        var last = list[^1];
        list[membership.Slot] = last;
        _memberships[last.Id.Index].Slot = membership.Slot;
        list.RemoveAt(list.Count - 1);
        _memberships[id.Index] = default;

        if (membership.Type == EntityType.Player)
            membership.Chunk.Players.Remove(id);
    }

    // Where an entity is stored, indexed by EntityId.Index
    private struct Membership {
        public Chunk Chunk;
        public int Slot;
        public EntityType Type;
    }
}

public class Chunk {
    public const int CHUNK_SIZE = 16;

    public readonly List<ChunkEntity> Entities = []; // Everything except scenery
    public readonly List<ChunkEntity> Scenery = []; // Static objects. There are a lot more of these, and most queries don't need them
    public List<EntityId> Players; // Also in Entities. Null until one enters, most chunks never have any

    // Index of the chunk in one of the axes. Anything out of bounds belongs to the closest chunk
    public static int GetIndex(float pos, int count) => Math.Clamp((int)pos / CHUNK_SIZE, 0, count - 1);

    public List<ChunkEntity> GetList(EntityType type) => type == EntityType.StaticObject ? Scenery : Entities;
}

// A copy of what's needed to search for entities, so queries don't have to look up their components
public struct ChunkEntity {
    public EntityId Id;
    public float X;
    public float Y;
    public ushort ObjectType;
    public EntityType Type;
}
