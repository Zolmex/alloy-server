using Common.Game;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class PlayerTradesManager(World world, int capacity) : ManagerBase<PlayerTrade>(world, capacity) {

    public override void Tick(ref RealmTime time) {
        foreach (ref var trade in this) {
            trade.Tick(ref time);
        }
    }
}
