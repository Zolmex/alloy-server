using System.Collections.Concurrent;
using System.Diagnostics;
using Common.Game;
using Common.Utilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Utilities;

namespace GameServer.Game;

public class GameLogic {
    private static readonly Logger _log = new(typeof(GameLogic));
    
    public static RealmTime WorldTime;
    public static int TPS;

    private static readonly ConcurrentQueue<Action> _pendingActions = [];
    private static readonly Stopwatch _clock = new();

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
        foreach (var world in RealmManager.GetWorldList())
            world.Tick(ref time);
        TickProfiler.End(ProfiledSystem.AllWorlds, start);

        foreach (var user in RealmManager.GetUserList())
            if (user.GameInfo is { ShowTickTime: true, State: GameState.Playing })
                user.SendInfo($"{time.ElapsedMsDelta} ms since the last tick");
    }
}