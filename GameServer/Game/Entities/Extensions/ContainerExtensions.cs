using Common;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Extensions;

public static class ContainerExtensions {
    private const int LOOT_LIFETIME_MS = 120_000;
    private const int DROP_LIFETIME_MS = 60_000;
    private const int DROP_SIZE = 75; // Slightly smaller than loot

    extension(World world) {
        // Bags without an owner can be opened by anyone
        public void SpawnLootBag(int bagType, bool boosted, WorldPosData pos, IEnumerable<Item> items, int ownerAccId = -1) {
            world.SpawnBag(InventoryUtils.GetLootBag(bagType, boosted), pos, items, ownerAccId, LOOT_LIFETIME_MS);
        }

        // For items dropped by players
        public void SpawnDropBag(WorldPosData pos, Item item, int ownerAccId = -1) {
            var bagId = world.SpawnBag(InventoryUtils.GetDropBag(ownerAccId != -1), pos, [item], ownerAccId, DROP_LIFETIME_MS);
            world.EntityStats.Get(bagId).Set(StatType.Size, DROP_SIZE);
        }

        // The client needs to know it too, to choose where a dropped item goes
        public void SetContainerOwner(EntityId containerId, int ownerAccId) {
            world.EntityInventories.Get(containerId).OwnerAccIds.Add(ownerAccId);
            world.EntityStats.Get(containerId).Set(StatType.AccountId, ownerAccId);
        }

        private EntityId SpawnBag(ushort objectType, WorldPosData pos, IEnumerable<Item> items, int ownerAccId, int lifetimeMs) {
            var entity = new Entity(objectType);
            ref var bag = ref world.EnterWorld(ref entity);
            bag.Move(world, pos.X, pos.Y);

            var bagId = bag.Id;
            ref var inv = ref world.EntityInventories.Get(bagId);
            inv.SetItems(items);
            if (ownerAccId != -1)
                world.SetContainerOwner(bagId, ownerAccId);

            world.AddTimedAction(lifetimeMs, w => w.LeaveWorld(bagId));
            return bagId;
        }
    }
}
