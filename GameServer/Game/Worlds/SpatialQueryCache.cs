using System.Runtime.CompilerServices;
using Common.Utilities.Collections;

namespace GameServer.Game.Worlds;

// Shares the results of nearby queries until something moves. They're all stored in the same buffer, which is reused
// after every invalidation
internal sealed class SpatialQueryCache
{
    private const float CACHE_CELL_SIZE = 2f; // quantization grid; tune to taste

    private readonly record struct CacheKey(int CellX, int CellY, float RadiusSqr);

    private readonly Dictionary<CacheKey, ArraySegment<EntityId>> _cache = new(256);
    private EntityId[] _buffer = new EntityId[1024];
    private int _start; // Where the result being written begins
    private int _end;

    // Results can't be used after this
    public void Invalidate()
    {
        _cache.Clear();
        _start = 0;
        _end = 0;
    }

    public bool TryGet(float x, float y, float radiusSqr, out ArraySegment<EntityId> ids)
        => _cache.TryGetValue(MakeKey(x, y, radiusSqr), out ids);

    // Adds an id to the result being written
    public void Write(EntityId id)
    {
        if (_end == _buffer.Length)
            Grow();
        _buffer[_end++] = id;
    }

    public ArraySegment<EntityId> FinishWriting(float x, float y, float radiusSqr)
    {
        var ids = new ArraySegment<EntityId>(_buffer, _start, _end - _start);
        _cache[MakeKey(x, y, radiusSqr)] = ids;
        _start = _end;
        return ids;
    }

    // Finished results keep using the old buffer, so only the one being written has to be moved
    private void Grow()
    {
        var newBuffer = new EntityId[_buffer.Length * 2];
        _buffer.AsSpan(_start, _end - _start).CopyTo(newBuffer);
        _buffer = newBuffer;
        _end -= _start;
        _start = 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static CacheKey MakeKey(float x, float y, float radiusSqr)
    {
        var cx = (int)(x / CACHE_CELL_SIZE);
        var cy = (int)(y / CACHE_CELL_SIZE);
        return new CacheKey(cx, cy, radiusSqr);
    }
}
