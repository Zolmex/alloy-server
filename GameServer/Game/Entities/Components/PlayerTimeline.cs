using System.Numerics;
using System.Runtime.InteropServices;
using Common;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components.Data;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Entities.Projectiles;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

// Works out what a player has seen on its screen, to know which enemy projectiles hit it without having to trust its
// client. The client only says when it handled each thing and where its player was, everything else is calculated the same
// way on both sides. Also checks the hits on enemies, those do depend on the client reporting them.
// See Agents/plans/hit-validation.md
public struct PlayerTimeline : IEntityIdentifiable, IDisposable {
    private const ushort EMPTY_GROUND = 0xFF;

    private const float HIT_DIST = 0.5f;
    private const float HIT_TOLERANCE = 0.01f; // Hits that are this close to missing depend on the client reporting them
    private const float CLEAR_HIT_DIST_SQR = (HIT_DIST - HIT_TOLERANCE) * (HIT_DIST - HIT_TOLERANCE);
    private const float ALLY_HIT_DIST = HIT_DIST + 0.02f;
    private const float ALLY_HIT_DIST_SQR = ALLY_HIT_DIST * ALLY_HIT_DIST;
    private const float START_TOLERANCE_SQR = 0.1f * 0.1f; // Between where shots start on the client and here

    private const int RESPONSE_TIMEOUT_MS = 5000; // Only while there are shots that could hit the player
    private const int LOADING_TIMEOUT_MS = 20_000; // Same, before the client starts moving
    private const int SERVER_STALL_MS = 1000; // Responses may still be waiting to be read after a tick this long
    private const int MAX_CLOCK_ERROR_MS = 1000;
    private const double MAX_CLOCK_DRIFT = 0.001; // No two clocks run at the exact same speed
    private const float MAX_SAVED_MOVE_SECONDS = 0.5f;
    private const int CONDITIONS_DELAY_TICKS = 2; // Between a condition effect ending and clients being told about it
    private const int MAX_PENDING_HITS = 2000;
    private const int MAX_SHOT_POSITIONS = 256; // More than what clients send at once
    private const int SUSPICIOUS_COUNT = 10; // Honest clients shouldn't get anywhere near this

    private static readonly Logger _log = new(typeof(PlayerTimeline));

    private readonly record struct PendingVolley(EnemyVolley Volley, int OwnerFirstTick, int AfterTick, long SentAt);

    private readonly record struct PendingGoto(WorldPosData Pos, int AfterTick);

    private readonly record struct Ally(EntityId Id, PositionHistory History, int FirstTick, int LastTick);

    public EntityId Id { get; set; }

    private readonly World _world;
    private readonly TickHistory _ticks = new();
    private readonly Queue<PendingVolley> _volleys = []; // Sent, but not shown by the client yet
    private readonly Queue<PendingGoto> _gotos = [];
    private readonly List<EnemyShot> _shots = []; // The ones that end are kept until the next Move, in case they're reported
    private readonly List<Ally> _allies = []; // Includes the ones that left recently
    private readonly List<TimedPos> _path = []; // From the last Move that was handled
    private readonly List<EnemyVolley> _hits = []; // Same
    private readonly List<PendingHit> _enemyHits = []; // Since the last Move
    private ShotOrigin _shotOrigin; // Same, null if the player hasn't shot

    private bool _isStarted; // By the first Move
    private long _lastMoveAt;
    private int _time; // Last one that the client has sent, from its clock
    private int _lastFrameAt; // What the client showed when it sent the last Move is from here or later
    private WorldPosData _pos; // On the client's screen, unless it was rejected
    private bool _isRejected; // The client is somewhere that it can't be, until it handles a Goto
    private float _savedMove; // Tiles that it could have moved, but didn't
    private int _vulnerableAt; // Tick when the client knows that the player can be hit again

    // Range of possible differences between the client's clock and this one, depending on how long packets take
    private double _minClockOffset = double.NegativeInfinity;
    private double _maxClockOffset = double.PositiveInfinity;

    private int _forcedHits;
    private int _unreportedHits;
    private int _ignoredVolleys;
    private int _wrongStarts;
    private int _checkedHits; // On enemies
    private int _rejectedHits;
    private bool _isSuspicious;

    public PlayerTimeline(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
        _lastMoveAt = GameLogic.Now;
    }

    // Moved by the server, and the client hasn't acknowledged it yet
    public readonly bool IsTeleporting => _gotos.Count != 0;

    public readonly int NextTick => _ticks.LastSent + 1;

    // To be called when sending a NewTick, returns its id
    public int AddTick() {
        var tickId = _ticks.AddSent(GameLogic.WorldTime.TotalElapsedMs);
        _ticks.Get(tickId).IsInspired = _world.EntityConditions.Get(Id).Has(ConditionEffectIndex.Inspired);
        if (IsUntouchable())
            _vulnerableAt = tickId + CONDITIONS_DELAY_TICKS;
        return tickId;
    }

    // To be called when sending an EnemyShoot
    public void AddVolley(EnemyVolley volley, int ownerFirstTick) {
        _volleys.Enqueue(new PendingVolley(volley, ownerFirstTick, _ticks.LastSent, GameLogic.Now));
    }

    // To be called when sending a Goto that moves this player
    public void AddGoto(WorldPosData pos) {
        _gotos.Enqueue(new PendingGoto(pos, _ticks.LastSent));
    }

    // The client finds out late about this effect, so for a moment its shots have another speed
    public readonly bool KnowsInspired(bool isInspired) {
        for (var id = Math.Max(_ticks.LastHandled - CONDITIONS_DELAY_TICKS, _ticks.FirstKept); id <= _ticks.LastSent; id++)
            if (_ticks.Get(id).IsInspired != isInspired)
                return false;
        return true;
    }

    // For the player's own projectiles, before adding them to the world
    public void AddShot(ref Projectile proj, bool isSentToClient) {
        if (isSentToClient)
            proj.SentAfterTick = _ticks.LastSent;
        else
            proj.Origin = _shotOrigin ??= new ShotOrigin { LastFrameAt = _lastFrameAt };
    }

    // Can only be checked after the next Move, which tells when it could have happened
    public void AddEnemyHit(EntityId projId, EntityId targetId) {
        if (Id == EntityId.Null || _enemyHits.Count >= MAX_PENDING_HITS)
            return;

        ref var proj = ref _world.Projectiles.Get(projId);
        if (proj.Id == EntityId.Null || !proj.CanHit(targetId))
            return;

        proj.KeepForCheck();
        _enemyHits.Add(new PendingHit(projId, targetId, _ticks.LastHandled, _lastFrameAt, _time));
    }

    // Other players can block shots. To be called when they're added to an Update, before the tick
    public void AddAlly(EntityId id, PositionHistory history) {
        _allies.Add(new Ally(id, history, NextTick, int.MaxValue));
    }

    public void RemoveAlly(EntityId id) {
        for (var i = _allies.Count - 1; i >= 0; i--) {
            var ally = _allies[i];
            if (ally.LastTick < _ticks.FirstKept)
                _allies.RemoveAt(i);
            else if (ally.Id == id && ally.LastTick == int.MaxValue)
                _allies[i] = ally with { LastTick = NextTick };
        }
    }

    // Clients that stop responding don't take any damage, so they can't stay
    public void Tick() {
        if (GameLogic.WorldTime.ElapsedMsDelta >= SERVER_STALL_MS) // It's the server that didn't respond
            return;

        var now = GameLogic.WorldTime.TotalElapsedMs; // Same clock as Now, but from the start of the tick
        var waitingSince = _volleys.TryPeek(out var volley) ? volley.SentAt : long.MaxValue;
        if (now - _lastMoveAt > RESPONSE_TIMEOUT_MS && _shots.Exists(static shot => !shot.IsOver))
            waitingSince = Math.Min(waitingSince, _lastMoveAt);

        var timeout = _isStarted ? RESPONSE_TIMEOUT_MS : LOADING_TIMEOUT_MS;
        if (now - waitingSince > timeout && _world.Users.TryGetValue(Id, out var user))
            user.Kick("Your game stopped responding while under attack.");
    }

    // The volleys are the ones that the client has shown since the last Move, and the samples are where its player has been.
    // The last sample is from when it handled the tick. There are none if that was at the same time as the previous one
    public void HandleMove(User user, int tickId, TimedPos[] volleys, TimedPos[] samples) {
        if (Id == EntityId.Null) // Not in the world anymore
            return;

        if (!IsValid(tickId, volleys, samples)) {
            user.Kick("Your game sent an invalid move.");
            return;
        }

        var now = GameLogic.Now;
        var time = samples.Length == 0 ? _time : samples[^1].Time;
        if (!CheckClock(tickId, time, now)) {
            user.Kick("Your game's clock doesn't run at the right speed.");
            return;
        }

        WarnIfSuspicious(user); // Everything from the last Move was reported by now

        ref var stats = ref _world.EntityStats.Get(Id);
        if (!_isStarted) {
            _isStarted = true;
            _savedMove = float.MaxValue; // It can start moving right away
            _pos = stats.Pos;
            _time = samples[0].Time;
        }

        _lastMoveAt = now;
        _shots.RemoveAll(static shot => shot.IsOver);

        // Packets are handled in order, so the client must have handled everything that was sent before the tick
        while (_gotos.TryPeek(out var pendingGoto) && pendingGoto.AfterTick < tickId)
            FinishGoto();

        var knownTick = _ticks.LastHandled; // The client didn't know about anything newer until the end of this
        _ticks.SetHandled(tickId, time);
        FollowSamples(user, ref stats, samples);
        ShowVolleys(tickId, volleys);
        AdvanceShots(knownTick);
        if (!IsTeleporting)
            stats.Move(_pos);

        CheckEnemyHits();
        foreach (var volley in _hits) // Last, because these can change the player's stats and conditions
            TakeHit(volley);
        _hits.Clear();
    }

    public void HandleGotoAck() {
        if (IsTeleporting)
            FinishGoto();
    }

    // Always goes right after the Move from the same frame. There's nothing to gain from making up a hit, so it's trusted
    public void HandleHit(EntityId ownerId, ushort shotId) {
        foreach (ref var shot in CollectionsMarshal.AsSpan(_shots)) {
            if (shot.Volley.OwnerId != ownerId || shot.Id != shotId || shot.IsReported)
                continue;

            shot.IsReported = true;
            if (shot.HasHit) { // As expected
                _unreportedHits--;
                return;
            }

            shot.HasHit = true;
            shot.IsOver |= !shot.Volley.MultiHit;
            TakeHit(shot.Volley);
            return;
        }
    }

    private void CheckEnemyHits() {
        if (_shotOrigin != null) {
            _shotOrigin.Path = _path.GetRange(Math.Max(0, _path.Count - MAX_SHOT_POSITIONS),
                Math.Min(_path.Count, MAX_SHOT_POSITIONS)).ToArray();
            _shotOrigin = null;
        }

        foreach (var hit in _enemyHits) {
            ref var proj = ref _world.Projectiles.Get(hit.ProjectileId);
            if (proj.Id == EntityId.Null)
                continue;

            proj.StopKeeping();
            if (!proj.CanHit(hit.TargetId) ||
                _world.EntityStats.Get(hit.TargetId).Id == EntityId.Null) // Something else killed it
                continue;

            _checkedHits++;
            if (EnemyHitChecker.CouldHit(_world, _ticks, ref proj, hit, _time))
                proj.HitEntity(hit.TargetId);
            else {
                proj.RejectedHits++;
                if (!_isRejected) // Otherwise, its shots come from somewhere else until it goes back
                    _rejectedHits++;
            }
        }

        _enemyHits.Clear();
        if (_path.Count > 1) // There weren't any new frames otherwise
            _lastFrameAt = _path[^2].Time;
    }

    private readonly bool IsValid(int tickId, TimedPos[] volleys, TimedPos[] samples) {
        if (tickId < Math.Max(1, _ticks.LastHandled) || tickId > _ticks.LastSent)
            return false;

        if (volleys.Length > _volleys.Count || (!_isStarted && samples.Length == 0))
            return false;

        for (var i = 1; i < samples.Length; i++)
            if (samples[i].Time <= samples[i - 1].Time)
                return false;

        return !_isStarted || samples.Length == 0 || samples[0].Time > _time;
    }

    // The client was at this time at some point between the tick being sent and now. That gives a range for the difference
    // between both clocks, which stops making sense when one of them runs faster than the other
    private bool CheckClock(int tickId, int time, long now) {
        var drift = (now - _lastMoveAt) * MAX_CLOCK_DRIFT;
        _minClockOffset = Math.Max(_minClockOffset - drift, time - now);
        _maxClockOffset += drift;
        if (tickId >= _ticks.FirstKept)
            _maxClockOffset = Math.Min(_maxClockOffset, time - _ticks.Get(tickId).SentAt);
        return _minClockOffset - _maxClockOffset <= MAX_CLOCK_ERROR_MS;
    }

    private void FinishGoto() {
        _pos = _gotos.Dequeue().Pos;
        _isRejected = false;
        foreach (ref var shot in CollectionsMarshal.AsSpan(_shots))
            shot.PlayerPos = _pos; // It didn't go through everything in-between
    }

    private void FollowSamples(User user, ref EntityStats stats, TimedPos[] samples) {
        // The client leaves its player where it was, but here it's with the target
        var isSpectating = _world.Focuses.IsSpectating(Id);
        if (isSpectating)
            _pos = stats.Pos;

        _path.Clear();
        _path.Add(new TimedPos(_time, _pos));
        foreach (var sample in samples) {
            if (!isSpectating && !_isRejected && !TryMove(sample)) {
                _isRejected = true;
                if (!IsTeleporting) { // Otherwise, it's going to be somewhere else soon
                    stats.Move(_pos);
                    AddGoto(_pos);
                    user.SendPacket(new Goto(Id, _pos));
                }
            }

            _time = sample.Time;
            _path.Add(new TimedPos(_time, _pos));
        }
    }

    // Returns false if the player couldn't have gotten there
    private bool TryMove(TimedPos sample) {
        var speed = MovementExtensions.GetMaxSpeed(_world, Id, _pos);
        var maxDistance = Math.Min(_savedMove, speed * MAX_SAVED_MOVE_SECONDS) + speed * (sample.Time - _time) / 1000f;
        var distance = MathF.Sqrt(_pos.DistSqr(sample.Pos));
        if (!(distance <= maxDistance) || // Could be NaN
            !MovementExtensions.CanEnterTile(_world, _pos, sample.Pos) && !IsOwnTile(sample.Pos))
            return false;

        _savedMove = maxDistance - distance;
        if (distance > 0)
            _world.PlayerProgress.Get(Id).MoveAngle = _pos.AngleRadians(sample.Pos);
        _pos = sample.Pos;
        return true;
    }

    // Whether the only thing in the way is the wall that the player is controlling
    private readonly bool IsOwnTile(WorldPosData pos) {
        var mobId = _world.Focuses.GetControlledMob(Id);
        var tile = _world.Map[(int)pos.X, (int)pos.Y];
        return mobId != EntityId.Null && tile.Exists && tile.ObjectId == mobId;
    }

    private void ShowVolleys(int tickId, TimedPos[] volleys) {
        foreach (var volley in volleys) {
            var time = Math.Clamp(volley.Time, _path[0].Time, _time);
            ShowVolley(_volleys.Dequeue(), time, volley.Pos);
        }

        while (_volleys.TryPeek(out var ignored) && ignored.AfterTick < tickId) {
            _ignoredVolleys++;
            ShowVolley(_volleys.Dequeue(), _time, null);
        }
    }

    private void ShowVolley(PendingVolley pending, int time, WorldPosData? shownPos) {
        var volley = pending.Volley;
        Vector2 ownerPos = volley.OwnerPos;
        if (volley.OwnerHistory != null) {
            var lastTick = Math.Min(pending.AfterTick, _ticks.LastHandled);
            var tracker = new ScreenTracker(_ticks, volley.OwnerHistory, pending.OwnerFirstTick, lastTick, time);
            ownerPos = tracker.GetPos(time);
        }

        var startPos = ownerPos + volley.Offset.ToVec2();
        if (shownPos is { } pos) {
            var isOwn = volley.OwnerId == _world.Focuses.GetControlledMob(Id); // It's wherever the client says
            if (isOwn || Vector2.DistanceSquared(startPos, pos) <= START_TOLERANCE_SQR)
                startPos = pos;
            else
                _wrongStarts++;
        }

        var segment = 0;
        var playerPos = GetPlayerPos(time, ref segment);
        for (var i = 0; i < volley.Count; i++)
            _shots.Add(new EnemyShot(volley, i, time, startPos, playerPos));
    }

    private void AdvanceShots(int knownTick) {
        var canBeHit = knownTick >= _vulnerableAt && !IsUntouchable();
        var knownWorldTime = _ticks.Get(knownTick).WorldTime;
        foreach (ref var shot in CollectionsMarshal.AsSpan(_shots))
            AdvanceShot(ref shot, canBeHit, knownWorldTime);
    }

    // Has to do the same as Projectile.Advance on the client
    private void AdvanceShot(ref EnemyShot shot, bool canBeHit, long knownWorldTime) {
        var segment = 0;
        while (!shot.IsOver) {
            var step = shot.Steps + 1;
            var elapsed = step * EnemyShot.STEP_MS;
            var time = shot.StartTime + elapsed;
            if (time > _time) // Continues on the next Move
                return;

            var pos = shot.GetPos(step);
            if (elapsed > shot.Volley.LifetimeMs || HitsObstacle(ref shot, pos, knownWorldTime)) {
                shot.IsOver = true;
                return;
            }

            var playerPos = GetPlayerPos(time, ref segment);
            if (canBeHit && !shot.HasHit && !shot.IsBlocked &&
                GetClosestDistSqr(shot.Pos - shot.PlayerPos, pos - playerPos) <= CLEAR_HIT_DIST_SQR) {
                if (IsBlockedByAlly(ref shot, step))
                    shot.IsBlocked = true;
                else {
                    shot.HasHit = true;
                    shot.IsOver = !shot.Volley.MultiHit;
                    _forcedHits++;
                    _unreportedHits++; // Until the client reports it
                    _hits.Add(shot.Volley);
                }
            }

            shot.Steps = step;
            shot.Pos = pos;
            shot.PlayerPos = playerPos;
        }
    }

    // Shortest distance from the origin to anywhere between both positions, so fast shots don't skip over the player
    public static float GetClosestDistSqr(Vector2 from, Vector2 to) {
        var path = to - from;
        var lengthSqr = path.LengthSquared();
        var progress = lengthSqr == 0 ? 0 : Math.Clamp(-Vector2.Dot(from, path) / lengthSqr, 0f, 1f);
        return (from + path * progress).LengthSquared();
    }

    private readonly bool HitsObstacle(ref EnemyShot shot, Vector2 pos, long knownWorldTime) {
        var x = (int)pos.X;
        var y = (int)pos.Y;
        if (x == (int)shot.Pos.X && y == (int)shot.Pos.Y)
            return false;

        var map = _world.Map;
        if (!map.Contains(x, y) || map.GetGroundType(x, y) == EMPTY_GROUND ||
            !_world.PlayerSights.Get(Id).DiscoveredTiles.Contains(new IntPoint(x, y)))
            return true;

        // The client still shows the ones that were removed after the last tick that it knew about
        var flags = map.GetFlagsSince(x, y, knownWorldTime);
        return (flags & TileFlags.EnemyOccupySquare) != 0 ||
               (!shot.Volley.PassesCover && (flags & TileFlags.OccupySquare) != 0);
    }

    // On the client, shots that aren't multi hit disappear when they get to another player first
    private readonly bool IsBlockedByAlly(ref EnemyShot shot, int hitStep) {
        if (shot.Volley.MultiHit || _allies.Count == 0)
            return false;

        var min = shot.GetPos(1);
        var max = min;
        for (var step = 2; step < hitStep; step++) {
            var pos = shot.GetPos(step);
            min = Vector2.Min(min, pos);
            max = Vector2.Max(max, pos);
        }

        var oldestTick = ScreenTracker.GetStartTick(_ticks, 1, _ticks.LastHandled, shot.StartTime);
        foreach (var ally in _allies) {
            if (ally.FirstTick > _ticks.LastHandled || ally.LastTick < _ticks.FirstKept)
                continue;

            // Most of them are nowhere near, and following each one is slow
            var (center, radius) = ally.History.GetAreaSince(_ticks.Get(Math.Min(ally.LastTick, oldestTick)).WorldTime);
            var maxDist = radius + ALLY_HIT_DIST + 0.01f; // Rounding errors
            if (Vector2.DistanceSquared(center, Vector2.Clamp(center, min, max)) > maxDist * maxDist)
                continue;

            var lastTick = Math.Min(ally.LastTick, _ticks.LastHandled);
            var hiddenAt = ally.LastTick == lastTick ? _ticks.Get(lastTick).HandledAt : int.MaxValue;
            var tracker = new ScreenTracker(_ticks, ally.History, ally.FirstTick, lastTick, shot.StartTime);
            for (var step = 1; step < hitStep; step++) {
                var time = shot.StartTime + step * EnemyShot.STEP_MS;
                if (time > hiddenAt)
                    break;

                if (Vector2.DistanceSquared(shot.GetPos(step), tracker.GetPos(time)) <= ALLY_HIT_DIST_SQR)
                    return true;
            }
        }

        return false;
    }

    // From the last Move. The segment has to start at 0, and times can't go back while using the same one
    private readonly Vector2 GetPlayerPos(int time, ref int segment) {
        while (segment < _path.Count - 2 && _path[segment + 1].Time < time)
            segment++;

        var from = _path[segment];
        var to = _path[Math.Min(segment + 1, _path.Count - 1)]; // There's only one position without samples
        if (from.Time == to.Time)
            return to.Pos;

        return Vector2.Lerp(from.Pos, to.Pos, Math.Clamp((time - from.Time) / (float)(to.Time - from.Time), 0f, 1f));
    }

    // Projectiles go through players with these
    private readonly bool IsUntouchable() {
        ref var conditions = ref _world.EntityConditions.Get(Id);
        return conditions.Has(ConditionEffectIndex.Invincible) || conditions.Has(ConditionEffectIndex.Stasis) ||
               conditions.Has(ConditionEffectIndex.Paused);
    }

    private readonly void TakeHit(EnemyVolley volley) {
        // The client already shows the damage, without waiting for this
        _world.HitEntity(Id, volley.OwnerId, -1, volley.Damage, volley.Effects, false, volley.ArmorPiercing);
        _world.EntityCombat.Get(Id).NameAttacker(volley.OwnerId, volley.OwnerName);
    }

    // None of this lets a client cheat, but it's a sign that it was modified. Or that something here is wrong
    private void WarnIfSuspicious(User user) {
        var hidesHits = _unreportedHits >= SUSPICIOUS_COUNT && _unreportedHits > _forcedHits / 2;
        var makesUpHits = _rejectedHits >= SUSPICIOUS_COUNT && _rejectedHits > _checkedHits / 10;
        if (_isSuspicious || (!hidesHits && !makesUpHits && _ignoredVolleys < SUSPICIOUS_COUNT && _wrongStarts < SUSPICIOUS_COUNT))
            return;

        _isSuspicious = true;
        _log.Warn($"{user.GameInfo.Account.Name} doesn't see the same as the server: {_unreportedHits} of {_forcedHits} " +
                  $"hits weren't reported, {_ignoredVolleys} shots were ignored, {_wrongStarts} started somewhere else and {_rejectedHits} of " +
                  $"{_checkedHits} hits on enemies weren't possible");
    }

    public void Dispose() {
    }
}
