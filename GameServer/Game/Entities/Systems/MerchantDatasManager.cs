using Common.Game;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

public class MerchantDatasManager(World world, int capacity) : ManagerBase<MerchantData>(world, capacity) {

    public override void Tick(ref RealmTime time) {
        foreach (ref var merchant in this) {
            merchant.Tick(ref time);
        }
    }
}
