using System.Numerics;

namespace GameServer.Game.Entities.Projectiles;

// Follows an entity the way that a client shows it, which is gliding towards its position on the last tick that was
// handled. Has to do the same as the client's Glide
public struct ScreenTracker {
    private const float GLIDE_RATE = 0.004f; // Per ms
    private const int GLIDE_MEMORY_MS = 2000; // Older positions don't make a difference anymore

    private readonly TickHistory _ticks;
    private readonly PositionHistory _history;
    private readonly int _lastTick;
    private int _tick;
    private int _start; // Of the current glide
    private Vector2 _from;
    private Vector2 _to;

    // The ticks are the first and last ones where the client knew about the entity. Both have to be handled already
    public ScreenTracker(TickHistory ticks, PositionHistory history, int firstTick, int lastTick, int time) {
        _ticks = ticks;
        _history = history;
        _lastTick = lastTick;
        _tick = GetStartTick(ticks, firstTick, lastTick, time);

        ref var tick = ref ticks.Get(_tick);
        _start = tick.HandledAt;
        _from = _to = history.Get(tick.WorldTime);
    }

    // Nothing older than this tick makes a difference at that time
    public static int GetStartTick(TickHistory ticks, int firstTick, int lastTick, int time) {
        firstTick = Math.Max(firstTick, ticks.FirstKept);
        var tick = lastTick;
        while (tick > firstTick && ticks.Get(tick).HandledAt > time - GLIDE_MEMORY_MS)
            tick--;
        return tick;
    }

    // The time is the client's, and can't go back between calls
    public Vector2 GetPos(int time) {
        while (_tick < _lastTick && _ticks.Get(_tick + 1).HandledAt <= time) {
            ref var tick = ref _ticks.Get(++_tick);
            _from = GlideTo(tick.HandledAt);
            _to = _history.Get(tick.WorldTime);
            _start = tick.HandledAt;
        }

        return GlideTo(time);
    }

    private readonly Vector2 GlideTo(int time) {
        return _to + (_from - _to) * MathF.Exp(-GLIDE_RATE * Math.Max(0, time - _start));
    }
}
