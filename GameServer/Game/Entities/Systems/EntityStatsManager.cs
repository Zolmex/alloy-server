using System;
using System.Collections.Generic;
using Common.Game;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class EntityStatsManager(World world, int capacity) : ChangeTrackingManager<EntityStats>(world, capacity) {
    
    protected override void TickComponent(ref EntityStats stats, ref RealmTime time) {
        stats.Tick();
        if (stats.StatUpdateCount != 0) // Players see these updates during the next tick, they have to be cleared after that
            MarkChanged(stats.Id);
    }
}