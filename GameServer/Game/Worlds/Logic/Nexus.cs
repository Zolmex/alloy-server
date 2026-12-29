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
    
    private readonly Dictionary<Realm, (EntityId PortalId, IntPoint Tile)> _realmPortals = [];
    private readonly List<IntPoint> _realmPortalTiles = [];
    
    public Nexus() : base(NEXUS_ID, -1, WorldLibrary.WorldConfigs["Nexus"]) {
        foreach (var pos in Map.Regions[TileRegion.Realm_Portals])
            _realmPortalTiles.Add(pos);

        for (var i = 0; i < GameServerConfig.Config.RealmCount && _realmPortals.Count < _realmPortalTiles.Count; i++)
            AddRealmPortal();
    }

    // Opens a new realm. Returns false when there's no space for its portal
    public bool AddRealmPortal() {
        var freeTiles = _realmPortalTiles.Where(t => _realmPortals.Values.All(p => p.Tile != t)).ToArray();
        if (freeTiles.Length == 0) {
            _log.Error($"All realm portal regions have been occupied ({_realmPortalTiles.Count}).");
            return false;
        }

        var realm = new Realm();
        RealmManager.AddWorld(realm);

        var en = new Entity(0x0704);
        ref var portal = ref EnterWorld(ref en);

        // The names cover each other when they're too close, but that's better than not opening the realm
        var spacedTiles = freeTiles.Where(t => _realmPortals.Values.All(p => GetDistSqr(p.Tile, t) >= PORTAL_GAP_SQR)).ToArray();
        var tile = (spacedTiles.Length != 0 ? spacedTiles : freeTiles).RandomElement();
        portal.Move(this, tile.X, tile.Y);
        _realmPortals[realm] = (portal.Id, tile);

        ref var portalData = ref PortalDatas.Get(portal.Id);
        portalData.LinkTo(realm);
        portalData.DisplayPlayerCount = true;
        return true;
    }

    private static int GetDistSqr(IntPoint a, IntPoint b) {
        return (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y);
    }

    public void RemoveRealmPortal(Realm realm) {
        if (_realmPortals.Remove(realm, out var portal))
            LeaveWorld(portal.PortalId);
    }
}
