using Common.Structs;

namespace GameServer.Game.Entities.Projectiles;

// Where an entity was on each tick, which is what players were told. Only has the ticks where it moved
public class PositionHistory {
    private readonly (long Time, WorldPosData Pos, double Traveled)[] _entries;
    private int _count; // Including the ones that were overwritten

    public PositionHistory(int capacity) {
        _entries = new (long, WorldPosData, double)[capacity];
    }

    // The time is the one of the tick, they have to be added in order
    public void Add(long worldTime, WorldPosData pos) {
        var traveled = 0d;
        if (_count != 0) {
            var last = _entries[(_count - 1) % _entries.Length];
            traveled = last.Traveled + Math.Sqrt(last.Pos.DistSqr(pos));
        }

        _entries[_count++ % _entries.Length] = (worldTime, pos, traveled);
    }

    // Goes back from the last one, it's nearly always asked for something recent
    public WorldPosData Get(long worldTime) {
        if (_count == 0)
            return default;

        var oldest = Math.Max(0, _count - _entries.Length);
        for (var i = _count - 1; i > oldest; i--) {
            var entry = _entries[i % _entries.Length];
            if (entry.Time <= worldTime)
                return entry.Pos;
        }

        return _entries[oldest % _entries.Length].Pos;
    }

    // Every position that Get returns for this time or a later one is within the radius
    public (WorldPosData Center, float Radius) GetAreaSince(long worldTime) {
        if (_count == 0)
            return default;

        var last = _entries[(_count - 1) % _entries.Length];
        var from = Math.Max(0, _count - _entries.Length);
        var to = _count - 1;
        while (from < to) { // Finds the last one that isn't newer, or the oldest one
            var middle = (from + to + 1) / 2;
            if (_entries[middle % _entries.Length].Time <= worldTime)
                from = middle;
            else
                to = middle - 1;
        }

        return (last.Pos, (float)(last.Traveled - _entries[from % _entries.Length].Traveled));
    }
}
