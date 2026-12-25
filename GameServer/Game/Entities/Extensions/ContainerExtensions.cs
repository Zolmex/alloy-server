using Common.Resources.Xml.Descriptors;
using Common.Structs;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

public static class ContainerExtensions {
    private const int BAG_LIFETIME_MS = 60_000;

    extension(World world) {
        // Bags without an owner can be opened by anyone
        public void SpawnBag(ushort bagType, WorldPosData pos, IEnumerable<Item> items, int ownerAccId = -1) {
            var entity = new Entity(bagType);
            ref var bag = ref world.EnterWorld(ref entity);
            bag.Move(world, pos.X, pos.Y);

            var bagId = bag.Id;
            ref var inv = ref world.EntityInventories.Get(bagId);
            inv.SetItems(items);
            if (ownerAccId != -1)
                inv.OwnerAccIds.Add(ownerAccId);

            world.AddTimedAction(BAG_LIFETIME_MS, w => w.LeaveWorld(bagId));
        }
    }
}
