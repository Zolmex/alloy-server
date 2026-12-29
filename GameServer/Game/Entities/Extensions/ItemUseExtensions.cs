using Common;
using Common.Database;
using Common.Resources.Config;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Extensions;

public static class ItemUseExtensions {
    private const float CONTAINER_RADIUS_SQR = 3f * 3f;
    private const byte END_USE = 2; // The key of the ability was released. Anything else is a normal use
    private const int XP_STAT = 6; // Items can also give XP as if it was a stat
    private const string CHAR_SLOT = "char";
    private const string VAULT_SLOT = "vault";

    extension(User user) {
        // Returns false if the item couldn't be used, in which case nothing changes
        public bool UseItem(SlotObjectData slot, WorldPosData usePos, byte useType) {
            var world = user.GameInfo.World;
            var player = new EntityView(world, user.GameInfo.PlayerId);
            if (player.Trade.IsTrading) // Offered items have to stay where they are
                return false;

            if (!(player.Stats.DistSqr(usePos.X, usePos.Y) <= PlayerSightManager.SIGHT_RADIUS_SQR)) // The position can be NaN
                return false;

            var fromPlayer = slot.ObjectId == player.Id;
            if (useType == END_USE)
                return fromPlayer && slot.SlotId == EntityInventory.ABILITY_SLOT && EndAbility(ref player, usePos);

            if (!fromPlayer && !CanUseContainer(ref player, slot.ObjectId, user.GameInfo.Account.Id))
                return false;

            ref var inv = ref world.EntityInventories.Get(slot.ObjectId);
            var isPotionStack = fromPlayer &&
                                slot.SlotId is EntityInventory.HEALTH_POTION_SLOT or EntityInventory.MAGIC_POTION_SLOT;
            var item = isPotionStack ? inv.UnstackPotion(slot.SlotId) : inv[slot.SlotId];
            if (item == null)
                return false;

            var unsupported = item.ActivateEffects.FirstOrDefault(ae => !IsSupported(ae));
            if (unsupported != null || item.ActivateEffects.Length == 0 && !item.IsBoost) {
                if (isPotionStack)
                    inv.StackPotion(item);
                if (unsupported != null)
                    user.SendError($"Activate Effect not supported: {unsupported.AEIndex}");
                return false;
            }

            // Items aren't wasted when nothing would change
            if (!AbilityActivator.CanUseAt(ref player, item, usePos, out var error) ||
                !(item.IsBoost ? user.CanBoost(item, out error) : item.ActivateEffects.Any(ae => user.CanActivate(item, ae, out error)))) {
                if (isPotionStack)
                    inv.StackPotion(item);
                user.SendError(error);
                return false;
            }

            if (item.Usable) {
                if (!fromPlayer || slot.SlotId != EntityInventory.ABILITY_SLOT || !PayAbility(ref player, item))
                    return false;
            }
            else if (!isPotionStack) {
                if (!item.TypeOfConsumable) // Equipment has no use by itself
                    return false;

                if (item.Consumable && !item.ActivateEffects.Any(ae => ae.RetainItem)) // The rest can be used as many times as wanted
                    ConsumeDose(ref inv, slot.SlotId, item);
            }

            if (item.Usable)
                user.GameInfo.Char.CombatStats.AbilitiesUsed++;
            else if (isPotionStack || item.ActivateEffects.Any(ae => ae.AEIndex is ActivateEffectIndex.Heal
                         or ActivateEffectIndex.HealNova or ActivateEffectIndex.Magic or ActivateEffectIndex.MagicNova))
                user.GameInfo.Char.CombatStats.PotionsDrank++;

            var save = item.IsBoost;
            if (item.IsBoost)
                user.ApplyBoosts(item);

            foreach (var ae in item.ActivateEffects) {
                if (ae.AEIndex == ActivateEffectIndex.Exchange)
                    world.EntityInventories.Get(slot.ObjectId).SetItem(slot.SlotId, new Item(XmlLibrary.Id2Item(ae.CreatedObjectId).Root));
                else if (ae.AEIndex == ActivateEffectIndex.MysteryDyes)
                    user.OpenMysteryItem(item, slot);
                else if (user.ActivatePermanent(item, ae))
                    save = true;
                else
                    AbilityActivator.Activate(ref player, item, ae, usePos);
            }

            if (item.Usable)
                ItemProcs.ActivateAbilityProcs(ref player, usePos);

            if (save)
                user.GameInfo.Save();

            if (!fromPlayer)
                GameLogic.Enqueue(() => world.EntityInventories.RemoveEmptyBag(slot.ObjectId)); // Can add and remove entities

            return true;
        }

        // The reward takes the place of the item
        private void OpenMysteryItem(Item item, SlotObjectData slot) {
            var reward = new Item(XmlLibrary.Id2Item(MysteryItemsConfig.Config.GetTable(item.ObjectId).Pick()).Root);
            user.GameInfo.World.EntityInventories.Get(slot.ObjectId).SetItem(slot.SlotId, reward);
            user.SendInfo($"You found {reward.DisplayName}!");
        }

        // Boosts that last for some time can be stacked, but not together with the one that lasts until level 20
        private bool CanBoost(Item item, out string error) {
            var info = user.GameInfo;
            error = null;
            if (!item.XpBoost)
                return true;

            var permanent = item.BoostDurationMs == Item.PERMANENT_BOOST;
            var current = info.World.PlayerProgress.Get(info.PlayerId).XpBoostMs;
            if (current == Item.PERMANENT_BOOST || permanent && current != 0)
                error = "You already have an XP boost.";
            else if (permanent && info.World.EntityStats.Get(info.PlayerId).GetInt(StatType.Level) >=
                     ProgressExtensions.XP_BOOST_LEVEL)
                error = $"This only works before level {ProgressExtensions.XP_BOOST_LEVEL}.";
            return error == null;
        }

        private void ApplyBoosts(Item item) {
            ref var progress = ref user.GameInfo.World.PlayerProgress.Get(user.GameInfo.PlayerId);
            if (item.XpBoost)
                user.ApplyBoost(ref progress.XpBoostMs, item, "XP");
            if (item.LDBoosted)
                user.ApplyBoost(ref progress.LootDropBoostMs, item, "loot drop");
            if (item.LTBoosted)
                user.ApplyBoost(ref progress.LootTierBoostMs, item, "loot tier");
        }

        private void ApplyBoost(ref int timeLeft, Item item, string name) {
            if (item.BoostDurationMs == Item.PERMANENT_BOOST) {
                timeLeft = Item.PERMANENT_BOOST;
                user.SendInfo($"Your {name} boost will last until level {ProgressExtensions.XP_BOOST_LEVEL}.");
                return;
            }

            timeLeft += item.BoostDurationMs;
            user.SendInfo($"Your {name} boost will last for {Math.Ceiling(timeLeft / 60_000f)} minutes.");
        }

        private bool CanActivate(Item item, ActivateEffectDesc ae, out string error) {
            var info = user.GameInfo;
            error = null;
            switch (ae.AEIndex) {
                case ActivateEffectIndex.UnlockSkin or ActivateEffectIndex.Unlock or ActivateEffectIndex.Fame when !info.World.SavesProgress:
                    error = "This can't be used in test maps."; // It's for the whole account
                    break;
                case ActivateEffectIndex.UnlockSkin:
                    if (info.Account.OwnedSkins.Contains(ae.SkinType))
                        error = "You already own this skin.";
                    break;
                case ActivateEffectIndex.Backpack:
                    if (info.Char.HasBackpack)
                        error = "You already have a backpack.";
                    break;
                case ActivateEffectIndex.MysteryDyes:
                    if (MysteryItemsConfig.Config.GetTable(item.ObjectId) == null)
                        error = $"{item.DisplayName} can't be opened yet.";
                    break;
                case ActivateEffectIndex.IncrementStat:
                    if (ae.Stat != XP_STAT && user.GetStatIncrease(ae) <= 0)
                        error = $"{item.DisplayName} can't increase your stats any further.";
                    break;
            }

            return error == null;
        }

        // How much of the item's amount fits in the class' limit
        private int GetStatIncrease(ActivateEffectDesc ae) {
            var info = user.GameInfo;
            if (!StatExtensions.TryGetStat(ae.Stat, out var stat))
                return 0;

            var max = XmlLibrary.PlayerDescs[info.Char.ObjectType].Stats[stat].MaxValue;
            return Math.Min(ae.Amount, max - info.World.EntityStats.Get(info.PlayerId).GetBase(stat));
        }

        // Effects that are saved with the character or its account. Returns false for any other effect
        private bool ActivatePermanent(Item item, ActivateEffectDesc ae) {
            var info = user.GameInfo;
            ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
            switch (ae.AEIndex) {
                case ActivateEffectIndex.Dye:
                    if (item.Root.HasElement("Tex1")) {
                        info.Char.TextureOne = item.Texture1;
                        stats.Set(StatType.Tex1, item.Texture1);
                    }

                    if (item.Root.HasElement("Tex2")) {
                        info.Char.TextureTwo = item.Texture2;
                        stats.Set(StatType.Tex2, item.Texture2);
                    }

                    break;
                case ActivateEffectIndex.UnlockSkin:
                    if (!info.Account.OwnedSkins.Contains(ae.SkinType))
                        info.Account.OwnedSkins.Add(ae.SkinType);
                    _ = DbClient.SaveAccountAsync(info.Account); // The client asks the AccountServer for them
                    user.SendInfo("Skin unlocked.");
                    break;
                case ActivateEffectIndex.Backpack:
                    info.Char.HasBackpack = true;
                    stats.Set(StatType.HasBackpack, 1);
                    break;
                case ActivateEffectIndex.Unlock:
                    if (ae.Slot == CHAR_SLOT) {
                        info.Account.MaxChars++;
                        user.SendInfo("Character slot unlocked.");
                    }
                    else {
                        info.Account.VaultCount++;
                        user.SendInfo("Vault chest unlocked. It will be there the next time your vault opens.");
                    }

                    break;
                case ActivateEffectIndex.LevelTwenty:
                    user.BoostToLevel(20);
                    break;
                case ActivateEffectIndex.Fame:
                    info.Account.Stats.CurrentFame += ae.Amount;
                    info.Account.Stats.TotalFame += ae.Amount;
                    stats.Set(StatType.Fame, info.Account.Stats.CurrentFame);
                    break;
                case ActivateEffectIndex.PermaPet: // TODO: Pets have to be spawned again when entering a world
                    info.Char.PetType = XmlLibrary.Id2Object(ae.CreatedObjectId).ObjectType;
                    info.World.AbilityObjects.AddPet(info.PlayerId, info.Char.PetType);
                    break;
                case ActivateEffectIndex.IncrementStat:
                    if (ae.Stat == XP_STAT) {
                        user.GainBoostedXp(ae.Amount);
                        break;
                    }

                    var increase = user.GetStatIncrease(ae);
                    if (increase > 0 && StatExtensions.TryGetStat(ae.Stat, out var stat))
                        stats.Set(stat, stats.GetInt(stat) + increase);
                    break;
                default:
                    return false;
            }

            return true;
        }
    }

    private static void ConsumeDose(ref EntityInventory inv, int slot, Item item) {
        if (item.IsStackable && item.Doses > 1) {
            item.Doses--;
            inv.UpdateSlot(slot);
            return;
        }

        // Without a limit of doses, there's another item for when it has one less
        var successor = item.IsStackable || item.SuccessorId == null ? null : XmlLibrary.Id2Item(item.SuccessorId);
        inv.SetItem(slot, successor == null ? null : new Item(successor.Root));
    }

    private static bool CanUseContainer(ref EntityView player, EntityId containerId, int accId) {
        ref var container = ref player.World.Entities.Get(containerId);
        if (container.Id == EntityId.Null || container.Type != EntityType.Container)
            return false;

        return player.World.EntityInventories.Get(containerId).OwnedBy(accId) &&
               player.Stats.DistSqr(ref player.World.EntityStats.Get(containerId)) <= CONTAINER_RADIUS_SQR;
    }

    private static bool PayAbility(ref EntityView player, Item item) {
        ref var conditions = ref player.Conditions;
        if (conditions.Has(ConditionEffectIndex.Silenced) || conditions.Has(ConditionEffectIndex.Stasis))
            return false;

        ref var progress = ref player.World.PlayerProgress.Get(player.Id);
        var now = GameLogic.WorldTime.TotalElapsedMs;
        var mp = player.Stats.GetInt(StatType.MP);
        var cost = item.MpCost;
        if (now < progress.NextAbilityUse || mp < cost)
            return false;

        progress.NextAbilityUse = now + (long)(item.Cooldown * 1000);
        player.Stats.Set(StatType.MP, mp - cost);
        return true;
    }

    // Stops what the item was doing while the key was held, and shoots if there's enough MP left. The cooldown isn't checked
    // because it only affects the start, which is needed to get here
    private static bool EndAbility(ref EntityView player, WorldPosData usePos) {
        ref var progress = ref player.PlayerProgress;
        var item = player.Inventory[EntityInventory.ABILITY_SLOT];
        if (item == null || progress.ChannelItem != item)
            return false;

        progress.StopChannel();

        ref var conditions = ref player.Conditions;
        var mp = player.Stats.GetInt(StatType.MP);
        if (mp < item.MpEndCost || conditions.Has(ConditionEffectIndex.Silenced) ||
            conditions.Has(ConditionEffectIndex.Stasis))
            return true;

        player.Stats.Set(StatType.MP, mp - item.MpEndCost);
        AbilityHelpers.ShootTowards(ref player, item, usePos);
        return true;
    }

    private static bool IsSupported(ActivateEffectDesc ae) {
        switch (ae.AEIndex) {
            case ActivateEffectIndex.Dye:
            case ActivateEffectIndex.UnlockSkin:
            case ActivateEffectIndex.Backpack:
            case ActivateEffectIndex.LevelTwenty:
            case ActivateEffectIndex.Fame:
            case ActivateEffectIndex.MysteryDyes:
                return true;
            case ActivateEffectIndex.IncrementStat:
                return ae.Stat == XP_STAT || StatExtensions.TryGetStat(ae.Stat, out _);
            case ActivateEffectIndex.Unlock:
                return ae.Slot is CHAR_SLOT or VAULT_SLOT;
            case ActivateEffectIndex.Exchange:
                return ae.CreatedObjectId != null && XmlLibrary.Id2Item(ae.CreatedObjectId) != null;
            case ActivateEffectIndex.PermaPet:
                return AbilityActivator.IsSummonable(ae);
            default:
                return AbilityActivator.IsSupported(ae);
        }
    }
}
