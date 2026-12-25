using Common.Structs;

namespace GameServer.Game.Entities.Components;

// A set of tiles that can't be further than a given radius from its center, in each axis
public struct TileWindow {
    private readonly ulong[] _rows;
    private int _minX;
    private int _minY;

    public TileWindow(int radius) {
        _rows = new ulong[radius * 2 + 1];
        if (_rows.Length > 64)
            throw new ArgumentOutOfRangeException(nameof(radius)); // Each row has to fit in 64 bits
    }

    public void Reset(IntPoint center) {
        Array.Clear(_rows);
        _minX = center.X - _rows.Length / 2;
        _minY = center.Y - _rows.Length / 2;
    }

    // Returns false if it was already there
    public bool Add(IntPoint pos) {
        ref var row = ref _rows[pos.Y - _minY];
        var mask = 1ul << (pos.X - _minX);
        if ((row & mask) != 0)
            return false;

        row |= mask;
        return true;
    }

    public readonly bool Contains(int x, int y) {
        x -= _minX;
        y -= _minY;
        return x >= 0 && x < _rows.Length && y >= 0 && y < _rows.Length && (_rows[y] & (1ul << x)) != 0;
    }
}
