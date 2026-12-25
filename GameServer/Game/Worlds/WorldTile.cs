using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities.Collections;

namespace GameServer.Game.Worlds;

[Flags]
public enum TileFlags : byte {
    None = 0,
    BlocksSight = 1 << 0,
    FullOccupy = 1 << 1,
    EnemyOccupySquare = 1 << 2,
    OccupySquare = 1 << 3
}

// Access to a single tile of a world. The data is stored in WorldMap, this only knows where to find it.
// Check Exists before using a tile that could be out of bounds
public readonly struct WorldTile {
    public readonly int X;
    public readonly int Y;

    private readonly WorldMap _map;

    public WorldTile(WorldMap map, int x, int y) {
        _map = map;
        X = x;
        Y = y;
    }

    public bool Exists => _map != null;
    public IntPoint Pos => new(X, Y);
    public TileDesc Desc => XmlLibrary.TileDescs[GroundType];
    public ushort ObjectType => _map.GetObjectType(X, Y);
    public TileFlags Flags => _map.GetFlags(X, Y);

    public ushort GroundType {
        get => _map.GetGroundType(X, Y);
        set => _map.SetGroundType(X, Y, value);
    }

    // Static entity that occupies the tile
    public EntityId ObjectId {
        get => _map.GetObjectId(X, Y);
        set => _map.SetObjectId(X, Y, value);
    }

    public void SetObject(ObjectDesc desc) {
        _map.SetObject(X, Y, desc);
    }
}
