using Common.Game;
using Common.Structs;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Systems;

public class EntityBehaviorManager(World world, int capacity) : ManagerBase<EntityBehavior>(world, capacity) {
    private const int ACTIVE_RADIUS = 2; // In chunks

    private bool[] _activeChunks = []; // Indexed by GetChunkIndex

    public override void Tick(ref RealmTime time) {
        // Realms have tens of thousands of enemies, only the ones close to a player do anything
        if (_world.Users.IsEmpty)
            return;

        FindActiveChunks();
        var active = 0;
        foreach (ref var behavior in this) {
            if (!_activeChunks[GetChunkIndex(_world.EntityStats.Get(behavior.Id).Pos)])
                continue;

            active++;
            behavior.Tick(ref time);
        }

        TickProfiler.AddEnemies(active, Set.Count - 1); // The first one is never used
    }

    private void FindActiveChunks() {
        var width = _world.Map.ChunkWidth;
        var height = _world.Map.ChunkHeight;
        if (_activeChunks.Length == 0) // The map doesn't exist yet when this gets created
            _activeChunks = new bool[width * height];
        else
            Array.Clear(_activeChunks);

        foreach (var (playerId, _) in _world.Users) {
            var index = GetChunkIndex(_world.EntityStats.Get(playerId).Pos);
            var chunkX = index % width;
            var chunkY = index / width;
            for (var y = Math.Max(0, chunkY - ACTIVE_RADIUS); y <= Math.Min(height - 1, chunkY + ACTIVE_RADIUS); y++)
                for (var x = Math.Max(0, chunkX - ACTIVE_RADIUS); x <= Math.Min(width - 1, chunkX + ACTIVE_RADIUS); x++)
                    _activeChunks[y * width + x] = true;
        }
    }

    // Anything out of bounds belongs to the closest chunk
    private int GetChunkIndex(WorldPosData pos) {
        var x = Math.Clamp((int)pos.X / Chunk.CHUNK_SIZE, 0, _world.Map.ChunkWidth - 1);
        var y = Math.Clamp((int)pos.Y / Chunk.CHUNK_SIZE, 0, _world.Map.ChunkHeight - 1);
        return y * _world.Map.ChunkWidth + x;
    }
}
