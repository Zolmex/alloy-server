using Common.Game;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class AllyEntityManager(World world, int capacity) : ManagerBase<AllyEntity>(world, capacity) {
    // Enemies look for these every time they need a target, and there are almost never any
    public readonly HashSet<EntityId> Decoys = [];

    public override ref AllyEntity Add(ref AllyEntity elem) {
        if (elem.IsDecoy)
            Decoys.Add(elem.Id);
        return ref base.Add(ref elem);
    }

    public override void Remove(EntityId id) {
        Decoys.Remove(id);
        base.Remove(id);
    }

    public override void Tick(ref RealmTime time) {
        foreach (ref var ally in this)
            if (_world.Entities.Get(ally.OwnerId).Id == EntityId.Null)
                _world.LeaveWorld(ally.Id);
    }
}
