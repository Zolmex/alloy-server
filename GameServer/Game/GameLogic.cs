using System.Collections.Concurrent;
using System.Diagnostics;
using Common.Game;
using Common.Utilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game;

public class GameLogic {
    private static readonly Logger _log = new(typeof(GameLogic));
    
    public static RealmTime WorldTime;
    public static int TPS;

    private static readonly ConcurrentQueue<Action> _pendingActions = [];
    private static readonly Stopwatch _clock = new();

    private const int MIN_PARALLEL_USERS = 50; // It takes longer to wake up other threads with less

    private static readonly List<World> _occupiedWorlds = [];
    private static int _nextWorld; // In the list

    // Unlike WorldTime, it also advances between ticks
    public static long Now => _clock.ElapsedMilliseconds;
    
    public static void Run(int mspt) {
        TPS = 1000 / mspt;
        
        var lagMs = (int)(mspt * 1.5);
        _clock.Start();
        var lastTickMs = 0L;
        while (true) {
            Update();

            var now = Now;
            var elapsed = now - lastTickMs;
            if (elapsed < mspt) {
                // Give up the core, but keep polling network I/O between ticks. Sleeping can take longer than requested,
                // so it's not an option for the last millisecond
                if (mspt - elapsed > 1)
                    Thread.Sleep(1);
                else
                    Thread.Yield();
                continue;
            }

            lastTickMs = now; // Never restart the stopwatch, so no time is lost between ticks
            WorldTime.ElapsedMsDelta = (int)elapsed;
            WorldTime.TotalElapsedMs += elapsed;
            WorldTime.TickCountDecimal += WorldTime.ElapsedMsDelta / (float)mspt;
            if (WorldTime.TickCountDecimal > 1) {
                var ticks = (int)WorldTime.TickCountDecimal;
                WorldTime.TickCountDecimal -= ticks;
                WorldTime.TickCount += ticks;
            }

            var lagged = WorldTime.ElapsedMsDelta >= lagMs;
            if (lagged)
                _log.Warn($"LAGGED | MsPT: {mspt} Elapsed: {WorldTime.ElapsedMsDelta}");

            TickProfiler.EndFrame(WorldTime.ElapsedMsDelta, lagged);
            TickWorlds(ref WorldTime);
        }
    }

    public static void Enqueue(Action act) {
        _pendingActions.Enqueue(act);
    }

    private static void Update() {
        var start = TickProfiler.Begin();
        while (_pendingActions.TryDequeue(out var act)) {
            try {
                act();
            }
            catch (Exception ex) { // One failed action can't take the whole server down
                _log.Error($"Error in game action: {ex}");
            }
        }
        start = TickProfiler.End(ProfiledSystem.PendingActions, start);
        
        foreach (var world in RealmManager.GetWorldList())
            world.Update();
        start = TickProfiler.End(ProfiledSystem.EntityRemovals, start);
        
        foreach (var user in RealmManager.GetUserList()) {
            user.Network.HandleIncomingPackets();
            start = TickProfiler.End(ProfiledSystem.IncomingPackets, start);
            user.Network.SendSocketData();
            start = TickProfiler.End(ProfiledSystem.OutgoingPackets, start);
        }
    }
    
    private static void TickWorlds(ref RealmTime time) {
        var start = TickProfiler.Begin();
        var worlds = RealmManager.GetWorldList(); // Can change during the tick, new ones have to wait for the next one
        foreach (var world in worlds)
            world.Tick(ref time);
        TickEntities(worlds, ref time);
        TickProfiler.End(ProfiledSystem.AllWorlds, start);

        foreach (var user in RealmManager.GetUserList())
            if (user.GameInfo is { ShowTickTime: true, State: GameState.Playing })
                user.SendInfo($"{time.ElapsedMsDelta} ms since the last tick");

        SendTick();
    }

    // Worlds don't share anything during this part, so there's no need for locks. The game thread takes part in it and
    // waits for the rest, nothing else in the game runs meanwhile
    private static void TickEntities(World[] worlds, ref RealmTime time) {
        _occupiedWorlds.Clear();
        foreach (var world in worlds)
            if (world.Users.IsEmpty) // Barely does anything
                world.TickEntities(ref time);
            else
                _occupiedWorlds.Add(world);

        if (_occupiedWorlds.Count < 2) {
            foreach (var world in _occupiedWorlds)
                world.TickEntities(ref time);
            return;
        }

        // The slowest ones go first, otherwise everyone could end up waiting for one that started last
        _occupiedWorlds.Sort(static (a, b) => b.Users.Count.CompareTo(a.Users.Count));
        _nextWorld = 0;
        Parallel.For(0, Math.Min(_occupiedWorlds.Count, Environment.ProcessorCount), static _ => {
            int index;
            while ((index = Interlocked.Increment(ref _nextWorld) - 1) < _occupiedWorlds.Count)
                _occupiedWorlds[index].TickEntities(ref WorldTime);
        });
    }

    // Everyone has something to receive after a tick. Each user only uses its own socket and buffers
    private static void SendTick() {
        var start = TickProfiler.Begin();
        var users = RealmManager.GetUserList();
        if (users.Length >= MIN_PARALLEL_USERS)
            Parallel.ForEach(users, static user => user.Network.SendSocketData());
        else
            foreach (var user in users)
                user.Network.SendSocketData();
        TickProfiler.End(ProfiledSystem.OutgoingPackets, start);
    }
}