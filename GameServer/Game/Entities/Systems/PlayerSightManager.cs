using Common;
using Common.Game;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Utilities;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace GameServer.Game.Entities.Systems;

public class PlayerSightManager(World world, int capacity) : ManagerBase<PlayerSight>(world, capacity) {
    private struct Frustum
    {
        public int Row;
        public float Start;
        public float End;
    }

    // What changed about a player, for the others
    private struct PlayerUpdate {
        public ObjectStatusData Status;
        public bool IsForEveryone; // Only for the ones that are near otherwise
    }

    public const int SIGHT_RADIUS = 20;
    public const int SIGHT_RADIUS_SQR = SIGHT_RADIUS * SIGHT_RADIUS;

    // Players that are further than this only show up in the minimap, so they're updated less often. It's more than the
    // sight radius because where they're shown has to be right by the time that they can block shots, see PlayerTimeline
    private const int NEAR_RADIUS = 30;
    private const int NEAR_RADIUS_SQR = NEAR_RADIUS * NEAR_RADIUS;
    private const int FAR_UPDATE_TICKS = 5;

    private PooledList<TileData> _newTiles = new(50);
    private PooledList<ObjectData> _newEntities = new(50);
    private PooledList<ObjectDropData> _dropEntities = new(50);
    private HashSet<IntPoint> _forcedTileUpdates = [];
    private PooledList<EntityId> _removedEntities = new(50);
    private PooledList<EntityId> _removedScenery = new(50); // Since the last tick
    private PooledList<EntityId> _players = new(50); // Everyone in the world
    private PooledList<PlayerUpdate> _playerUpdates = new(50); // Only the ones that changed
    private readonly HashSet<EntityId> _hiddenPlayers = []; // Only seen by themselves
    private int _playersVersion; // Changes when a player enters
    private int _ticks;

    public override ref PlayerSight Add(ref PlayerSight elem) {
        _playersVersion++;
        return ref base.Add(ref elem);
    }

    public override void Tick(ref RealmTime time) {
        FindPlayers();
        foreach (ref var sight in this) {
            ref var playerStats = ref _world.EntityStats.Get(sight.Id);
            if (playerStats.Id == EntityId.Null)
                continue;

            var user = _world.Users[playerStats.Id];
            ProcessUpdate(user, ref playerStats, ref sight);
            ProcessNewtick(user, ref sight);
        }

        _forcedTileUpdates.Clear();
        _removedScenery.Reset();
    }

    // Everyone sees the same players, so this only has to be done once
    private void FindPlayers() {
        _ticks++;
        _players.Reset();
        _playerUpdates.Reset();
        _hiddenPlayers.Clear();
        foreach (ref var sight in this) {
            ref var stats = ref _world.EntityStats.Get(sight.Id);
            if (stats.Id == EntityId.Null)
                continue;

            _players.Add(sight.Id);
            if (_world.IsHidden(sight.Id))
                _hiddenPlayers.Add(sight.Id);
            AddPlayerUpdate(ref sight, ref stats);
        }
    }

    // Everyone gets what changed since the last time that they all did, every few ticks. The ones that are near also get
    // what's new on the ticks in-between
    private void AddPlayerUpdate(ref PlayerSight sight, ref EntityStats stats) {
        var hasPublicStats = false;
        for (var i = 0; i < stats.StatUpdateCount; i++) {
            var stat = (int)stats.StatUpdates[i].Type;
            if (!stats.PublicMask.IsSet(stat))
                continue;

            hasPublicStats = true;
            sight.PendingStats.Set(stat);
        }

        var isTurn = (_ticks + sight.Id.Index) % FAR_UPDATE_TICKS == 0; // So they don't all go on the same tick
        if (isTurn && (stats.Pos != sight.SharedPos || !sight.PendingStats.IsEmpty))
            _playerUpdates.Add(new PlayerUpdate { Status = GetSharedStatus(ref sight, ref stats), IsForEveryone = true });
        else if (hasPublicStats || stats.PositionUpdate)
            _playerUpdates.Add(new PlayerUpdate { Status = GetStatusData(ref stats) });
    }

    private static ObjectStatusData GetSharedStatus(ref PlayerSight sight, ref EntityStats stats) {
        var ret = GetStatusData(ref stats);
        ret.StatCount = 0;
        sight.SharedPos = stats.Pos;
        if (sight.PendingStats.IsEmpty)
            return ret;

        sight.SharedStats ??= ArrayPool<StatData>.Shared.Rent(EntityStats.STAT_COUNT);
        ret.StatUpdates = sight.SharedStats;
        for (var i = sight.PendingStats.NextSetBit(0); i != -1; i = sight.PendingStats.NextSetBit(i + 1))
            ret.StatUpdates[ret.StatCount++] = new StatData((StatType)i, stats.Stats[i]);
        sight.PendingStats.Clear();
        return ret;
    }

    // To be called when a player stops being hidden
    public void RefreshPlayers() {
        _playersVersion++;
    }

    public void SceneryRemoved(EntityId id) {
        _removedScenery.Add(id);
    }

    public void TileUpdate(IntPoint pos) {
        _forcedTileUpdates.Add(pos);
    }

    private void ProcessUpdate(User user, ref EntityStats playerStats, ref PlayerSight sight) {
        _newEntities.Reset();
        _dropEntities.Reset();
        sight.Statuses.Reset();

        var sightChanged = GetNewTiles(ref playerStats, ref sight);
        FindOutdatedTiles(ref sight, sightChanged);
        if (user.GameInfo.Char is { } chr) // Not there anymore if the player is leaving
            chr.ExplorationStats.TilesUncovered += _newTiles.Count;
        DropEntities(user, ref playerStats, ref sight);
        AddPlayers(ref playerStats, ref sight);
        AddEntities(user, ref playerStats, ref sight);
        ProcessScenery(ref playerStats, ref sight, sightChanged);

        if (_newTiles.Count == 0 && _newEntities.Count == 0 && _dropEntities.Count == 0)
            return;

        user.SendPacket(new Update(_newTiles.AsSpan(), _newEntities.AsSpan(), _dropEntities.AsSpan()));
    }

    // Returns true if the visible tiles were calculated again
    private bool GetNewTiles(ref EntityStats playerStats, ref PlayerSight sight) {
        _newTiles.Reset(); // Starts counting at 0

        var pX = (int)playerStats.Pos.X;
        var pY = (int)playerStats.Pos.Y;
        var width = _world.Map.Data.Width;
        var height = _world.Map.Data.Height;

        if (!_world.Map.Contains(pX, pY)) // Clients choose their own position
            return false;

        var pos = new IntPoint(pX, pY);
        if (sight.SightPos == pos && sight.SightVersion == _world.Map.SightVersion && !HasForcedUpdates(pos))
            return false;

        sight.SightPos = pos;
        sight.SightVersion = _world.Map.SightVersion;
        sight.VisibleTiles.Reset(pos);
        switch (_world.Config.Blocksight) {
            case World.UNBLOCKED_SIGHT:
                for (var y = pY - SIGHT_RADIUS; y <= pY + SIGHT_RADIUS; y++)
                    for (var x = pX - SIGHT_RADIUS; x <= pX + SIGHT_RADIUS; x++)
                        if (x >= 0 && x < width && y >= 0 && y < height &&
                            playerStats.TileDistSqr(x, y) <= SIGHT_RADIUS_SQR) {
                            AddVisibleTile(x, y, ref sight);
                        }

                break;
            case World.LINE_OF_SIGHT:
                // Always add origin
                AddVisibleTile(pX, pY, ref sight);

                // Scan all 8 octants
                for (var octant = 0; octant < 8; octant++) {
                    Scan(1, 0.0f, 1.0f, octant, pX, pY, width, height, ref sight);
                }
                break;
        }

        return true;
    }

    // Tiles that changed where the player can't see them are sent once they're visible again
    private void FindOutdatedTiles(ref PlayerSight sight, bool sightChanged) {
        foreach (var pos in _forcedTileUpdates) {
            var wasSent = sightChanged && sight.VisibleTiles.Contains(pos.X, pos.Y);
            if (!wasSent && sight.DiscoveredTiles.Contains(pos))
                sight.OutdatedTiles.Add(pos);
        }
    }

    private bool HasForcedUpdates(IntPoint center) {
        foreach (var pos in _forcedTileUpdates) {
            var dx = pos.X - center.X;
            var dy = pos.Y - center.Y;
            if (dx * dx + dy * dy <= SIGHT_RADIUS_SQR)
                return true;
        }

        return false;
    }

    private void Scan(int row, float startSlope, float endSlope, int octant, int px, int py,
        int width, int height, ref PlayerSight sight) {
        // A radius of 20 will never need more than ~20-30 stack depth
        Span<Frustum> stack = stackalloc Frustum[SIGHT_RADIUS + 5];
        int stackIdx = 0;

        // Push initial frustum
        stack[stackIdx++] = new Frustum { Row = 1, Start = 0f, End = 1f };

        while (stackIdx > 0)
        {
            var f = stack[--stackIdx];
            if (f.Row > SIGHT_RADIUS || f.Start >= f.End) continue;

            float nextStartSlope = f.Start;
            bool prevTileBlocked = false;

            for (int col = 0; col <= f.Row; col++)
            {
                float leftSlope = (col - 0.5f) / f.Row;
                float rightSlope = (col + 0.5f) / f.Row;

                if (rightSlope < f.Start) continue;
                if (leftSlope > f.End) break;

                var (wx, wy) = OctantTransform(octant, px, py, f.Row, col);

                // Inline the visibility check logic
                if (wx >= 0 && wx < width && wy >= 0 && wy < height)
                {
                    int dx = wx - px;
                    int dy = wy - py;
                    if ((dx * dx + dy * dy) <= SIGHT_RADIUS_SQR)
                    {
                        AddVisibleTile(wx, wy, ref sight);
                    }
                }

                bool currentBlocked = (wx < 0 || wx >= width || wy < 0 || wy >= height) || _world.Map.BlocksSight(wx, wy);

                if (prevTileBlocked && !currentBlocked)
                {
                    nextStartSlope = leftSlope;
                }
                else if (!prevTileBlocked && currentBlocked && col > 0)
                {
                    // Instead of recursion, push the "branch" to our stack
                    if (stackIdx < stack.Length)
                    {
                        stack[stackIdx++] = new Frustum { Row = f.Row + 1, Start = nextStartSlope, End = leftSlope };
                    }
                }
                prevTileBlocked = currentBlocked;
            }

            if (!prevTileBlocked)
            {
                stack[stackIdx++] = new Frustum { Row = f.Row + 1, Start = nextStartSlope, End = f.End };
            }
        }
    }

    private void AddVisibleTile(int x, int y, ref PlayerSight sight) {
        var pos = new IntPoint(x, y);
        if (!sight.VisibleTiles.Add(pos)) // Octants overlap
            return;

        var groundType = _world.Map.GetGroundType(x, y);
        var isNew = sight.DiscoveredTiles.Add(pos);
        var isOutdated = sight.OutdatedTiles.Count != 0 && sight.OutdatedTiles.Remove(pos);

        // Clients already have nothing there, they only need to know if there was something before
        if (isNew ? groundType != WorldMap.EMPTY_GROUND : isOutdated || _forcedTileUpdates.Contains(pos))
            _newTiles.Add(new TileData(x, y, groundType));
    }

    private void DropEntities(User user, ref EntityStats playerStats, ref PlayerSight sight) {
        _removedEntities.Reset();
        var questId = _world.PlayerProgress.Get(sight.Id).QuestId;
        foreach (var enId in sight.VisibleEntities.Keys) {
            ref var en = ref _world.Entities.Get(enId);
            if (en.Id != EntityId.Null) {
                if (en.Type == EntityType.Player) {
                    if (!CanSeePlayer(ref sight, enId))
                        _removedEntities.Add(enId);
                    continue; // Always visible otherwise
                }

                if (enId == questId)
                    continue;

                ref var stats = ref _world.EntityStats.Get(enId);
                if (playerStats.DistSqr(ref stats) <= SIGHT_RADIUS_SQR && IsVisible(user, ref sight, enId, en.Type, stats.Pos.X, stats.Pos.Y))
                    continue;
            }

            _removedEntities.Add(enId);
        }

        ref var timeline = ref _world.PlayerTimelines.Get(sight.Id);
        foreach (var enId in _removedEntities) {
            sight.VisibleEntities.Remove(enId);
            timeline.RemoveAlly(enId);
            _dropEntities.Add(new ObjectDropData { ObjectId = enId });
        }
    }

    // Players see each other no matter where they are
    private void AddPlayers(ref EntityStats playerStats, ref PlayerSight sight) {
        if (HasUpdates(ref playerStats)) {
            var ownStatus = GetStatusData(ref playerStats);
            ownStatus.PrivacyMask = playerStats.PrivateMask;
            sight.Statuses.Add(ownStatus);
        }

        foreach (ref var update in _playerUpdates.AsSpan()) {
            ref var status = ref update.Status;
            if (!update.IsForEveryone && playerStats.Pos.DistSqr(status.Pos) > NEAR_RADIUS_SQR)
                continue;

            if (status.ObjectId != sight.Id && CanSeePlayer(ref sight, status.ObjectId))
                sight.Statuses.Add(status);
        }

        if (sight.PlayersVersion == _playersVersion)
            return;

        sight.PlayersVersion = _playersVersion;
        ref var timeline = ref _world.PlayerTimelines.Get(sight.Id);
        foreach (var playerId in _players)
            if (CanSeePlayer(ref sight, playerId) && sight.VisibleEntities.TryAdd(playerId, timeline.NextTick)) {
                ref var stats = ref _world.EntityStats.Get(playerId);
                if (playerId != sight.Id)
                    timeline.AddAlly(playerId, stats.History);
                var data = GetObjectData(_world.Entities.Get(playerId).ObjectType, ref stats);
                if (playerId == sight.Id)
                    data.Status.PrivacyMask = stats.PrivateMask;
                _newEntities.Add(data);
            }
    }

    private bool CanSeePlayer(ref PlayerSight sight, EntityId playerId) {
        return playerId == sight.Id || !_hiddenPlayers.Contains(playerId);
    }

    private void AddEntities(User user, ref EntityStats playerStats, ref PlayerSight sight) {
        var tickId = _world.PlayerTimelines.Get(sight.Id).NextTick;
        var questId = _world.PlayerProgress.Get(sight.Id).QuestId;
        foreach (var en in _world.Map.GetEntitiesWithin(playerStats.Pos, SIGHT_RADIUS_SQR)) {
            if (en.Type == EntityType.Player || en.Id == questId || !IsVisible(user, ref sight, en.Id, en.Type, en.X, en.Y))
                continue;

            AddEntity(en.Id, en.ObjectType, tickId, ref sight);
        }

        // The client always shows where the quest is, no matter how far away
        ref var quest = ref _world.Entities.Get(questId);
        if (quest.Id != EntityId.Null)
            AddEntity(questId, quest.ObjectType, tickId, ref sight);
    }

    private void AddEntity(EntityId id, ushort objectType, int tickId, ref PlayerSight sight) {
        ref var stats = ref _world.EntityStats.Get(id);
        if (HasUpdates(ref stats))
            sight.Statuses.Add(GetStatusData(ref stats));
        if (sight.VisibleEntities.TryAdd(id, tickId))
            _newEntities.Add(GetObjectData(objectType, ref stats));
    }

    // Scenery never moves, so the client can keep it after leaving its range or line of sight, otherwise walls pop in and
    // out. There's only something new to look for when the player gets to another tile
    private void ProcessScenery(ref EntityStats playerStats, ref PlayerSight sight, bool sightChanged) {
        foreach (var id in _removedScenery)
            if (sight.VisibleScenery.Remove(id))
                _dropEntities.Add(new ObjectDropData { ObjectId = id });

        foreach (var id in _world.EntityStats.ChangedScenery) {
            ref var stats = ref _world.EntityStats.Get(id);
            if (stats.Id != EntityId.Null && sight.VisibleScenery.Contains(id))
                sight.Statuses.Add(GetStatusData(ref stats));
        }

        if (!sightChanged && sight.SceneryVersion == _world.Map.SceneryVersion)
            return;

        sight.SceneryVersion = _world.Map.SceneryVersion;
        foreach (var en in _world.Map.GetSceneryWithin(playerStats.Pos, SIGHT_RADIUS_SQR))
            if (IsTileVisible(ref sight, en.X, en.Y) && sight.VisibleScenery.Add(en.Id))
                _newEntities.Add(GetObjectData(en.ObjectType, ref _world.EntityStats.Get(en.Id)));
    }

    private static bool HasUpdates(ref EntityStats stats) {
        return stats.StatUpdateCount != 0 || stats.PositionUpdate;
    }

    // Both of these only include public stats, the mask has to be replaced for the player that owns them
    private static ObjectStatusData GetStatusData(ref EntityStats stats) {
        return new ObjectStatusData {
            ObjectId = stats.Id,
            Pos = stats.Pos,
            StatUpdates = stats.StatUpdates,
            StatCount = stats.StatUpdateCount,
            PrivacyMask = stats.PublicMask
        };
    }

    private static ObjectData GetObjectData(ushort objectType, ref EntityStats stats) {
        return new ObjectData {
            ObjectType = objectType,
            Status = new ObjectStatusData {
                ObjectId = stats.Id,
                Pos = stats.Pos,
                Stats = stats.Stats,
                StatCount = EntityStats.STAT_COUNT,
                PrivacyMask = stats.PublicMask
            }
        };
    }

    // Has to be sent even when there's nothing new, the client only sends its position as a response to this
    private void ProcessNewtick(User user, ref PlayerSight sight) {
        user.SendPacket(new NewTick(_world.PlayerTimelines.Get(sight.Id).AddTick(), sight.Statuses));
    }

    // Doesn't check the distance
    private bool IsVisible(User user, ref PlayerSight sight, EntityId id, EntityType type, float x, float y) {
        if (_world.Focuses.GetControlledMob(user.GameInfo.PlayerId) == id)
            return true;

        if (type == EntityType.Container && !_world.EntityInventories.Get(id).OwnedBy(user.GameInfo.Account.Id))
            return false;

        if (type == EntityType.Ally && !user.GameInfo.Options.AllyEntities &&
            _world.AllyEntities.Get(id).OwnerId != user.GameInfo.PlayerId)
            return false;

        return IsTileVisible(ref sight, x, y);
    }

    private bool IsTileVisible(ref PlayerSight sight, float x, float y) {
        return _world.Config.Blocksight != World.LINE_OF_SIGHT || sight.VisibleTiles.Contains((int)x, (int)y);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static (int wx, int wy) OctantTransform(int octant, int px, int py, int row, int col) =>
        octant switch {
            0 => (px + col, py - row),
            1 => (px + row, py - col),
            2 => (px + row, py + col),
            3 => (px + col, py + row),
            4 => (px - col, py + row),
            5 => (px - row, py + col),
            6 => (px - row, py - col),
            7 => (px - col, py - row),
            _ => (px, py)
        };
}