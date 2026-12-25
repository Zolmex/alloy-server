using Common.Game;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class PlayerProgressManager(World world, int capacity) : ManagerBase<PlayerProgress>(world, capacity) {

    public override void Tick(ref RealmTime time) {
        foreach (ref var progress in this) {
            progress.Tick(ref time);
        }
    }
}
