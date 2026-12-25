using Common.Game;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class EntityBehaviorManager(World world, int capacity) : ManagerBase<EntityBehavior>(world, capacity) {
    private const int ACTIVE_RADIUS = 2; // In chunks

    private readonly HashSet<(int X, int Y)> _activeChunks = [];

    public override void Tick(ref RealmTime time) {
        // Realms have tens of thousands of enemies, only the ones close to a player do anything
        _activeChunks.Clear();
        foreach (var (playerId, _) in _world.Users) {
            var pos = _world.EntityStats.Get(playerId).Pos;
            var chunkX = (int)pos.X / Chunk.CHUNK_SIZE;
            var chunkY = (int)pos.Y / Chunk.CHUNK_SIZE;
            for (var y = chunkY - ACTIVE_RADIUS; y <= chunkY + ACTIVE_RADIUS; y++)
                for (var x = chunkX - ACTIVE_RADIUS; x <= chunkX + ACTIVE_RADIUS; x++)
                    _activeChunks.Add((x, y));
        }

        if (_activeChunks.Count == 0)
            return;

        foreach (ref var behavior in this) {
            var pos = _world.EntityStats.Get(behavior.Id).Pos;
            if (_activeChunks.Contains(((int)pos.X / Chunk.CHUNK_SIZE, (int)pos.Y / Chunk.CHUNK_SIZE)))
                behavior.Tick(ref time);
        }
    }
}
