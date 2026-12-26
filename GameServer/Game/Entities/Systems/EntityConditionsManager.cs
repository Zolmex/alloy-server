using Common.Game;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class EntityConditionsManager(World world, int capacity) : ManagerBase<EntityConditions>(world, capacity) {

    public override void Tick(ref RealmTime time) {
        foreach (ref var conditions in this) {
            conditions.Tick();
        }
    }
}
