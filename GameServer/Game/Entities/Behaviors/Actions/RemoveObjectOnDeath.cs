using Common.Game;
using Common.Resources.Xml;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Events;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Behaviors.Actions;

public record RemoveObjectOnDeath : BehaviorScript {
    private readonly string _objName;
    private readonly int _range;
    private readonly (int XMin, int XMax, int YMin, int YMax)? _area;

    public RemoveObjectOnDeath(string objName, int range) {
        _objName = objName;
        _range = range;
    }

    // Only the ones in a rectangle, in tiles from the one it died on
    public RemoveObjectOnDeath(string objName, int xMin, int xMax, int yMin, int yMax) {
        _objName = objName;
        _area = (xMin, xMax, yMin, yMax);
    }

    public override void Start(ref EntityView host) {
        host.Events.OnDeath.Subscribe(OnDeath);
    }

    public override void End(ref EntityView host, ref RealmTime time) {
        host.Events.OnDeath.Unsubscribe(OnDeath);
    }

    public void OnDeath(ref DeathEvent evt) {
        ref var stats = ref evt.World.EntityStats.Get(evt.HostId);
        if (_area is { } area) {
            RemoveArea(evt.World, stats.Pos, area);
            return;
        }

        foreach (var id in evt.World.Map.GetEntitiesByName(stats.Pos, _objName, _range * _range))
            evt.World.LeaveWorld(id);
    }

    private void RemoveArea(World world, WorldPosData pos, (int XMin, int XMax, int YMin, int YMax) area) {
        var type = XmlLibrary.Id2Object(_objName)?.ObjectType;
        for (var x = (int)pos.X + area.XMin; x <= (int)pos.X + area.XMax; x++)
            for (var y = (int)pos.Y + area.YMin; y <= (int)pos.Y + area.YMax; y++) {
                var tile = world.Map[x, y];
                if (tile.Exists && tile.ObjectId != EntityId.Null && tile.ObjectType == type)
                    world.LeaveWorld(tile.ObjectId); // The tile is freed along with it
            }
    }
}