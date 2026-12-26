using GameServer.Game.Entities;

namespace GameServer.Game.Worlds;

// Goes through the entities around a position without allocating. Either scenery or everything else, never both
public struct EntityQuery {
    private const int ANY_TYPE = -1;

    private readonly ChunkMap _chunkMap;
    private readonly bool _scenery;
    private readonly int _objectType;
    private readonly float _x;
    private readonly float _y;
    private readonly float _radiusSqr;
    private readonly int _minX;
    private readonly int _maxX;
    private readonly int _maxY;

    private int _chunkX;
    private int _chunkY;
    private int _index = -1;

    public ChunkEntity Current { get; private set; }

    public EntityQuery(ChunkMap chunkMap, bool scenery, float x, float y, float radiusSqr, int objectType = ANY_TYPE) {
        _chunkMap = chunkMap;
        _scenery = scenery;
        _objectType = objectType;
        _x = x;
        _y = y;
        _radiusSqr = radiusSqr;

        // Capped to the map so the largest ones don't overflow
        var radius = MathF.Min(MathF.Sqrt(radiusSqr), Math.Max(chunkMap.Width, chunkMap.Height) * Chunk.CHUNK_SIZE);
        _minX = Chunk.GetIndex(x - radius, chunkMap.Width);
        _maxX = Chunk.GetIndex(x + radius, chunkMap.Width);
        _maxY = Chunk.GetIndex(y + radius, chunkMap.Height);
        _chunkX = _minX;
        _chunkY = Chunk.GetIndex(y - radius, chunkMap.Height);
    }

    public bool MoveNext() {
        if (_chunkMap == null) // Default value, there's nothing to look for
            return false;

        for (; _chunkY <= _maxY; _chunkY++) {
            for (; _chunkX <= _maxX; _chunkX++) {
                var chunk = _chunkMap.Chunks[_chunkX, _chunkY];
                var entities = _scenery ? chunk.Scenery : chunk.Entities;
                while (++_index < entities.Count) {
                    var en = entities[_index];
                    if (_objectType != ANY_TYPE && en.ObjectType != _objectType)
                        continue;

                    var dx = en.X - _x;
                    var dy = en.Y - _y;
                    if (dx * dx + dy * dy > _radiusSqr)
                        continue;

                    Current = en;
                    return true;
                }

                _index = -1;
            }

            _chunkX = _minX;
        }

        return false;
    }

    public EntityQuery GetEnumerator() => this;
}
