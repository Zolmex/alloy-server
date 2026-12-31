using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Utilities.Collections;
using GameServer.Game.Chat;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Extensions;

// XP, levels, fame and healing
public static class ProgressExtensions {
    public const int LEVEL_CAP = 20;
    public const int XP_PER_FAME = 500;
    public const int XP_BOOST_LEVEL = 20; // Permanent boosts end here
    private const int XP_BOOST_MULT = 2;
    private const float XP_RADIUS_SQR = PlayerSightManager.SIGHT_RADIUS_SQR * 2;

    extension(World world) {
        // Smallest level difference first, then the closest one
        public EntityId FindQuest(ref EntityStats playerStats) {
            var level = playerStats.GetInt(StatType.Level);
            var ret = EntityId.Null;
            var minLevelDiff = int.MaxValue;
            var minDist = float.MaxValue;
            foreach (var id in world.QuestEnemies) {
                var levelDiff = Math.Abs(level - world.Entities.Get(id).Desc.Level);
                if (levelDiff > minLevelDiff)
                    continue;

                var dist = playerStats.DistSqr(ref world.EntityStats.Get(id));
                if (levelDiff == minLevelDiff && dist >= minDist)
                    continue;

                minLevelDiff = levelDiff;
                minDist = dist;
                ret = id;
            }

            return ret;
        }

        // Gives XP to everyone nearby, and counts the kill for their fame bonuses
        public void RewardKill(EntityId enemyId) {
            ref var stats = ref world.EntityStats.Get(enemyId);
            ref var enemy = ref world.Entities.Get(enemyId);
            if (enemy.Type != EntityType.Enemy || stats.Flags.IsSet((int)EntityFlags.Spawned))
                return;

            var desc = enemy.Desc;
            var baseXp = (int)(Math.Ceiling(desc.MaxHP / 10f) * desc.XpMult);
            var killerId = world.EntityCombat.Get(enemyId).LastHitterId;
            var levelUpAssists = 0;
            foreach (var user in world.Map.GetUsersWithin(stats.Pos, XP_RADIUS_SQR)) {
                if (world.Focuses.IsSpectating(user.GameInfo.PlayerId)) // Not really there
                    continue;

                var isKiller = user.GameInfo.PlayerId == killerId;
                user.CountKill(desc, enemyId, isKiller);
                if (baseXp > 0 && user.GainXp(baseXp, enemyId) && !isKiller)
                    levelUpAssists++;
            }

            if (levelUpAssists > 0 && world.Users.TryGetValue(killerId, out var killer) && killer.GameInfo.Char is { } chr)
                chr.CombatStats.LevelUpAssists += levelUpAssists;
        }

        public void Heal(EntityId playerId, int amount) {
            if (world.EntityConditions.Get(playerId).Has(ConditionEffectIndex.Sick))
                return;

            world.Restore(playerId, StatType.HP, StatType.MaxHP, amount, 0x00FF00);
        }

        public void RestoreMana(EntityId playerId, int amount) {
            if (world.EntityConditions.Get(playerId).Has(ConditionEffectIndex.Quiet))
                return;

            world.Restore(playerId, StatType.MP, StatType.MaxMP, amount, 0x335FFF);
        }

        private void Restore(EntityId id, StatType stat, StatType maxStat, int amount, int color) {
            ref var stats = ref world.EntityStats.Get(id);
            if (stats.Id == EntityId.Null)
                return;

            var current = stats.GetInt(stat);
            amount = Math.Min(amount, stats.GetInt(maxStat) - current);
            if (amount <= 0)
                return;

            stats.Set(stat, current + amount);
            world.Map.BroadcastNearby(stats.Pos, PlayerSightManager.SIGHT_RADIUS_SQR, user => {
                if (user.GameInfo.Options.AllyNotifs || user.GameInfo.PlayerId == id)
                    user.SendPacket(new Notification(id, "+" + amount, color));
            });
        }
    }

    extension(User user) {
        // A single kill can't give more than a fraction of what the next level needs.
        // These return true if the player levelled up
        public bool GainXp(int baseXp, EntityId enemyId) {
            var info = user.GameInfo;
            var goal = info.World.EntityStats.Get(info.PlayerId).GetInt(StatType.NextLevelXp);
            var isQuest = info.World.PlayerProgress.Get(info.PlayerId).QuestId == enemyId;
            return user.GainBoostedXp((int)Math.Min(baseXp, goal * (isQuest ? 0.5f : 0.1f)));
        }

        public bool GainBoostedXp(int xp) {
            var info = user.GameInfo;
            return user.GainXp(info.World.PlayerProgress.Get(info.PlayerId).XpBoostMs != 0 ? xp * XP_BOOST_MULT : xp);
        }

        public bool GainXp(int xp) {
            var info = user.GameInfo;
            ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
            ref var progress = ref info.World.PlayerProgress.Get(info.PlayerId);
            if (stats.Id == EntityId.Null || progress.Id == EntityId.Null || xp <= 0)
                return false;

            progress.FameXp += xp;
            var fame = progress.FameXp / XP_PER_FAME;
            if (fame > 0) {
                progress.FameXp -= fame * XP_PER_FAME;
                user.GainFame(ref stats, fame);
            }

            var experience = stats.GetInt(StatType.Experience) + xp;
            var level = stats.GetInt(StatType.Level);
            var goal = PlayerExtensions.GetNextLevelXPGoal(level);
            var levelledUp = false;
            while (experience >= goal && level < LEVEL_CAP) {
                levelledUp = true;
                experience -= goal;
                goal = PlayerExtensions.GetNextLevelXPGoal(++level);
            }

            stats.Set(StatType.Experience, experience, true);
            if (levelledUp)
                user.ReachLevel(ref stats, level);
            return levelledUp;
        }

        // Does nothing when the player's level is already higher
        public void BoostToLevel(int level) {
            var info = user.GameInfo;
            ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
            if (stats.Id != EntityId.Null && stats.GetInt(StatType.Level) < level)
                user.ReachLevel(ref stats, level);
        }

        private void ReachLevel(ref EntityStats stats, int level) {
            var info = user.GameInfo;
            if (info.World.SavesProgress) {
                var classStat = PlayerExtensions.GetClassStat(info.Account, info.Char.ObjectType);
                classStat.BestLevel = Math.Max(classStat.BestLevel, level);
            }

            user.IncreaseStats(ref stats, level - stats.GetInt(StatType.Level));
            stats.Set(StatType.Level, level);
            stats.Set(StatType.NextLevelXp, PlayerExtensions.GetNextLevelXPGoal(level), true);
            stats.Set(StatType.HP, stats.GetInt(StatType.MaxHP));
            stats.Set(StatType.MP, stats.GetInt(StatType.MaxMP));

            ref var progress = ref info.World.PlayerProgress.Get(info.PlayerId);
            if (level >= XP_BOOST_LEVEL && progress.XpBoostMs == Item.PERMANENT_BOOST) {
                progress.XpBoostMs = 0;
                user.SendInfo("Your XP boost has run out.");
            }

            if (level == LEVEL_CAP)
                ChatManager.WorldInfo(info.World, $"{info.Account.Name} has reached the maximum level!");
        }

        // A random amount for each level, up to what the class can have
        private void IncreaseStats(ref EntityStats stats, int levels) {
            var info = user.GameInfo;
            var classDesc = XmlLibrary.PlayerDescs[info.World.Entities.Get(info.PlayerId).ObjectType];
            foreach (var (stat, desc) in classDesc.Stats) {
                var increase = 0;
                for (var i = 0; i < levels; i++)
                    increase += Random.Shared.Next(desc.MinIncrease, desc.MaxIncrease + 1);

                increase = Math.Min(increase, desc.MaxValue - stats.GetBase(stat));
                if (increase > 0)
                    stats.Set(stat, stats.GetInt(stat) + increase);
            }

            info.World.UpdateStatBonuses(info.PlayerId); // Items that lower a stat can take more from it now
        }

        private void GainFame(ref EntityStats stats, int fame) {
            var info = user.GameInfo;
            var charFame = stats.GetInt(StatType.CharFame) + fame;
            stats.Set(StatType.CharFame, charFame, true);
            if (!info.World.SavesProgress)
                return;

            info.Account.Stats.BestCharFame = Math.Max(info.Account.Stats.BestCharFame, charFame);
            var classStat = PlayerExtensions.GetClassStat(info.Account, info.Char.ObjectType);
            if (charFame <= classStat.BestFame)
                return;

            var oldGoal = PlayerExtensions.GetNextClassQuestFame(classStat.BestFame);
            var newGoal = PlayerExtensions.GetNextClassQuestFame(charFame);
            classStat.BestFame = charFame;
            if (oldGoal == newGoal)
                return;

            stats.Set(StatType.NextClassQuestFame, newGoal, true);
            stats.Set(StatType.NumStars, PlayerExtensions.GetStars(info.Account.Stats.ClassStats));
            user.SendPacket(new Notification(info.PlayerId, "Class Quest Complete!", 0x00FF00));
        }
    }
}
