using Common;
using Common.Network;
using Common.Structs;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Utilities;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.INVDROP)]
public record InvDrop : IIncomingPacket {
    public SlotObjectData Slot;

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing || Slot.ObjectId != user.GameInfo.PlayerId)
            return;

        var world = user.GameInfo.World;
        if (world.PlayerTrades.Get(user.GameInfo.PlayerId).IsTrading) {
            user.SendPacket(new InvResult(1));
            return;
        }

        ref var playerInv = ref world.EntityInventories.Get(user.GameInfo.PlayerId);
        var isPotionStack = Slot.SlotId is EntityInventory.HEALTH_POTION_SLOT or EntityInventory.MAGIC_POTION_SLOT;
        var item = isPotionStack ? playerInv.UnstackPotion(Slot.SlotId) : playerInv[Slot.SlotId];
        if (item == null) {
            user.SendPacket(new InvResult(1));
            return;
        }

        if (!isPotionStack)
            playerInv.SetItem(Slot.SlotId, null);

        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        var ownerAccId = item.Soulbound ? user.GameInfo.Account.Id : -1; // Nobody else may pick up a soulbound item
        world.SpawnBag(InventoryUtils.GetBagIdFromType(BagType.Pink), pos, [item], ownerAccId);
        user.SendPacket(new InvResult(0));
    }

    public void Read(ref SpanReader rdr) {
        Slot = SlotObjectData.Read(ref rdr);
    }
}
