using System.Collections.Concurrent;
using System.Diagnostics;
using Common.Game;
using Common.Utilities;

namespace GameServer.Game;

public class GameLogic {
    private static readonly Logger _log = new(typeof(GameLogic));
    
    public static RealmTime WorldTime;
    public static int TPS;

    private static readonly ConcurrentQueue<Action> _pendingActions = [];
    
    public static void Run(int mspt) {
        TPS = 1000 / mspt;
        
        var lagMs = (int)(mspt * 1.5);
        var sw = Stopwatch.StartNew();
        var lastTickMs = 0L;
        while (true) {
            Update();

            var now = sw.ElapsedMilliseconds;
            var elapsed = now - lastTickMs;
            if (elapsed < mspt) {
                Thread.Sleep(1); // Yield the core, but keep polling network I/O between ticks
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

            if (WorldTime.ElapsedMsDelta >= lagMs)
                _log.Warn($"LAGGED | MsPT: {mspt} Elapsed: {WorldTime.ElapsedMsDelta}");

            TickWorlds(ref WorldTime);
        }
    }

    public static void Enqueue(Action act) {
        _pendingActions.Enqueue(act);
    }

    private static void Update() {
        while (_pendingActions.TryDequeue(out var act)) {
            try {
                act();
            }
            catch (Exception ex) { // One failed action can't take the whole server down
                _log.Error($"Error in game action: {ex}");
            }
        }
        
        foreach (var (_, world) in RealmManager.Worlds)
            world.Update();
        
        foreach (var (_, user) in RealmManager.Users) {
            user.Network.HandleIncomingPackets();
            user.Network.SendSocketData();
        }
    }
    
    private static void TickWorlds(ref RealmTime time) {
        foreach (var (_, world) in RealmManager.Worlds)
            world.Tick(ref time);
    }
}