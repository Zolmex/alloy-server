using Common.Game;
using Common.Structs;
using Common.Utilities.Collections;

namespace GameServer.Game.Worlds;

public class ChunkMap {

    public readonly int Width;
    public readonly int Height;
    public readonly Chunk[,] Chunks;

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

    // Moves an entity to the chunk at the given position, adding it if it wasn't in any
    public void Update(EntityId id, float x, float y, bool isPlayer) {
        var chunkX = (int)x / Chunk.CHUNK_SIZE;
        var chunkY = (int)y / Chunk.CHUNK_SIZE;
        var chunk = chunkX < 0 || chunkX >= Width || chunkY < 0 || chunkY >= Height ? null : Chunks[chunkX, chunkY];

        if (id.Index >= _memberships.Length)
            Array.Resize(ref _memberships, Math.Max(id.Index + 1, _memberships.Length * 2));

        if (_memberships[id.Index].Chunk == chunk)
            return;

        Remove(id);
        if (chunk == null) // Out of bounds
            return;

        _memberships[id.Index] = new Membership { Chunk = chunk, Slot = chunk.Entities.Count, IsPlayer = isPlayer };
        chunk.Entities.Add(id);
        if (isPlayer)
            (chunk.Players ??= []).Add(id);
    }

    public void Remove(EntityId id) {
        if (id.Index >= _memberships.Length)
            return;

        var membership = _memberships[id.Index];
        if (membership.Chunk == null)
            return;

        var entities = membership.Chunk.Entities;
        if (entities[membership.Slot] != id) // Stale id, its index belongs to another entity now
            return;

        // Swap with the last element to avoid shifting the list
        var last = entities[^1];
        entities[membership.Slot] = last;
        _memberships[last.Index].Slot = membership.Slot;
        entities.RemoveAt(entities.Count - 1);
        _memberships[id.Index] = default;

        if (membership.IsPlayer)
            membership.Chunk.Players.Remove(id);
    }

    // Where an entity is stored, indexed by EntityId.Index
    private struct Membership {
        public Chunk Chunk;
        public int Slot;
        public bool IsPlayer;
    }
}

public class Chunk {
    public const int CHUNK_SIZE = 16;

    public readonly List<EntityId> Entities = [];
    public List<EntityId> Players; // Also in Entities. Null until one enters, most chunks never have any
}