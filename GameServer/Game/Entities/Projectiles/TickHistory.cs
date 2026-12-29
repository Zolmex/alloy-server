namespace GameServer.Game.Entities.Projectiles;

public struct TickRecord {
    public long WorldTime;
    public long SentAt; // From GameLogic.Now, it's more precise than the world's time
    public int HandledAt; // From the client's clock
    public bool IsInspired; // The player's shots are faster
}

// When each tick was sent to a client, and when the client handled it. Ids start at 1
public class TickHistory {
    private const int CAPACITY = 512; // More than 25 seconds

    private readonly TickRecord[] _ticks = new TickRecord[CAPACITY];

    public int LastSent { get; private set; }
    public int LastHandled { get; private set; }

    // Anything older was overwritten
    public int FirstKept => Math.Max(1, LastSent - CAPACITY + 1);

    public ref TickRecord Get(int tickId) => ref _ticks[tickId % CAPACITY];

    // Returns the id of the tick
    public int AddSent(long worldTime) {
        LastSent++;
        Get(LastSent) = new TickRecord { WorldTime = worldTime, SentAt = GameLogic.Now };
        return LastSent;
    }

    // Includes every tick before it that wasn't handled yet
    public void SetHandled(int tickId, int time) {
        for (var id = Math.Max(LastHandled + 1, FirstKept); id <= tickId; id++)
            Get(id).HandledAt = time;
        LastHandled = tickId;
    }
}
