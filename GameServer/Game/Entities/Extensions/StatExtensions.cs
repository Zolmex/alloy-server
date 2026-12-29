using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

// Player stats always include the bonus from equipment and boosts, which is also sent separately. Only the base value gets saved
public static class StatExtensions {
    // Stat ids used by item XMLs, they don't match StatType
    private static readonly (int XmlId, StatType Stat, StatType Bonus)[] _boostedStats = [
        (0, StatType.MaxHP, StatType.MaxHPBonus),
        (3, StatType.MaxMP, StatType.MaxMPBonus),
        (20, StatType.Attack, StatType.AttackBonus),
        (21, StatType.Defense, StatType.DefenseBonus),
        (22, StatType.Speed, StatType.SpeedBonus),
        (26, StatType.Vitality, StatType.VitalityBonus),
        (27, StatType.Wisdom, StatType.WisdomBonus),
        (28, StatType.Dexterity, StatType.DexterityBonus)
    ];

    public static int BoostedStatCount => _boostedStats.Length;

    public static bool TryGetStat(int xmlId, out StatType stat) {
        foreach (var boosted in _boostedStats)
            if (boosted.XmlId == xmlId) {
                stat = boosted.Stat;
                return true;
            }

        stat = StatType.None;
        return false;
    }

    // Returns the skin of the set, 0 if there isn't any
    private static ushort AddSetBonuses(ref EntityInventory inv, Span<int> bonuses) {
        ushort skin = 0;
        for (var slot = 0; slot < EntityInventory.FIRST_BAG_SLOT; slot++) {
            var item = inv[slot];
            if (item == null || !XmlLibrary.ItemSets.TryGetValue(item.ObjectType, out var sets))
                continue;

            foreach (var set in sets) {
                var pieces = CountPieces(ref inv, set, out var firstSlot);
                if (firstSlot != slot) // The set was already added by another piece
                    continue;

                foreach (var bonus in set.Bonuses) {
                    var index = pieces < bonus.Pieces ? -1 : Array.FindIndex(_boostedStats, i => i.XmlId == bonus.Stat);
                    if (index != -1)
                        bonuses[index] += bonus.Amount;
                }

                if (set.IsFull(pieces) && XmlLibrary.SkinDescs.ContainsKey(set.SkinType))
                    skin = set.SkinType;
            }
        }

        return skin;
    }

    private static int CountPieces(ref EntityInventory inv, EquipmentSetDesc set, out int firstSlot) {
        var count = 0;
        firstSlot = -1;
        for (var slot = 0; slot < EntityInventory.FIRST_BAG_SLOT; slot++) {
            var item = inv[slot];
            if (item == null || !set.HasPiece(slot, item.ObjectType))
                continue;

            count++;
            if (firstSlot == -1)
                firstSlot = slot;
        }

        return count;
    }

    extension(ref EntityStats stats) {
        public int GetBonus(StatType stat) {
            foreach (var boosted in _boostedStats)
                if (boosted.Stat == stat)
                    return stats.GetInt(boosted.Bonus);
            return 0;
        }

        public int GetBase(StatType stat) {
            return stats.GetInt(stat) - stats.GetBonus(stat);
        }
    }

    extension(World world) {
        // Boosts that don't stack do nothing while the stat has another one
        public void BoostStat(EntityId playerId, int xmlId, int amount, int durationMs, bool noStack = false) {
            if (noStack && world.HasStatBoost(playerId, xmlId))
                return;

            if (!world.AddStatBoost(playerId, xmlId, amount))
                return;

            world.AddTimedAction(durationMs, w => w.AddStatBoost(playerId, xmlId, -amount));
        }

        private bool HasStatBoost(EntityId playerId, int xmlId) {
            ref var progress = ref world.PlayerProgress.Get(playerId);
            var index = Array.FindIndex(_boostedStats, i => i.XmlId == xmlId);
            return progress.Id != EntityId.Null && index != -1 && progress.StatBoosts[index] != 0;
        }

        private bool AddStatBoost(EntityId playerId, int xmlId, int amount) {
            ref var progress = ref world.PlayerProgress.Get(playerId);
            var index = Array.FindIndex(_boostedStats, i => i.XmlId == xmlId);
            if (progress.Id == EntityId.Null || index == -1)
                return false;

            progress.StatBoosts[index] += amount;
            world.UpdateStatBonuses(playerId);
            return true;
        }

        public void UpdateStatBonuses(EntityId playerId) {
            ref var stats = ref world.EntityStats.Get(playerId);
            ref var inv = ref world.EntityInventories.Get(playerId);
            if (stats.Id == EntityId.Null || inv.Id == EntityId.Null)
                return;

            Span<int> setBonuses = stackalloc int[_boostedStats.Length];
            setBonuses.Clear();
            var setSkin = AddSetBonuses(ref inv, setBonuses);

            var boosts = world.PlayerProgress.Get(playerId).StatBoosts;
            for (var i = 0; i < _boostedStats.Length; i++) {
                var (xmlId, stat, bonusStat) = _boostedStats[i];
                var bonus = (boosts?[i] ?? 0) + setBonuses[i];
                for (var slot = 0; slot < EntityInventory.FIRST_BAG_SLOT; slot++) {
                    var item = inv[slot];
                    if (item?.ActivateOnEquips == null)
                        continue;

                    foreach (var boost in item.ActivateOnEquips)
                        if (boost.Stat == xmlId)
                            bonus += boost.Amount;
                }

                // Some items lower stats. The bonus is what's actually applied, so the base value is never lost
                var baseValue = stats.GetBase(stat);
                bonus = Math.Max(bonus, (stat == StatType.MaxHP ? 1 : 0) - baseValue);
                stats.Set(stat, baseValue + bonus);
                stats.Set(bonusStat, bonus, true);
            }

            stats.Set(StatType.HP, Math.Min(stats.GetInt(StatType.HP), stats.GetInt(StatType.MaxHP)));
            stats.Set(StatType.MP, Math.Min(stats.GetInt(StatType.MP), stats.GetInt(StatType.MaxMP)));

            ref var progress = ref world.PlayerProgress.Get(playerId);
            if (progress.Id != EntityId.Null && progress.SetSkin != setSkin) {
                progress.SetSkin = setSkin;
                world.UpdateSkin(playerId);
            }
        }

        // The one from a full set goes over what the player has chosen. It isn't saved with the character
        public void UpdateSkin(EntityId playerId) {
            if (!world.Users.TryGetValue(playerId, out var user))
                return;

            var chr = user.GameInfo.Char;
            var setSkin = world.PlayerProgress.Get(playerId).SetSkin;
            // The client ignores 0, the class itself is what brings the default skin back
            world.EntityStats.Get(playerId).Set(StatType.Skin, setSkin != 0 ? setSkin : chr.SkinType != 0 ? chr.SkinType : chr.ObjectType);
        }
    }
}
