using System;
using System.Buffers;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

public struct PlayerSight : IEntityIdentifiable, IDisposable {
    public EntityId Id { get; set; }

    public Dictionary<EntityId, int> VisibleEntities = []; // And the tick when the client started seeing them. Doesn't include scenery
    public HashSet<EntityId> VisibleScenery = [];
    public PooledList<ObjectStatusData> Statuses = new(50);
    public TileWindow VisibleTiles = new(PlayerSightManager.SIGHT_RADIUS);
    public BitArray2D DiscoveredTiles;
    public HashSet<IntPoint> OutdatedTiles = []; // Changed while they were out of sight, the client still has the old ones

    // Where and when VisibleTiles was calculated, it stays the same until one of these changes
    public IntPoint SightPos;
    public int SightVersion = -1;

    // Same, for players and scenery. Both can be a lot, and there's rarely anything new
    public int PlayersVersion = -1;
    public int SceneryVersion = -1;

    // What everyone else already knows, or still has to be told, about this player. See PlayerSightManager.FindPlayers
    public WorldPosData SharedPos;
    public BitMask256 PendingStats;
    public StatData[] SharedStats; // Null until it's needed

    public PlayerSight(World world, ref Entity en) {
        Id = en.Id;
        DiscoveredTiles = new BitArray2D(world.Map.Data.Width, world.Map.Data.Height);
    }
    
    public void Dispose() {
        VisibleEntities.Clear();
        VisibleScenery.Clear();
        OutdatedTiles.Clear();
        Statuses.Dispose();
        DiscoveredTiles.Dispose();
        if (SharedStats != null)
            ArrayPool<StatData>.Shared.Return(SharedStats);
        SharedStats = null;
    }
}