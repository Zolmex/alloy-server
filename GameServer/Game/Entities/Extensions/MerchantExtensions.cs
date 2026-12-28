using Common;
using Common.Database;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Network;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Extensions;

public static class MerchantExtensions {
    private const ushort MERCHANT = 0x01ca;
    private const float BUY_RADIUS_SQR = 3f * 3f;

    extension(World world) {
        // Merchants are placed in the store regions that have something to sell
        public void SpawnMerchants() {
            foreach (var (region, tiles) in world.Map.Regions) {
                if (!MerchantsLibrary.Merchants.TryGetValue(region.ToString(), out var desc))
                    continue;

                foreach (var tile in tiles) {
                    var entity = new Entity(MERCHANT);
                    ref var merchant = ref world.EnterWorld(ref entity);
                    merchant.Move(world, tile.X + 0.5f, tile.Y + 0.5f);
                    world.MerchantDatas.Get(merchant.Id).Init(desc);
                }
            }
        }
    }

    extension(User user) {
        // Returns the reason why it couldn't be bought, null if it was
        public string Buy(EntityId merchantId) {
            var info = user.GameInfo;
            ref var merchant = ref info.World.MerchantDatas.Get(merchantId);
            if (merchant.Id == EntityId.Null)
                return "Invalid merchant.";

            if (info.World.PlayerTrades.Get(info.PlayerId).IsTrading)
                return "Can't buy while trading.";

            ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
            if (stats.DistSqr(ref info.World.EntityStats.Get(merchantId)) > BUY_RADIUS_SQR)
                return "Too far away.";
            if (stats.GetInt(StatType.NumStars) < merchant.RankReq)
                return $"You need {merchant.RankReq} stars.";

            return merchant.Type switch {
                MerchantType.Items => user.BuyItem(ref merchant),
                MerchantType.VaultChest => user.BuyVaultChest(ref merchant),
                MerchantType.GuildUpgrade => user.BuyGuildUpgrade(ref merchant),
                _ => "Invalid merchant."
            };
        }

        private string BuyItem(ref MerchantData merchant) {
            if (merchant.Item == null || merchant.Stock <= 0)
                return "No stock";

            ref var inv = ref user.GameInfo.World.EntityInventories.Get(user.GameInfo.PlayerId);
            var slot = inv.GetFreeSlot();
            if (slot == -1)
                return "Not enough space in inventory.";
            if (!user.TryPay(merchant.Currency, merchant.Price))
                return $"Not enough {merchant.Currency}.";

            inv.SetItem(slot, new Item(merchant.Item.Root));
            merchant.TakeOne();
            return null;
        }

        private string BuyVaultChest(ref MerchantData merchant) {
            if (user.GameInfo.World is not Vault vault || !vault.IsOwner(user.GameInfo.Account))
                return "Not in your Vault.";
            if (!user.TryPay(merchant.Currency, merchant.Price))
                return $"Not enough {merchant.Currency}.";

            var chestId = merchant.Id;
            vault.MerchantDatas.Remove(chestId); // It only leaves the world later, don't sell it twice
            user.GameInfo.Account.VaultCount++;
            vault.OpenChest(chestId);
            user.GameInfo.Save();
            return null;
        }

        private string BuyGuildUpgrade(ref MerchantData merchant) {
            if (user.GameInfo.World is not GuildHall guildHall)
                return "Not in guild hall.";

            var acc = user.GameInfo.Account;
            if (acc.GuildId != guildHall.GuildId || acc.GuildRank < (int)GuildRank.Leader)
                return "Only leaders can upgrade the guild.";

            var guild = DbClient.Guilds.FindById(acc.GuildId);
            if (guild == null)
                return "Not in guild.";
            if (guild.Level >= GuildHall.MAX_LEVEL)
                return "Guild is already fully upgraded.";
            if (guild.CurrentFame < merchant.Price)
                return $"Not enough {merchant.Currency}.";

            guild.CurrentFame -= (uint)merchant.Price;
            guild.Level++;
            DbClient.Guilds.Update(guild);
            GameLogic.Enqueue(() => GuildHall.Reload(guild.Id)); // After the player receives the result
            return null;
        }

        private bool TryPay(CurrencyType currency, int price) {
            if (!user.GameInfo.World.SavesProgress) // What they buy isn't kept
                return true;

            var accStats = user.GameInfo.Account.Stats;
            ref var stats = ref user.GameInfo.World.EntityStats.Get(user.GameInfo.PlayerId);
            switch (currency) {
                case CurrencyType.Gold when accStats.CurrentCredits >= price:
                    accStats.CurrentCredits -= price;
                    stats.Set(StatType.Credits, accStats.CurrentCredits);
                    return true;
                case CurrencyType.Fame when accStats.CurrentFame >= price:
                    accStats.CurrentFame -= price;
                    stats.Set(StatType.Fame, accStats.CurrentFame);
                    return true;
                default:
                    return false;
            }
        }
    }
}
