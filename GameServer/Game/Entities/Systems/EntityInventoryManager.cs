using GameServer.Game.Worlds.Logic;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Systems;

public readonly record struct SwapCommand(User User, SlotObjectData SlotA, SlotObjectData SlotB);

public class EntityInventoryManager(World world, int capacity) : ManagerBase<EntityInventory>(world, capacity) {

    private readonly ConcurrentQueue<SwapCommand> _swapCommands = [];
    
    public void EnqueueSwap(User user, SlotObjectData slotA, SlotObjectData slotB) {
        _swapCommands.Enqueue(new SwapCommand(user, slotA, slotB));
    }

    private void ExecuteSwap(ref SwapCommand cmd) {
        // The player may have left this world since the packet was received
        if (cmd.User.GameInfo.State != GameState.Playing || cmd.User.GameInfo.World != _world)
            return;

        var playerId = cmd.User.GameInfo.PlayerId;
        if (_world.PlayerTrades.Get(playerId).IsTrading) { // Offered items have to stay where they are
            cmd.User.SendPacket(new InvResult(1));
            return;
        }

        bool success;
        if (cmd.SlotA.ObjectId == cmd.SlotB.ObjectId) // Same inventory swap
        {
            if (cmd.SlotA.ObjectId == playerId) // Player inv swap
                success = DoPlayerInvSwap(ref cmd);
            else // Container inv swap
                success = DoContainerInvSwap(ref cmd);
        }
        else {
            success = DoPlayerContainerInvSwap(ref cmd);
        }

        cmd.User.SendPacket(new InvResult(success ? 0 : 1));
    }
    
    public bool DoPlayerInvSwap(ref SwapCommand cmd) {
        // inv swap validation rules for player inv swap:
        // two inventories can be a player inventory, if they are the same object id
        // slot ids must be different
        // if we are swapping to hotbar, item must be equippable in that slot

        if (cmd.SlotA.SlotId == cmd.SlotB.SlotId)
            return false;

        ref var playerInv = ref _world.EntityInventories.Get(cmd.SlotA.ObjectId);
        if (playerInv.Id == EntityId.Null)
            return false;

        if (cmd.SlotA.SlotId is EntityInventory.HEALTH_POTION_SLOT or EntityInventory.MAGIC_POTION_SLOT)
            return Unstack(ref playerInv, cmd.SlotA.SlotId, ref playerInv, cmd.SlotB.SlotId);
        
        if (cmd.SlotB.SlotId is EntityInventory.HEALTH_POTION_SLOT or EntityInventory.MAGIC_POTION_SLOT)
            return Stack(ref playerInv, ref playerInv, cmd.SlotA.SlotId);
        
        var item1 = playerInv[cmd.SlotA.SlotId];
        var item2 = playerInv[cmd.SlotB.SlotId];
        if (!playerInv.IsEquippable(item1, cmd.SlotB.SlotId) ||
            !playerInv.IsEquippable(item2, cmd.SlotA.SlotId))
            return false;

        SwapOrStack(ref playerInv, cmd.SlotA.SlotId, cmd.SlotB.SlotId);
        return true;
    }

    public bool DoPlayerContainerInvSwap(ref SwapCommand cmd) {
        // inv swap validation rules for player-container inv swap
        // one entity must be the player that sent the request
        // one entity must be a container
        // the player must be the owner of this container, or the container must be public
        // player must be within 3 tiles of the container
        // if we are swapping to hotbar, item must be equippable in that slot

        var playerId = cmd.User.GameInfo.PlayerId;
        var playerIsSlotA = cmd.SlotA.ObjectId == playerId;
        if (!playerIsSlotA && cmd.SlotB.ObjectId != playerId)
            return false;

        var containerId = playerIsSlotA ? cmd.SlotB.ObjectId : cmd.SlotA.ObjectId;
        ref var container = ref _world.Entities.Get(containerId);
        if (container.Id == EntityId.Null || container.Type != EntityType.Container)
            return false;

        if (_world.Focuses.IsSpectating(playerId)) // Not really there
            return false;

        ref var playerInv = ref _world.EntityInventories.Get(playerId);
        ref var containerInv = ref _world.EntityInventories.Get(containerId);
        if (playerInv.Id == EntityId.Null || containerInv.Id == EntityId.Null)
            return false;

        if (!containerInv.OwnedBy(cmd.User.GameInfo.Account.Id))
            return false;

        ref var playerStats = ref _world.EntityStats.Get(playerId);
        ref var containerStats = ref _world.EntityStats.Get(containerId);
        if (playerStats.DistSqr(ref containerStats) > 3f * 3f)
            return false;

        var playerSlot = playerIsSlotA ? cmd.SlotA.SlotId : cmd.SlotB.SlotId;
        var containerSlot = playerIsSlotA ? cmd.SlotB.SlotId : cmd.SlotA.SlotId;
        var takeOnly = container.Desc.Class == "OneWayContainer"; // Gift chests can't be used as storage

        if (playerSlot is EntityInventory.HEALTH_POTION_SLOT or EntityInventory.MAGIC_POTION_SLOT) {
            if (playerIsSlotA)
                return !takeOnly && Unstack(ref playerInv, playerSlot, ref containerInv, containerSlot);

            if (!Stack(ref playerInv, ref containerInv, containerSlot))
                return false;

            RemoveEmptyBag(ref containerInv);
            return true;
        }

        var playerItem = playerInv[playerSlot];
        var containerItem = containerInv[containerSlot];
        var stacks = playerIsSlotA
            ? playerItem?.CanStackOn(containerItem) == true
            : containerItem?.CanStackOn(playerItem) == true;
        if (takeOnly && playerItem != null && (playerIsSlotA || !stacks)) // Nothing is left in the chest when taking doses out of it
            return false;

        // Soulbound items can't be handed over to other players through a public container
        if (playerItem is { Soulbound: true } && containerInv.OwnerAccIds.Count == 0)
            return false;

        if (!playerInv.IsEquippable(containerItem, playerSlot) ||
            !containerInv.IsEquippable(playerItem, containerSlot))
            return false;

        if (!stacks) {
            playerInv.SetItem(playerSlot, containerItem);
            containerInv.SetItem(containerSlot, playerItem);
        }
        else if (playerIsSlotA)
            EntityInventory.MoveDoses(ref playerInv, playerSlot, ref containerInv, containerSlot);
        else
            EntityInventory.MoveDoses(ref containerInv, containerSlot, ref playerInv, playerSlot);

        RemoveEmptyBag(ref containerInv);
        return true;
    }

    // Player can only perform a swap in a container if the container is public or owned by the player
    public bool DoContainerInvSwap(ref SwapCommand cmd) {
        ref var container = ref _world.Entities.Get(cmd.SlotA.ObjectId);
        if (container.Id == EntityId.Null || container.Type != EntityType.Container)
            return false;

        ref var containerInv = ref _world.EntityInventories.Get(cmd.SlotA.ObjectId);
        if (containerInv.Id == EntityId.Null)
            return false;

        if (!containerInv.OwnedBy(cmd.User.GameInfo.Account.Id))
            return false;

        ref var plrStats = ref _world.EntityStats.Get(cmd.User.GameInfo.PlayerId);
        ref var containerStats = ref _world.EntityStats.Get(containerInv.Id);
        if (plrStats.DistSqr(ref containerStats) > 3f * 3f)
            return false;

        if (!containerInv.IsEquippable(containerInv[cmd.SlotA.SlotId], cmd.SlotB.SlotId) ||
            !containerInv.IsEquippable(containerInv[cmd.SlotB.SlotId], cmd.SlotA.SlotId))
            return false;

        SwapOrStack(ref containerInv, cmd.SlotA.SlotId, cmd.SlotB.SlotId);
        return true;
    }

    private static void SwapOrStack(ref EntityInventory inv, int fromSlot, int toSlot) {
        if (inv[fromSlot]?.CanStackOn(inv[toSlot]) == true)
            EntityInventory.MoveDoses(ref inv, fromSlot, ref inv, toSlot);
        else
            inv.SwapSlots(fromSlot, toSlot);
    }

    private static bool Unstack(ref EntityInventory playerInv, int potionSlot, ref EntityInventory toInv, int toSlot) {
        if (!toInv.IsValidSlot(toSlot) || toInv[toSlot] != null) // Potions can only be taken out to an empty slot
            return false;

        var item = playerInv.UnstackPotion(potionSlot);
        if (item == null)
            return false;

        if (!toInv.IsEquippable(item, toSlot)) {
            playerInv.StackPotion(item);
            return false;
        }

        toInv.SetItem(toSlot, item);
        return true;
    }

    private static bool Stack(ref EntityInventory playerInv, ref EntityInventory fromInv, int fromSlot) {
        if (!playerInv.StackPotion(fromInv[fromSlot]))
            return false;

        fromInv.SetItem(fromSlot, null);
        return true;
    }

    // For items that were used from inside of a container
    public void RemoveEmptyBag(EntityId containerId) {
        ref var inv = ref _world.EntityInventories.Get(containerId);
        if (inv.Id != EntityId.Null) // It can be gone already
            RemoveEmptyBag(ref inv);
    }

    // Only bags disappear when there's nothing left inside, chests are containers too
    private void RemoveEmptyBag(ref EntityInventory inv) {
        if (!inv.IsEmpty())
            return;

        ref var container = ref _world.Entities.Get(inv.Id);
        if (container.Desc.XML.HasElement("Loot"))
            _world.LeaveWorld(inv.Id);
        else if (_world is Vault vault)
            vault.OnChestEmptied(inv.Id);
    }
    
    public override void Tick(ref RealmTime time) {
        while (_swapCommands.TryDequeue(out var command)) {
            ExecuteSwap(ref command);
        }
        
        foreach (ref var inv in this) {
            inv.Tick(ref time);
        }
    }
}
