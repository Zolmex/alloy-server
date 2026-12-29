using System;
using System.Collections.Generic;
using Common.Game;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class EntityStatsManager(World world, int capacity) : ChangeTrackingManager<EntityStats>(world, capacity) {

    // Scenery with stat updates, or that was moved. Players only look for it when they move, so these have to be known
    public readonly PooledList<EntityId> ChangedScenery = new();

    public override void Tick(ref RealmTime time) {
        ChangedScenery.Reset();
        base.Tick(ref time);
    }

    // Has to be called before the players' sights tick
    public void SceneryMoved(EntityId id) {
        ChangedScenery.Add(id);
    }

    protected override void TickComponent(ref EntityStats stats, ref RealmTime time) {
        stats.Tick(ref time);
        if (stats.StatUpdateCount == 0)
            return;

        MarkChanged(stats.Id); // Players see these updates during the next tick, they have to be cleared after that
        if (stats.Type == EntityType.StaticObject)
            ChangedScenery.Add(stats.Id);
    }
}
