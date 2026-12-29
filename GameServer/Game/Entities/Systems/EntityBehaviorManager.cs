using System.Collections.Concurrent;
using Common.Game;
using Common.Resources.Xml;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Systems;

public class EntityBehaviorManager(World world, int capacity) : ManagerBase<EntityBehavior>(world, capacity) {
    private const int ACTIVE_RADIUS = 2; // In chunks

    private static readonly Logger _log = new(typeof(EntityBehaviorManager));
    private static readonly ConcurrentDictionary<string, bool> _loggedErrors = []; // A broken behavior fails on every tick

    private readonly PooledList<EntityId> _active = new();
    private bool[] _activeChunks = []; // Indexed by GetChunkIndex

    public override void Tick(ref RealmTime time) {
        // Realms have tens of thousands of enemies, only the ones close to a player do anything
        if (_world.Users.IsEmpty)
            return;

        FindActiveChunks();
        FindActiveEntities(); // They can move to another chunk while ticking, so they have to be known beforehand
        foreach (var id in _active) {
            try {
                Get(id).Tick(ref time);
            }
            catch (Exception ex) { // One broken behavior can't take the whole server down
                LogError(id, ex);
            }
        }

        TickProfiler.AddEnemies(_active.Count, Set.Count - 1); // The first one is never used
    }

    // Each error is only logged once per kind of enemy
    private void LogError(EntityId id, Exception ex) {
        var type = _world.Entities.Get(id).ObjectType;
        var name = XmlLibrary.ObjectDescs.TryGetValue(type, out var desc) ? desc.ObjectId : $"0x{type:x4}"; // Can't fail here
        if (_loggedErrors.TryAdd($"{name}{ex.GetType()}{ex.StackTrace}", true))
            _log.Error($"Error in the behavior of '{name}': {ex}");
    }

    private void FindActiveEntities() {
        _active.Reset();
        for (var i = 0; i < _activeChunks.Length; i++) {
            if (!_activeChunks[i])
                continue;

            foreach (var en in _world.Map.GetChunkAt(i % _world.Map.ChunkWidth, i / _world.Map.ChunkWidth).Entities)
                if (en.Type is EntityType.Enemy or EntityType.Character or EntityType.Ally)
                    _active.Add(en.Id);
        }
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

    private int GetChunkIndex(WorldPosData pos) {
        var x = Chunk.GetIndex(pos.X, _world.Map.ChunkWidth);
        var y = Chunk.GetIndex(pos.Y, _world.Map.ChunkHeight);
        return y * _world.Map.ChunkWidth + x;
    }
}
