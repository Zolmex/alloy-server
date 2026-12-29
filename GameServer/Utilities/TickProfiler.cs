using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Common.Utilities;
using GameServer.Game;
using GameServer.Game.Entities;

namespace GameServer.Utilities;

public enum ProfiledSystem {
    Projectiles,
    PortalDatas,
    MerchantDatas,
    EntityInventories,
    EntityConditions,
    EntityEvents,
    EntityCombat,
    PlayerProgress,
    PlayerTrades,
    EntityBehaviors,
    AbilityObjects,
    PlayerSights,
    EntityStats,
    Oryx,
    AllWorlds, // Includes everything above. Takes less than the sum of them, because worlds tick at the same time

    // These run between ticks, many times
    PendingActions,
    EntityRemovals,
    IncomingPackets,
    OutgoingPackets
}

// Measures everything the game thread does, adding up all worlds. A frame goes from the start of a tick to the start of the
// next one. Everything is for the game thread, except for what's used while ticking the entities of a world
public static class TickProfiler {
    private const int REPORT_INTERVAL_TICKS = 600;
    private const int MAX_REPORTED_BEHAVIORS = 15;
    private const int LONG_PAUSE_MS = 50;

    private static readonly Logger _log = new(typeof(TickProfiler));
    private static readonly GCKind[] _gcKinds = [GCKind.FullBlocking, GCKind.Background, GCKind.Ephemeral];
    private static readonly string[] _names = Enum.GetNames<ProfiledSystem>();
    private static readonly long[] _frame = new long[_names.Length]; // Current frame only
    private static readonly long[] _elapsed = new long[_names.Length]; // Since the last report
    private static readonly long[] _slowest = new long[_names.Length]; // Same, but only the slowest frame of each system

    private static readonly Dictionary<Type, BehaviorStats> _behaviors = []; // Scripts and transitions, since the last report

    private static readonly ConcurrentDictionary<Thread, ThreadStats> _threads = [];
    [ThreadStatic] private static ThreadStats _threadStats;

    private static bool _enabled;
    private static long _activeEnemies;
    private static long _totalEnemies;
    private static int _ticks;
    private static long _busy;
    private static long _maxBusy;
    private static string _slowestPacket;
    private static long _slowestPacketTime;
    private static GCStats _reportStart;
    private static GCStats _frameStart;

    private struct BehaviorStats {
        public long Elapsed;
        public long Calls;
    }

    // Each thread only changes its own, and the game thread adds them up once they're done
    private class ThreadStats {
        public readonly long[] Frame = new long[_names.Length];
        public readonly Dictionary<Type, BehaviorStats> Behaviors = [];
        public long ActiveEnemies;
        public long TotalEnemies;
    }

    private readonly record struct GCStats(long Allocated, TimeSpan Paused, int Gen0, int Gen1, int Gen2) {
        public static GCStats Get() {
            return new GCStats(GC.GetTotalAllocatedBytes(), GC.GetTotalPauseDuration(),
                GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2));
        }

        public string Since(GCStats start, int ticks) {
            return $"\n    Allocated by the process: {(Allocated - start.Allocated) / 1024 / ticks} KB per tick" +
                   $"\n    GC: paused {(Paused - start.Paused).TotalMilliseconds:0.0} ms in total, collections: " +
                   $"Gen0 {Gen0 - start.Gen0}, Gen1 {Gen1 - start.Gen1}, Gen2 {Gen2 - start.Gen2}";
        }

        // The last collection of each kind that finished after the start. Blocking ones that go through everything are the
        // slowest, .NET uses them more when the computer is low on memory
        public string DescribeLongPause(GCStats start) {
            if ((Paused - start.Paused).TotalMilliseconds < LONG_PAUSE_MS)
                return "";

            var sb = new StringBuilder();
            foreach (var kind in _gcKinds) {
                var info = GC.GetGCMemoryInfo(kind);
                if (info.Index <= start.Gen0) // Every collection includes Gen0, so that's how many there were
                    continue;

                var paused = 0d;
                foreach (var pause in info.PauseDurations)
                    paused += pause.TotalMilliseconds;

                sb.Append($"\n    GC {kind}: Gen{info.Generation}, paused {paused:0.0} ms{(info.Compacted ? ", compacting" : "")}, " +
                          $"{info.HeapSizeBytes >> 20} MB of objects, computer using {info.MemoryLoadBytes >> 20} of " +
                          $"{info.TotalAvailableMemoryBytes >> 20} MB (low on memory from {info.HighMemoryLoadThresholdBytes >> 20} MB)");
            }

            return sb.ToString();
        }
    }

    public static void Enable() {
        _enabled = true;
        _reportStart = _frameStart = GCStats.Get();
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
        GetThreadStats().Frame[(int)system] += now - start;
        return now;
    }

    private static ThreadStats GetThreadStats() {
        return _threadStats ??= _threads[Thread.CurrentThread] = new ThreadStats();
    }

    // Already included in EntityBehaviors. Scripts that run other scripts include their time. Returns the start of the next one
    public static long EndBehavior(object behavior, long start) {
        if (!_enabled)
            return 0;

        ref var stats = ref CollectionsMarshal.GetValueRefOrAddDefault(GetThreadStats().Behaviors, behavior.GetType(), out _);
        stats.Calls++;
        var now = Stopwatch.GetTimestamp();
        stats.Elapsed += now - start;
        return now;
    }

    // To be called once per tick for each world
    public static void AddEnemies(int active, int total) {
        if (!_enabled)
            return;

        var stats = GetThreadStats();
        stats.ActiveEnemies += active;
        stats.TotalEnemies += total;
    }

    // Already included in IncomingPackets
    public static void EndPacket(object packet, long start) {
        if (!_enabled)
            return;

        var elapsed = Stopwatch.GetTimestamp() - start;
        if (elapsed <= _slowestPacketTime)
            return;

        _slowestPacketTime = elapsed;
        _slowestPacket = packet.GetType().Name;
    }

    // To be called right before each tick, with the time since the previous one
    public static void EndFrame(int elapsedMs, bool lagged) {
        if (!_enabled)
            return;

        foreach (var (_, stats) in _threads) {
            for (var i = 0; i < _names.Length; i++)
                _frame[i] += stats.Frame[i];
            Array.Clear(stats.Frame);
        }

        var busy = 0L;
        for (var i = 0; i < _names.Length; i++) {
            _elapsed[i] += _frame[i];
            _slowest[i] = Math.Max(_slowest[i], _frame[i]);
            if (i >= (int)ProfiledSystem.AllWorlds) // The rest is part of it
                busy += _frame[i];
        }

        _busy += busy;
        _maxBusy = Math.Max(_maxBusy, busy);

        if (lagged)
            ReportSlowFrame(elapsedMs, busy);
        if (++_ticks >= REPORT_INTERVAL_TICKS)
            Report();

        Array.Clear(_frame);
        _slowestPacket = null;
        _slowestPacketTime = 0;
        _frameStart = GCStats.Get(); // Last, so the reports themselves don't count
    }

    // When the busy time is much lower than the elapsed time, the thread was sleeping or the OS gave the core to something else
    private static void ReportSlowFrame(int elapsedMs, long busy) {
        var sb = new StringBuilder($"Slow frame: {elapsedMs} ms, busy for {ToMs(busy):0.0} ms");
        for (var i = 0; i < _names.Length; i++)
            if (ToMs(_frame[i]) >= 1)
                sb.Append($"\n    {_names[i],-20}{ToMs(_frame[i]):0.0}");
        if (_slowestPacket != null)
            sb.Append($"\n    Slowest packet: {_slowestPacket}, {ToMs(_slowestPacketTime):0.0} ms");
        var stats = GCStats.Get();
        sb.Append(stats.Since(_frameStart, 1));
        sb.Append(stats.DescribeLongPause(_frameStart));
        _log.Warn(sb.ToString());
    }

    private static void Report() {
        CollectThreads();
        var sb = new StringBuilder($"{_ticks} ticks, in ms per tick");
        sb.Append($"\n    {"",-20}{"Average",10}{"Slowest",10}");
        for (var i = 0; i < _names.Length; i++)
            sb.Append($"\n    {_names[i],-20}{ToMs(_elapsed[i]) / _ticks,10:0.000}{ToMs(_slowest[i]),10:0.000}");
        sb.Append($"\n    {"Busy",-20}{ToMs(_busy) / _ticks,10:0.000}{ToMs(_maxBusy),10:0.000}");
        AppendBehaviors(sb);
        sb.Append($"\n    Enemies: {_activeEnemies / _ticks} active, {_totalEnemies / _ticks} in total");
        sb.Append($"\n    Players: {RealmManager.Users.Count}");
        AppendEntities(sb);
        sb.Append($"\n    Memory: {Environment.WorkingSet >> 20} MB used by the process, {GC.GetTotalMemory(false) >> 20} MB of it are objects");
        sb.Append(GCStats.Get().Since(_reportStart, _ticks));
        _log.Info(sb.ToString());

        Array.Clear(_elapsed);
        Array.Clear(_slowest);
        _behaviors.Clear();
        _activeEnemies = 0;
        _totalEnemies = 0;
        _ticks = 0;
        _busy = 0;
        _maxBusy = 0;
        _reportStart = GCStats.Get();
    }

    private static void CollectThreads() {
        foreach (var (thread, stats) in _threads) {
            foreach (var (type, threadBehavior) in stats.Behaviors) {
                ref var behavior = ref CollectionsMarshal.GetValueRefOrAddDefault(_behaviors, type, out _);
                behavior.Elapsed += threadBehavior.Elapsed;
                behavior.Calls += threadBehavior.Calls;
            }

            _activeEnemies += stats.ActiveEnemies;
            _totalEnemies += stats.TotalEnemies;
            stats.Behaviors.Clear();
            stats.ActiveEnemies = 0;
            stats.TotalEnemies = 0;
            if (!thread.IsAlive) // .NET replaces the ones that it doesn't need for a while
                _threads.TryRemove(thread, out _);
        }
    }

    private static void AppendBehaviors(StringBuilder sb) {
        if (_behaviors.Count == 0)
            return;

        sb.Append($"\n    {"Behaviors",-32}{"Average",10}{"Calls",10}");
        var rest = _elapsed[(int)ProfiledSystem.EntityBehaviors]; // Entering and leaving states, going through every enemy...
        foreach (var stats in _behaviors.Values)
            rest -= stats.Elapsed;

        foreach (var (type, stats) in _behaviors.OrderByDescending(i => i.Value.Elapsed).Take(MAX_REPORTED_BEHAVIORS))
            sb.Append($"\n      {type.Name,-30}{ToMs(stats.Elapsed) / _ticks,10:0.000}{stats.Calls / _ticks,10}");
        sb.Append($"\n      {"Outside of behaviors",-30}{ToMs(rest) / _ticks,10:0.000}");
    }

    // Every world, including the ones without players
    private static void AppendEntities(StringBuilder sb) {
        var counts = new int[Enum.GetValues<EntityType>().Length];
        foreach (var world in RealmManager.GetWorldList())
            foreach (ref var en in world.Entities)
                counts[(int)en.Type]++;

        sb.Append($"\n    Entities: {counts.Sum()}");
        for (var i = 0; i < counts.Length; i++)
            if (counts[i] != 0)
                sb.Append($", {(EntityType)i} {counts[i]}");
    }

    private static double ToMs(long ticks) {
        return ticks * 1000d / Stopwatch.Frequency;
    }
}
