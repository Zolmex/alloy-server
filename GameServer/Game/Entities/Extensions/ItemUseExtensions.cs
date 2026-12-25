using Common;
using Common.Projectiles.ProjectilePaths;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Extensions;

public static class ItemUseExtensions {
    private const int ABILITY_SLOT = 1;
    private const float CONTAINER_RADIUS_SQR = 3f * 3f;
    private const int PORTAL_LIFETIME_SECONDS = 30;
    private const int XP_STAT = 6; // Items can also give XP as if it was a stat
    private const string CHAR_SLOT = "char";
    private const string VAULT_SLOT = "vault";

    private static readonly ConditionEffectIndex[] _negativeEffects = [
        ConditionEffectIndex.Quiet, ConditionEffectIndex.Weak, ConditionEffectIndex.Slowed, ConditionEffectIndex.Sick,
        ConditionEffectIndex.Dazed, ConditionEffectIndex.Stunned, ConditionEffectIndex.Blind,
        ConditionEffectIndex.Hallucinating, ConditionEffectIndex.Drunk, ConditionEffectIndex.Confused,
        ConditionEffectIndex.Paralyzed, ConditionEffectIndex.Bleeding, ConditionEffectIndex.ArmorBroken,
        ConditionEffectIndex.Hexed, ConditionEffectIndex.Unstable, ConditionEffectIndex.Darkness,
        ConditionEffectIndex.Petrify, ConditionEffectIndex.Curse, ConditionEffectIndex.Silenced,
        ConditionEffectIndex.Exposed
    ];

    extension(User user) {
        // Returns false if the item couldn't be used, in which case nothing changes
        public bool UseItem(SlotObjectData slot, WorldPosData usePos) {
            var world = user.GameInfo.World;
            var player = new EntityView(world, user.GameInfo.PlayerId);
            if (player.Trade.IsTrading) // Offered items have to stay where they are
                return false;

            if (!(player.Stats.DistSqr(usePos.X, usePos.Y) <= PlayerSightManager.SIGHT_RADIUS_SQR)) // The position can be NaN
                return false;

            var fromPlayer = slot.ObjectId == player.Id;
            if (!fromPlayer && !CanUseContainer(ref player, slot.ObjectId, user.GameInfo.Account.Id))
                return false;

            ref var inv = ref world.EntityInventories.Get(slot.ObjectId);
            var isPotionStack = fromPlayer &&
                                slot.SlotId is EntityInventory.HEALTH_POTION_SLOT or EntityInventory.MAGIC_POTION_SLOT;
            var item = isPotionStack ? inv.UnstackPotion(slot.SlotId) : inv[slot.SlotId];
            if (item == null)
                return false;

            var unsupported = item.ActivateEffects.FirstOrDefault(ae => !IsSupported(ae));
            if (unsupported != null || item.ActivateEffects.Length == 0) {
                if (isPotionStack)
                    inv.StackPotion(item);
                if (unsupported != null)
                    user.SendError($"Activate Effect not supported: {unsupported.AEIndex}");
                return false;
            }

            // Items aren't wasted when nothing would change
            string error = null;
            if (!item.ActivateEffects.Any(ae => user.CanActivate(item, ae, out error))) {
                if (isPotionStack)
                    inv.StackPotion(item);
                user.SendError(error);
                return false;
            }

            if (item.Usable) {
                if (!fromPlayer || slot.SlotId != ABILITY_SLOT || !PayAbility(ref player, item))
                    return false;
            }
            else if (!isPotionStack) {
                if (!item.Consumable) // Equipment has no use by itself
                    return false;

                inv.SetItem(slot.SlotId, null);
            }

            var save = false;
            foreach (var ae in item.ActivateEffects) {
                if (ae.AEIndex == ActivateEffectIndex.Exchange)
                    world.EntityInventories.Get(slot.ObjectId).SetItem(slot.SlotId, new Item(XmlLibrary.Id2Item(ae.ObjectId).Root));
                else if (user.ActivatePermanent(item, ae))
                    save = true;
                else
                    Activate(ref player, item, ae, usePos);
            }

            if (save)
                user.GameInfo.Save();

            return true;
        }

        private bool CanActivate(Item item, ActivateEffectDesc ae, out string error) {
            var info = user.GameInfo;
            error = null;
            switch (ae.AEIndex) {
                case ActivateEffectIndex.UnlockSkin:
                    if (info.Account.OwnedSkins.Contains(ae.SkinType))
                        error = "You already own this skin.";
                    break;
                case ActivateEffectIndex.Backpack:
                    if (info.Char.HasBackpack)
                        error = "You already have a backpack.";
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
                        info.Char.TextureOne = item.Tex1;
                        stats.Set(StatType.Tex1, item.Tex1);
                    }

                    if (item.Root.HasElement("Tex2")) {
                        info.Char.TextureTwo = item.Tex2;
                        stats.Set(StatType.Tex2, item.Tex2);
                    }

                    break;
                case ActivateEffectIndex.UnlockSkin:
                    if (!info.Account.OwnedSkins.Contains(ae.SkinType))
                        info.Account.OwnedSkins.Add(ae.SkinType);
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
                case ActivateEffectIndex.IncrementStat:
                    if (ae.Stat == XP_STAT) {
                        user.GainXp(ae.Amount);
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
        if (now < progress.NextAbilityUse || mp < item.MpCost)
            return false;

        progress.NextAbilityUse = now + item.Cooldown;
        player.Stats.Set(StatType.MP, mp - item.MpCost);
        return true;
    }

    private static bool IsSupported(ActivateEffectDesc ae) {
        switch (ae.AEIndex) {
            case ActivateEffectIndex.Heal:
            case ActivateEffectIndex.HealNova:
            case ActivateEffectIndex.Magic:
            case ActivateEffectIndex.MagicNova:
            case ActivateEffectIndex.ConditionEffectSelf:
            case ActivateEffectIndex.ConditionEffectAura:
            case ActivateEffectIndex.Shoot:
            case ActivateEffectIndex.Dye:
            case ActivateEffectIndex.UnlockSkin:
            case ActivateEffectIndex.Backpack:
            case ActivateEffectIndex.LevelTwenty:
            case ActivateEffectIndex.ClearConditionEffectSelf:
            case ActivateEffectIndex.RemoveNegativeConditionsSelf:
                return true;
            case ActivateEffectIndex.IncrementStat:
                return ae.Stat == XP_STAT || StatExtensions.TryGetStat(ae.Stat, out _);
            case ActivateEffectIndex.StatBoostSelf:
            case ActivateEffectIndex.StatBoostAura:
                return StatExtensions.TryGetStat(ae.Stat, out _);
            case ActivateEffectIndex.Unlock:
                return ae.Slot is CHAR_SLOT or VAULT_SLOT;
            case ActivateEffectIndex.Exchange:
                return ae.ObjectId != null && XmlLibrary.Id2Item(ae.ObjectId) != null;
            case ActivateEffectIndex.Create:
            case ActivateEffectIndex.CreatePortal:
                if (string.IsNullOrWhiteSpace(ae.ObjectId))
                    return false;

                var desc = XmlLibrary.Id2Object(ae.ObjectId);
                return desc != null && Entity.ResolveType(desc.ObjectType) == EntityType.Portal;
            default:
                return false;
        }
    }

    private static void Activate(ref EntityView player, Item item, ActivateEffectDesc ae, WorldPosData usePos) {
        var world = player.World;
        var pos = player.Stats.Pos;
        var effect = ae.EffectDesc.Effect;
        switch (ae.AEIndex) {
            case ActivateEffectIndex.Heal:
                world.Heal(player.Id, ae.Amount);
                break;
            case ActivateEffectIndex.Magic:
                world.RestoreMana(player.Id, ae.Amount);
                break;
            case ActivateEffectIndex.HealNova:
                foreach (var id in world.Map.GetPlayersWithin(pos, ae.Range * ae.Range))
                    world.Heal(id, ae.Amount);
                ShowNova(ref player, 0xFFFFFF, ae.Range);
                break;
            case ActivateEffectIndex.MagicNova:
                foreach (var id in world.Map.GetPlayersWithin(pos, ae.Range * ae.Range))
                    world.RestoreMana(id, ae.Amount);
                ShowNova(ref player, 0x335FFF, ae.Range);
                break;
            case ActivateEffectIndex.ConditionEffectSelf:
                player.Conditions.Apply(effect, ae.DurationMS);
                ShowNova(ref player, GetEffectColor(ae), 1);
                break;
            case ActivateEffectIndex.ConditionEffectAura:
                foreach (var id in world.Map.GetPlayersWithin(pos, ae.Range * ae.Range))
                    world.EntityConditions.Get(id).Apply(effect, ae.DurationMS);
                ShowNova(ref player, GetEffectColor(ae), ae.Range);
                break;
            case ActivateEffectIndex.StatBoostSelf:
                world.BoostStat(player.Id, ae.Stat, ae.Amount, ae.DurationMS);
                break;
            case ActivateEffectIndex.StatBoostAura:
                foreach (var id in world.Map.GetPlayersWithin(pos, ae.Range * ae.Range))
                    world.BoostStat(id, ae.Stat, ae.Amount, ae.DurationMS);
                ShowNova(ref player, GetEffectColor(ae), ae.Range);
                break;
            case ActivateEffectIndex.ClearConditionEffectSelf:
                if (ae.ExistingEffect == ConditionEffectIndex.Nothing || player.Conditions.Has(ae.ExistingEffect))
                    player.Conditions.Remove(effect);
                break;
            case ActivateEffectIndex.RemoveNegativeConditionsSelf:
                foreach (var negativeEffect in _negativeEffects)
                    player.Conditions.Remove(negativeEffect);
                break;
            case ActivateEffectIndex.Shoot:
                ShootAbility(ref player, item, usePos);
                break;
            case ActivateEffectIndex.Create:
            case ActivateEffectIndex.CreatePortal:
                var desc = XmlLibrary.Id2Object(ae.ObjectId);
                var entity = new Entity(desc.ObjectType);
                ref var portal = ref world.EnterWorld(ref entity);
                var portalId = portal.Id;
                portal.Move(world, pos.X, pos.Y);

                var lifetime = desc.XML.GetValue("Timeout", PORTAL_LIFETIME_SECONDS);
                world.AddTimedAction(lifetime * 1000, w => w.LeaveWorld(portalId));
                break;
        }
    }

    private static int GetEffectColor(ActivateEffectDesc ae) {
        if (ae.Color != 0)
            return (int)ae.Color;
        return ae.EffectDesc.Effect == ConditionEffectIndex.Damaging ? 0xFF0000 : 0xFFFFFF;
    }

    private static void ShowNova(ref EntityView player, int color, float radius) {
        var id = player.Id;
        var pos = player.Stats.Pos;
        player.World.Map.BroadcastNearby(pos, PlayerSightManager.SIGHT_RADIUS_SQR, user => {
            if (user.GameInfo.Options.AllyParticles || user.GameInfo.PlayerId == id)
                user.SendPacket(new ShowEffect((byte)ShowEffectIndex.Nova, id, color, radius, pos, default));
        });
    }

    // The client doesn't report hits made by these projectiles, so they're checked on the server
    private static void ShootAbility(ref EntityView player, Item item, WorldPosData usePos) {
        if (item.Projectiles.Length == 0)
            return;

        var desc = item.Projectiles[0];
        var pos = player.Stats.Pos;
        var angle = player.Stats.GetAngleBetween(usePos.X, usePos.Y).Rad2Deg() -
                    item.ArcGap * (item.NumProjectiles - 1) / 2f;
        for (var i = 0; i < item.NumProjectiles; i++) {
            var damage = player.Combat.GetProjectileDamage(desc.MinDamage, desc.MaxDamage);
            var localId = player.World.SpawnProjectiles(pos, player.Id, angle, 0, damage, 1,
                ProjectilePathSegment.ParsePath(desc).ToPath(), desc.LifetimeMS, desc.MultiHit, desc.ArmorPiercing,
                desc.Effects.ToEffects(), ref GameLogic.WorldTime, true);

            var shot = new ServerPlayerShoot((byte)(localId - EntityProjectiles.MAX_PROJECTILES), player.Id,
                item.ObjectType, pos, angle, (short)damage);
            var ownerId = player.Id;
            player.World.Map.BroadcastNearby(pos, PlayerSightManager.SIGHT_RADIUS_SQR, user => {
                if (user.GameInfo.Options.AllyShots || user.GameInfo.PlayerId == ownerId)
                    user.SendPacket(shot);
            });
            angle += item.ArcGap;
        }
    }
}
