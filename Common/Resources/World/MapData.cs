using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Common.Network;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using Ionic.Zlib;
using Newtonsoft.Json;

namespace Common.Resources.World;

public enum TileRegion {
    None,
    Spawn = 0x01,
    Realm_Portals = 0x02,
    Store_1 = 0x03,
    Store_2 = 0x04,
    Store_3 = 0x05,
    Store_4 = 0x06,
    Store_5 = 0x07,
    Store_6 = 0x08,
    Store_7 = 0x11,
    Store_8 = 0x12,
    Store_9 = 0x13,
    Store_10 = 0x15,
    Store_11 = 0x16,
    Store_12 = 0x17,
    Store_13 = 0x18,
    Store_14 = 0x1a,
    Store_15 = 0x1b,
    Store_16 = 0x1c,
    Store_17 = 0x1d,
    Store_18 = 0x1e,
    Store_19 = 0x1f,
    Store_20 = 0x20,
    Store_21 = 0x21,
    Store_22 = 0x22,
    Store_23 = 0x23,
    Store_24 = 0x24,
    Store_25 = 0x2a,
    Store_26 = 0x2b,
    Store_27 = 0x2c,
    Store_28 = 0x2d,
    Store_29 = 0x2e,
    Store_30 = 0x2f,
    Store_31 = 0x30,
    Store_32 = 0x31,
    Store_33 = 0x32,
    Store_34 = 0x33,
    Store_35 = 0x34,
    Store_36 = 0x35,
    Store_37 = 0x36,
    Store_38 = 0x37,
    Store_39 = 0x38,
    Store_40 = 0x39,
    Vault = 0x09,
    Loot = 0x0a,
    Defender = 0x0b,
    Hallway = 0x0c,
    Enemy = 0x0d,
    Hallway_1 = 0x0e,
    Hallway_2 = 0x0f,
    Hallway_3 = 0x10,
    Gifting_Chest = 0x14,
    PetRegion = 0x25,
    Outside_Arena = 0x26,
    Item_Spawn_Point = 0x27,
    Arena_Central_Spawn = 0x28,
    Arena_Edge_Spawn = 0x29,
    Quest_Monster_Region = 0x30,
    Quest_Monster_Region_2 = 0x3a
}

public struct json_dat {
    public byte[] data { get; set; }
    public loc[] dict { get; set; }
    public int height { get; set; }
    public int width { get; set; }
}

public struct loc {
    public string ground { get; set; }
    public obj[] objs { get; set; }
    public obj[] regions { get; set; }
}

public struct obj {
    public string id { get; set; }
    public string name { get; set; }
}

// What a tile has in the map's file, shared by every world that uses it. Use WorldTile for anything that changes in-game.
// Realms have millions of these: without references the GC doesn't have to go through them, so data that few tiles have
// should be in a dictionary of MapData instead
public readonly struct MapTileData {
    private readonly byte _region;
    private readonly byte _terrain;

    public ushort GroundType { get; init; }
    public ushort ObjectType { get; init; }
    public byte Elevation { get; init; } // Only realms have it

    public TileRegion Region {
        get => (TileRegion)_region;
        init => _region = (byte)value;
    }

    public TerrainType Terrain {
        get => (TerrainType)_terrain;
        init => _terrain = (byte)value;
    }

    public bool BlocksSight { get; init; }
    public bool FullOccupy { get; init; }
    public bool EnemyOccupySquare { get; init; }
    public bool OccupySquare { get; init; }

    public TileDesc Desc => XmlLibrary.TileDescs[GroundType];

    // Tiles can't be modified, this returns a new one
    public MapTileData WithObject(ObjectDesc desc) {
        return this with {
            ObjectType = desc?.ObjectType ?? 0,
            FullOccupy = desc?.FullOccupy ?? false,
            EnemyOccupySquare = desc?.EnemyOccupySquare ?? false,
            OccupySquare = desc?.OccupySquare ?? false,
            BlocksSight = desc?.BlocksSight ?? false
        };
    }

    public loc GetEntry(string key) {
        var obj = new obj();
        if (XmlLibrary.ObjectDescs.TryGetValue(ObjectType, out var desc)) obj = new obj { id = desc.ObjectId, name = key };

        return new loc {
            ground = GroundType == 255 ? null : XmlLibrary.TileDescs[GroundType].GroundId, objs = obj.id != null ? new[] { obj } : null,
            regions = Region != TileRegion.None ? new obj[] { new() { id = Region.ToString() } } : null
        };
    }
}

// https://github.com/dhojka7/realm-server/blob/456166cbd3c43ade24df8f7904db1f7863e4ebde/Game/JSMap.cs#L55
public class MapData {
    private const int MAX_OBJECT_SIZE = 500;
    private const ushort EMPTY_GROUND = 255;
    private const ushort OLD_EMPTY_GROUND = 0xFFFF; // What some map editors write instead
    private const ushort WALL_GROUND = 0xFD; // Under connected walls without a ground, they don't cover the whole tile

    private readonly Logger _log = new(typeof(MapData));
    public int Height;
    public Dictionary<TileRegion, List<IntPoint>> Regions;
    public List<(ushort ObjType, WorldPosData Pos)> Entities = [];

    // Only has the tiles that come with one
    public readonly Dictionary<IntPoint, string> ObjectKeys = []; // From .jm maps
    public readonly Dictionary<IntPoint, string> ObjectConfigs = []; // From .wmap maps

    private readonly Lazy<Dictionary<TerrainType, List<IntPoint>>> _terrains;
    public Dictionary<TerrainType, List<IntPoint>> Terrains => _terrains.Value; // Tiles where enemies can spawn

    public MapTileData[,] Tiles; // DO NOT modify this for a single world instance, this is map data from .jm/.wmap files
    public int Width;

    private MapData() {
        _terrains = new Lazy<Dictionary<TerrainType, List<IntPoint>>>(FindTerrains);
    }

    public MapData(byte[] data, string mapName) : this() {
        var wmap = mapName.EndsWith(".wmap");
        if (wmap)
            LoadWMap(data);
        else
            LoadJMap(Encoding.UTF8.GetString(data), mapName);

        InitRegions();
    }

    // From the map editor. The objects look the same as they would after saving the map as .wmap
    public MapData(string jsonStr, string mapName) : this() {
        LoadJMap(jsonStr, mapName);
        foreach (var (pos, key) in ObjectKeys)
            if (key.Contains(':'))
                ObjectConfigs[pos] = key;

        InitRegions();
    }

    private void LoadJMap(string jsonStr, string mapName) {
        var json = JsonConvert.DeserializeObject<json_dat>(jsonStr);
        var buffer = ZlibStream.UncompressBuffer(json.data);
        var dict = new MapTileData[json.dict.Length];
        var tiles = new MapTileData[json.width, json.height];

        for (var i = 0; i < json.dict.Length; i++) {
            var o = json.dict[i];

            var region = TileRegion.None;
            if (o.regions != null) {
                var regionSuccess = Enum.TryParse(o.regions[0].id.Replace(' ', '_'), out region);
                if (!regionSuccess)
                    _log.Warn($"Map region unknown. Map: {mapName} Region: {o.regions[0].id}");
            }

            dict[i] = new MapTileData {
                GroundType = o.ground == null ? EMPTY_GROUND : XmlLibrary.Id2Tile(o.ground)?.GroundType ?? 0,
                ObjectType = o.objs == null ? (ushort)255 : XmlLibrary.Id2Object(o.objs[0].id)?.ObjectType ?? 0,
                Region = region
            };
        }

        using (var rdr = new NetworkReader(new MemoryStream(buffer), false)) {
            for (var y = 0; y < json.height; y++)
                for (var x = 0; x < json.width; x++) {
                    var index = (ushort)rdr.ReadInt16();
                    var tile = dict[index];
                    var key = json.dict[index].objs?[0].name;
                    if (key != null)
                        ObjectKeys[new IntPoint(x, y)] = key;

                    tile = tile with { GroundType = GetGround(tile) };

                    if (tile.ObjectType != 0xff && tile.ObjectType != 0) {
                        var entity = (tile.ObjectType, new WorldPosData(x + 0.5f, y + 0.5f));
                        var enDesc = XmlLibrary.ObjectDescs[tile.ObjectType];
                        if (enDesc.Static)
                            tile = tile.WithObject(enDesc);

                        Entities.Add(entity);
                    }

                    tiles[x, y] = tile;
                }
        }

        Tiles = tiles;
        Width = json.width;
        Height = json.height;
    }

    // Walls that don't cover the whole tile need something under them
    private static ushort GetGround(in MapTileData tile) {
        var ground = tile.GroundType == OLD_EMPTY_GROUND ? EMPTY_GROUND : tile.GroundType;
        return ground == EMPTY_GROUND && XmlLibrary.ObjectDescs.TryGetValue(tile.ObjectType, out var desc) && (desc.CaveWall || desc.ConnectedWall)
            ? WALL_GROUND
            : ground;
    }

    private string GetObjectConfig(int x, int y) {
        var pos = new IntPoint(x, y);
        return ObjectConfigs.GetValueOrDefault(pos) ?? ObjectKeys.GetValueOrDefault(pos);
    }

    // The files only have each different tile once, and the index of it for every position
    private List<(MapTileData Tile, string Config)> GetUniqueTiles(out short[] indices) {
        var known = new Dictionary<(ushort, ushort, TerrainType, TileRegion, byte, string), short>();
        var tiles = new List<(MapTileData, string)>();
        indices = new short[Width * Height];

        for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++) {
                ref readonly var tile = ref Tiles[x, y];
                var config = GetObjectConfig(x, y);
                var key = (tile.GroundType, tile.ObjectType, tile.Terrain, tile.Region, tile.Elevation, config);
                if (!known.TryGetValue(key, out var index)) {
                    if (tiles.Count > short.MaxValue)
                        throw new InvalidDataException("The map has too many different tiles");

                    known[key] = index = (short)tiles.Count;
                    tiles.Add((tile, config));
                }

                indices[y * Width + x] = index;
            }

        return tiles;
    }

    public string ExportJson() {
        var tiles = GetUniqueTiles(out var indices);
        for (var i = 0; i < indices.Length; i++) // Big endian, unlike .wmap
            indices[i] = BinaryPrimitives.ReverseEndianness(indices[i]);

        return JsonConvert.SerializeObject(new json_dat {
            width = Width,
            height = Height,
            dict = tiles.ConvertAll(tile => tile.Tile.GetEntry(tile.Config)).ToArray(),
            data = ZlibStream.CompressBuffer(MemoryMarshal.AsBytes(indices.AsSpan()).ToArray())
        });
    }

    // Version 1, the same as LoadWMap reads
    public byte[] ExportWMap() {
        var tiles = GetUniqueTiles(out var indices);
        if (tiles.Count > short.MaxValue) // The count is a short too
            throw new InvalidDataException("The map has too many different tiles");

        using var data = new MemoryStream();
        using (var wtr = new BinaryWriter(data, Encoding.UTF8, true)) {
            wtr.Write((short)tiles.Count);
            foreach (var (tile, config) in tiles) {
                wtr.Write(tile.GroundType);
                WriteText(wtr, XmlLibrary.ObjectDescs.TryGetValue(tile.ObjectType, out var desc) ? desc.ObjectId : string.Empty);
                WriteText(wtr, config ?? string.Empty);
                wtr.Write((byte)tile.Terrain);
                wtr.Write((byte)tile.Region);
                wtr.Write(tile.Elevation);
            }

            wtr.Write(Width);
            wtr.Write(Height);
            wtr.Write(MemoryMarshal.AsBytes(indices.AsSpan()));
        }

        var compressed = ZlibStream.CompressBuffer(data.ToArray());
        var file = new byte[compressed.Length + 1];
        file[0] = 1;
        compressed.CopyTo(file, 1);
        return file;
    }

    private static void WriteText(BinaryWriter wtr, string text) {
        var bytes = Encoding.UTF8.GetBytes(text);
        if (bytes.Length > sbyte.MaxValue) // Map editors read longer ones as if the length had more than one byte
            throw new InvalidDataException($"Too long for a map: {text}");

        wtr.Write((byte)bytes.Length);
        wtr.Write(bytes);
    }

    public void InitRegions() {
        Regions = new Dictionary<TileRegion, List<IntPoint>>();
        for (var x = 0; x < Width; x++)
            for (var y = 0; y < Height; y++) {
                var tile = Tiles[x, y];
                if (tile.Region == TileRegion.None)
                    continue;

                if (!Regions.ContainsKey(tile.Region))
                    Regions[tile.Region] = new List<IntPoint>();
                Regions[tile.Region].Add(new IntPoint(x, y));
            }
    }

    private Dictionary<TerrainType, List<IntPoint>> FindTerrains() {
        var ret = new Dictionary<TerrainType, List<IntPoint>>();
        for (var x = 0; x < Width; x++)
            for (var y = 0; y < Height; y++) {
                ref readonly var tile = ref Tiles[x, y];
                if (tile.Terrain == TerrainType.None || tile.ObjectType != 0 ||
                    !XmlLibrary.TileDescs.TryGetValue(tile.GroundType, out var desc) || desc.NoWalk)
                    continue;

                if (!ret.TryGetValue(tile.Terrain, out var tiles))
                    tiles = ret[tile.Terrain] = [];
                tiles.Add(new IntPoint(x, y));
            }

        return ret;
    }

    private void LoadWMap(byte[] data) {
        // Read version from first byte
        int ver = data[0];
        if (ver is < 0 or > 2)
            throw new NotSupportedException("WMap version " + ver);

        // Decompress the entire payload first
        byte[] decompressed;
        using (var ms = new MemoryStream(data, 1, data.Length - 1)) // Skip version byte
        {
            using (var zlib = new ZlibStream(ms, CompressionMode.Decompress)) {
                using (var output = new MemoryStream()) {
                    zlib.CopyTo(output);
                    decompressed = output.ToArray();
                }
            }
        }

        var span = decompressed.AsSpan();
        var pos = 0;

        // Read tile templates
        var tileCount = BinaryPrimitives.ReadInt16LittleEndian(span[pos..]);
        pos += 2;

        var tileDatas = new MapTileData[tileCount];
        var objectCfgs = new string[tileCount];
        var objCache = new Dictionary<string, ushort>(tileCount);

        for (var i = 0; i < tileCount; i++) {
            // Read tile type
            var tileType = BinaryPrimitives.ReadUInt16LittleEndian(span[pos..]);
            pos += 2;

            // Read object ID string
            var objIdLen = span[pos++];
            var objId = objIdLen > 0
                ? Encoding.UTF8.GetString(span.Slice(pos, objIdLen))
                : string.Empty;
            pos += objIdLen;

            // Read object config string
            var cfgLen = span[pos++];
            var objectCfg = cfgLen > 0
                ? Encoding.UTF8.GetString(span.Slice(pos, cfgLen))
                : string.Empty;
            pos += cfgLen;

            // Read terrain and region
            var terrain = (TerrainType)span[pos++];
            var region = (TileRegion)span[pos++];

            // Version 1 elevation
            byte elevation = 0;
            if (ver == 1) elevation = span[pos++];

            // Cache XML lookup
            var objType = !string.IsNullOrEmpty(objId)
                ? GetCachedObjectType(objId, objCache)
                : (ushort)0;

            objectCfgs[i] = objectCfg;
            var tileData = new MapTileData {
                GroundType = tileType,
                ObjectType = objType,
                Terrain = terrain,
                Region = region,
                Elevation = elevation
            };
            tileDatas[i] = tileData with { GroundType = GetGround(tileData) };
        }

        // Read map dimensions
        Width = BinaryPrimitives.ReadInt32LittleEndian(span[pos..]);
        pos += 4;
        Height = BinaryPrimitives.ReadInt32LittleEndian(span[pos..]);
        pos += 4;
        Tiles = new MapTileData[Width, Height];

        // Read tile indices
        var indexCount = Width * Height;
        var indices = new short[indexCount];
        var elevations = new byte[ver == 2 ? indexCount : 0]; // Version 2 has one after each index
        for (var i = 0; i < indexCount; i++) {
            indices[i] = BinaryPrimitives.ReadInt16LittleEndian(span[pos..]);
            pos += 2;
            if (ver == 2) elevations[i] = span[pos++];
        }

        // Validate full read
        if (pos != span.Length)
            throw new InvalidDataException(
                $"Data length mismatch. Expected {span.Length} bytes, read {pos} bytes"
            );

        // Parallel tile assignment
        Parallel.For(0, indexCount, i => {
            var x = i % Width;
            var y = i / Width;
            var tile = tileDatas[indices[i]];

            if (ver == 2) tile = tile with { Elevation = elevations[i] };

            var objectCfg = objectCfgs[indices[i]];
            if (objectCfg != string.Empty)
                lock (ObjectConfigs)
                    ObjectConfigs[new IntPoint(x, y)] = objectCfg;

            if (tile.ObjectType != 0xff && tile.ObjectType != 0) {
                var entity = (tile.ObjectType, new WorldPosData(x + 0.5f, y + 0.5f));
                var enDesc = XmlLibrary.ObjectDescs[tile.ObjectType];
                if (enDesc.Static)
                    tile = tile.WithObject(enDesc);

                lock (Entities)
                    Entities.Add(entity);
            }

            Tiles[x, y] = tile;
        });
    }

    // Configs look like "size:150;name:Bob". Returns 0 when the object doesn't have its own size
    public int GetObjectSize(int x, int y) {
        if (!ObjectConfigs.TryGetValue(new IntPoint(x, y), out var config))
            return 0;

        foreach (var setting in config.Split(';'))
            if (setting.StartsWith("size:") && int.TryParse(setting.AsSpan(5), out var size))
                return Math.Clamp(size, 0, MAX_OBJECT_SIZE);
        return 0;
    }

    // Null when the object doesn't have its own name
    public string GetObjectName(int x, int y) {
        if (!ObjectConfigs.TryGetValue(new IntPoint(x, y), out var config))
            return null;

        foreach (var setting in config.Split(';'))
            if (setting.StartsWith("name:") && setting.Length > 5)
                return setting[5..];
        return null;
    }

    private ushort GetCachedObjectType(string objId, Dictionary<string, ushort> cache) {
        if (!cache.TryGetValue(objId, out var type)) {
            var obj = XmlLibrary.Id2Object(objId);
            type = obj?.ObjectType ?? 0;
            cache[objId] = type;
        }

        return type;
    }
}