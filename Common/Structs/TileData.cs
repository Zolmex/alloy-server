using Common.Network;

namespace Common.Structs;

// What the client needs to know about a tile
public readonly struct TileData {
    public readonly short X;
    public readonly short Y;
    public readonly ushort GroundType;

    public TileData(int x, int y, ushort groundType) {
        X = (short)x;
        Y = (short)y;
        GroundType = groundType;
    }

    public void Write(ref SpanWriter wtr) {
        wtr.Write(X);
        wtr.Write(Y);
        wtr.Write(GroundType);
    }
}
