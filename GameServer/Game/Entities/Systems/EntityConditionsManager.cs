using Common.Game;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class EntityConditionsManager(World world, int capacity) : ChangeTrackingManager<EntityConditions>(world, capacity) {

    protected override void TickComponent(ref EntityConditions conditions, ref RealmTime time) {
        conditions.Tick();
        if (conditions.HasEffects) // Has to be checked again on the next tick
            MarkChanged(conditions.Id);
    }
}
