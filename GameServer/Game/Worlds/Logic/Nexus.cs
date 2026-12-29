using Common.Resources.Config;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Worlds.Logic;

public class Nexus : World {
    private const int PORTAL_GAP_SQR = 3 * 3;

    private static readonly Logger _log = new (typeof(Nexus));
    
    private readonly Dictionary<World, (EntityId PortalId, IntPoint Tile)> _portals = []; // Realms, and the worlds from /link
    private readonly List<IntPoint> _realmPortalTiles = [];
    
    public Nexus() : base(NEXUS_ID, -1, WorldLibrary.WorldConfigs["Nexus"]) {
        foreach (var pos in Map.Regions[TileRegion.Realm_Portals])
            _realmPortalTiles.Add(pos);

        for (var i = 0; i < GameServerConfig.Config.RealmCount && _portals.Count < _realmPortalTiles.Count; i++)
            AddRealmPortal();
    }

    // Opens a new realm. Returns false when there's no space for its portal
    public bool AddRealmPortal() {
        if (GetFreeTiles().Length == 0) {
            _log.Error($"All realm portal regions have been occupied ({_realmPortalTiles.Count}).");
            return false;
        }

        var realm = new Realm();
        RealmManager.AddWorld(realm);
        PlacePortal(realm);
        return true;
    }

    public bool HasPortalTo(World world) {
        return _portals.ContainsKey(world);
    }

    // For any other world, the portal is there until the world gets removed. Returns false when there's no space for it
    public bool AddPortal(World world) {
        // Realms that are being replaced need theirs back
        var missingRealms = GameServerConfig.Config.RealmCount - _portals.Keys.Count(i => i is Realm);
        if (GetFreeTiles().Length <= Math.Max(0, missingRealms))
            return false;

        PlacePortal(world);
        return true;
    }

    private IntPoint[] GetFreeTiles() {
        foreach (var world in _portals.Keys) // These portals remove themselves
            if (world.Deleted)
                _portals.Remove(world);

        return _realmPortalTiles.Where(t => _portals.Values.All(p => p.Tile != t)).ToArray();
    }

    private void PlacePortal(World world) {
        var freeTiles = GetFreeTiles();
        var en = new Entity(0x0704);
        ref var portal = ref EnterWorld(ref en);

        // The names cover each other when they're too close, but that's better than not opening the portal
        var spacedTiles = freeTiles.Where(t => _portals.Values.All(p => GetDistSqr(p.Tile, t) >= PORTAL_GAP_SQR)).ToArray();
        var tile = (spacedTiles.Length != 0 ? spacedTiles : freeTiles).RandomElement();
        portal.Move(this, tile.X, tile.Y);
        _portals[world] = (portal.Id, tile);

        ref var portalData = ref PortalDatas.Get(portal.Id);
        portalData.LinkTo(world);
        portalData.DisplayPlayerCount = true;
    }

    private static int GetDistSqr(IntPoint a, IntPoint b) {
        return (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y);
    }

    // Returns false if there wasn't any
    public bool RemovePortal(World world) {
        if (!_portals.Remove(world, out var portal))
            return false;

        LeaveWorld(portal.PortalId);
        return true;
    }
}
