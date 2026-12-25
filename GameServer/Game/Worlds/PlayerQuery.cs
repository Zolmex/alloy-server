using Common.Utilities.Collections;
using GameServer.Game.Entities.Systems;
using GameServer.Utilities;

namespace GameServer.Game.Worlds;

// Goes through the players around a position without allocating. Only looks at the chunks touched by the radius, so the
// cost doesn't depend on how many players are in the world
public struct PlayerQuery {
    private readonly ChunkMap _chunkMap;
    private readonly EntityStatsManager _stats;
    private readonly float _x;
    private readonly float _y;
    private readonly float _radiusSqr;
    private readonly int _minX;
    private readonly int _maxX;
    private readonly int _maxY;

    private int _chunkX;
    private int _chunkY;
    private int _index = -1;

    public EntityId Current { get; private set; }

    public PlayerQuery(ChunkMap chunkMap, EntityStatsManager stats, float x, float y, float radiusSqr) {
        _chunkMap = chunkMap;
        _stats = stats;
        _x = x;
        _y = y;
        _radiusSqr = radiusSqr;

        // Capped to the map so the largest ones don't overflow
        var radius = MathF.Min(MathF.Sqrt(radiusSqr), Math.Max(chunkMap.Width, chunkMap.Height) * Chunk.CHUNK_SIZE);
        _minX = Math.Max(0, (int)(x - radius) / Chunk.CHUNK_SIZE);
        _maxX = Math.Min(chunkMap.Width - 1, (int)(x + radius) / Chunk.CHUNK_SIZE);
        _maxY = Math.Min(chunkMap.Height - 1, (int)(y + radius) / Chunk.CHUNK_SIZE);
        _chunkX = _minX;
        _chunkY = Math.Max(0, (int)(y - radius) / Chunk.CHUNK_SIZE);
    }

    public bool MoveNext() {
        for (; _chunkY <= _maxY; _chunkY++) {
            for (; _chunkX <= _maxX; _chunkX++) {
                var players = _chunkMap.Chunks[_chunkX, _chunkY].Players;
                while (players != null && ++_index < players.Count) {
                    var id = players[_index];
                    ref var stats = ref _stats.Get(id);
                    if (stats.Id == EntityId.Null || stats.DistSqr(_x, _y) > _radiusSqr)
                        continue;

                    Current = id;
                    return true;
                }

                _index = -1;
            }

            _chunkX = _minX;
        }

        return false;
    }

    public PlayerQuery GetEnumerator() => this;
}
