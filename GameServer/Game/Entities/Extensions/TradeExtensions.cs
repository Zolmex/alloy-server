using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Chat.Commands;
using GameServer.Game.Entities.Components;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Entities.Extensions;

public static class TradeExtensions {
    private const int REQUEST_LIFETIME_MS = 20_000;
    private const int ACCEPT_COOLDOWN_MS = 3000; // After any change, so nobody accepts something they haven't seen

    extension(User user) {
        public void RequestTrade(string name) {
            var world = user.GameInfo.World;
            var partner = world.Users.Values.FirstOrDefault(i => i.GameInfo.Account.Name.EqualsIgnoreCase(name));
            if (partner == null || partner != user && partner.GameInfo.Account.IsHidden) {
                user.SendError($"{name} not found");
                return;
            }

            if (partner == user) {
                user.SendError("Can not trade with yourself");
                return;
            }

            if (!CanTrade(user) || !CanTrade(partner)) {
                user.SendError("Staff members can not trade");
                return;
            }

            ref var trade = ref world.PlayerTrades.Get(user.GameInfo.PlayerId);
            ref var partnerTrade = ref world.PlayerTrades.Get(partner.GameInfo.PlayerId);
            if (trade.Id == EntityId.Null || partnerTrade.Id == EntityId.Null)
                return;

            if (trade.IsTrading) {
                user.SendError("Already trading");
                return;
            }

            if (partnerTrade.IsTrading) {
                user.SendError($"{name} is already trading");
                return;
            }

            if (trade.RequestFrom == partner.GameInfo.PlayerId) { // Both want to trade
                StartTrade(user, ref trade, partner, ref partnerTrade);
                return;
            }

            if (partnerTrade.RequestFrom == user.GameInfo.PlayerId)
                return; // Requested already

            partnerTrade.RequestFrom = user.GameInfo.PlayerId;
            partnerTrade.RequestExpires = GameLogic.WorldTime.TotalElapsedMs + REQUEST_LIFETIME_MS;
            partner.SendPacket(new TradeRequested(user.GameInfo.Account.Name));
            user.SendInfo($"Trade request sent to {partner.GameInfo.Account.Name}");
        }

        // Accepts the last request received
        public void AcceptTradeRequest() {
            var world = user.GameInfo.World;
            var requesterId = world.PlayerTrades.Get(user.GameInfo.PlayerId).RequestFrom;
            if (requesterId != EntityId.Null && world.Users.TryGetValue(requesterId, out var requester))
                user.RequestTrade(requester.GameInfo.Account.Name);
            else
                user.SendError("No pending trades");
        }

        public void ChangeTrade(bool[] offer) {
            var world = user.GameInfo.World;
            ref var trade = ref world.PlayerTrades.Get(user.GameInfo.PlayerId);
            if (!trade.IsTrading || offer.Length != PlayerTrade.SLOT_COUNT)
                return;

            var triedSoulbound = false;
            ref var inv = ref world.EntityInventories.Get(user.GameInfo.PlayerId);
            for (var i = 0; i < offer.Length; i++) {
                if (!offer[i] || IsTradeable(ref inv, i))
                    continue;

                triedSoulbound |= inv[i] is { Soulbound: true };
                offer[i] = false;
            }

            ref var partnerTrade = ref world.PlayerTrades.Get(trade.PartnerId);
            trade.Offer = offer;
            trade.Accepted = false;
            partnerTrade.Accepted = false;
            trade.NextAccept = partnerTrade.NextAccept = GameLogic.WorldTime.TotalElapsedMs + ACCEPT_COOLDOWN_MS;

            if (world.Users.TryGetValue(trade.PartnerId, out var partner))
                partner.SendPacket(new TradeChanged(offer));
            if (triedSoulbound)
                user.SendError("Can not trade Soulbound items");
        }

        public void AcceptTrade(bool[] myOffer, bool[] partnerOffer) {
            var world = user.GameInfo.World;
            ref var trade = ref world.PlayerTrades.Get(user.GameInfo.PlayerId);
            if (!trade.IsTrading) {
                user.SendPacket(new TradeDone(TradeDone.CANCELED, "Trade canceled."));
                return;
            }

            if (!trade.Offer.SequenceEqual(myOffer)) { // The other player has to see it first
                user.ChangeTrade(myOffer);
                return;
            }

            ref var partnerTrade = ref world.PlayerTrades.Get(trade.PartnerId);
            if (trade.Accepted || !partnerTrade.Offer.SequenceEqual(partnerOffer))
                return;

            if (GameLogic.WorldTime.TotalElapsedMs < trade.NextAccept) {
                user.SendError("Too early to accept trade");
                return;
            }

            trade.Accepted = true;
            var partner = world.Users[trade.PartnerId];
            partner.SendPacket(new TradeAccepted(partnerTrade.Offer, trade.Offer));
            if (partnerTrade.Accepted)
                FinishTrade(user, partner);
        }

        public void CancelTrade() {
            var world = user.GameInfo.World;
            ref var trade = ref world.PlayerTrades.Get(user.GameInfo.PlayerId);
            if (trade.IsTrading && world.Users.TryGetValue(trade.PartnerId, out var partner))
                EndTrade(user, partner, TradeDone.CANCELED, "Trade canceled.");
        }
    }

    private static bool CanTrade(User user) {
        return user.GameInfo.Account.Rank < (int)CommandPermissionLevel.Creative;
    }

    private static bool IsTradeable(ref EntityInventory inv, int slot) {
        return slot >= EntityInventory.FIRST_BAG_SLOT && inv[slot] is { Soulbound: false };
    }

    private static void StartTrade(User user, ref PlayerTrade trade, User partner, ref PlayerTrade partnerTrade) {
        trade.Start(partnerTrade.Id);
        partnerTrade.Start(trade.Id);

        var myItems = GetTradeItems(user);
        var partnerItems = GetTradeItems(partner);
        user.SendPacket(new TradeStart(myItems, partner.GameInfo.Account.Name, partnerItems));
        partner.SendPacket(new TradeStart(partnerItems, user.GameInfo.Account.Name, myItems));
    }

    private static TradeItem[] GetTradeItems(User user) {
        ref var inv = ref user.GameInfo.World.EntityInventories.Get(user.GameInfo.PlayerId);
        var slotTypes = XmlLibrary.PlayerDescs[user.GameInfo.Char.ObjectType].SlotTypes;
        var ret = new TradeItem[PlayerTrade.SLOT_COUNT];
        for (var i = 0; i < ret.Length; i++) {
            var item = inv[i];
            ret[i] = new TradeItem {
                Item = item?.ObjectType ?? -1,
                SlotType = i < slotTypes.Length ? (ItemType)slotTypes[i] : default,
                Tradeable = IsTradeable(ref inv, i),
                Included = false,
                ItemData = item?.ExportString()
            };
        }

        return ret;
    }

    private static void FinishTrade(User user, User partner) {
        var world = user.GameInfo.World;
        var offer = world.PlayerTrades.Get(user.GameInfo.PlayerId).Offer;
        var partnerOffer = world.PlayerTrades.Get(partner.GameInfo.PlayerId).Offer;
        ref var inv = ref world.EntityInventories.Get(user.GameInfo.PlayerId);
        ref var partnerInv = ref world.EntityInventories.Get(partner.GameInfo.PlayerId);

        // Check everything before moving a single item
        if (!HasItems(ref inv, offer) || !HasItems(ref partnerInv, partnerOffer)) {
            EndTrade(user, partner, TradeDone.ERROR, "Trade failed, an item is missing.");
            return;
        }

        if (!HasSpace(ref inv, offer, partnerOffer) || !HasSpace(ref partnerInv, partnerOffer, offer)) {
            EndTrade(user, partner, TradeDone.ERROR, "Trade failed, not enough space in inventory.");
            return;
        }

        var items = TakeItems(ref inv, offer);
        var partnerItems = TakeItems(ref partnerInv, partnerOffer);
        foreach (var item in items)
            partnerInv.SetItem(partnerInv.GetFreeSlot(), item);
        foreach (var item in partnerItems)
            inv.SetItem(inv.GetFreeSlot(), item);

        EndTrade(user, partner, TradeDone.SUCCESSFUL, "Trade successful!");

        // Saving only one of them would duplicate or lose items if the server stopped now
        user.GameInfo.Save();
        partner.GameInfo.Save();
    }

    private static bool HasItems(ref EntityInventory inv, bool[] offer) {
        for (var i = 0; i < offer.Length; i++)
            if (offer[i] && !IsTradeable(ref inv, i))
                return false;
        return true;
    }

    private static bool HasSpace(ref EntityInventory inv, bool[] offer, bool[] receiving) {
        var free = offer.Count(i => i);
        for (var i = EntityInventory.FIRST_BAG_SLOT; i < PlayerTrade.SLOT_COUNT; i++)
            if (inv[i] == null)
                free++;
        return free >= receiving.Count(i => i);
    }

    private static List<Item> TakeItems(ref EntityInventory inv, bool[] offer) {
        var ret = new List<Item>();
        for (var i = 0; i < offer.Length; i++) {
            if (!offer[i])
                continue;

            ret.Add(inv[i]);
            inv.SetItem(i, null);
        }

        return ret;
    }

    private static void EndTrade(User user, User partner, int code, string description) {
        var world = user.GameInfo.World;
        world.PlayerTrades.Get(user.GameInfo.PlayerId).Reset();
        world.PlayerTrades.Get(partner.GameInfo.PlayerId).Reset();
        user.SendPacket(new TradeDone(code, description));
        partner.SendPacket(new TradeDone(code, description));
    }
}
