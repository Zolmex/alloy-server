using Common.Game;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class PlayerTimelinesManager(World world, int capacity) : ManagerBase<PlayerTimeline>(world, capacity) {
    public override void Tick(ref RealmTime time) {
        foreach (ref var timeline in this)
            timeline.Tick();
    }
}
