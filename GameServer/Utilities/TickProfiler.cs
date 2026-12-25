using System.Diagnostics;
using System.Text;
using Common.Utilities;

namespace GameServer.Utilities;

public enum ProfiledSystem {
    Projectiles,
    Map,
    PortalDatas,
    MerchantDatas,
    EntityInventories,
    EntityConditions,
    EntityEvents,
    EntityCombat,
    PlayerProgress,
    PlayerTrades,
    EntityProjectiles,
    EntityBehaviors,
    PlayerSights,
    EntityStats,
    Total // Includes everything else in the tick
}

// Measures how long each system takes to tick, adding up all worlds. Only used by the game thread
public static class TickProfiler {
    private const int REPORT_INTERVAL_TICKS = 600;

    private static readonly Logger _log = new(typeof(TickProfiler));
    private static readonly string[] _names = Enum.GetNames<ProfiledSystem>();
    private static readonly long[] _elapsed = new long[_names.Length];

    private static bool _enabled;
    private static int _ticks;
    private static long _maxTick;
    private static long _allocated;
    private static int _gen0, _gen1, _gen2;

    public static void Enable() {
        _enabled = true;
        ResetCounters();
    }

    // Returns the value that has to be given to End
    public static long Begin() {
        return _enabled ? Stopwatch.GetTimestamp() : 0;
    }

    // Returns the start of the next system, for the ones that run back to back
    public static long End(ProfiledSystem system, long start) {
        if (!_enabled)
            return 0;

        var now = Stopwatch.GetTimestamp();
        _elapsed[(int)system] += now - start;
        return now;
    }

    // To be called once all worlds have ticked
    public static void EndTick(long start) {
        if (!_enabled)
            return;

        _maxTick = Math.Max(_maxTick, End(ProfiledSystem.Total, start) - start);
        if (++_ticks >= REPORT_INTERVAL_TICKS)
            Report();
    }

    private static void Report() {
        var allocated = GC.GetAllocatedBytesForCurrentThread() - _allocated;
        var sb = new StringBuilder($"Average of {_ticks} ticks, in ms (slowest: {ToMs(_maxTick):0.000})");
        for (var i = 0; i < _names.Length; i++)
            sb.Append($"\n    {_names[i],-20}{ToMs(_elapsed[i]) / _ticks:0.0000}");
        sb.Append($"\n    Allocated by the game thread: {allocated / 1024 / _ticks} KB per tick");
        sb.Append($"\n    Collections: Gen0 {GC.CollectionCount(0) - _gen0}, Gen1 {GC.CollectionCount(1) - _gen1}, " +
                  $"Gen2 {GC.CollectionCount(2) - _gen2}");
        _log.Info(sb.ToString());

        ResetCounters();
    }

    private static void ResetCounters() {
        Array.Clear(_elapsed);
        _ticks = 0;
        _maxTick = 0;
        _allocated = GC.GetAllocatedBytesForCurrentThread();
        _gen0 = GC.CollectionCount(0);
        _gen1 = GC.CollectionCount(1);
        _gen2 = GC.CollectionCount(2);
    }

    private static double ToMs(long ticks) {
        return ticks * 1000d / Stopwatch.Frequency;
    }
}
