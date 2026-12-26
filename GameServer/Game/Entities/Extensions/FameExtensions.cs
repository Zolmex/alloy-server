using Common;
using Common.Database;
using Common.Database.Models;
using Common.Resources.Xml.Descriptors;
using Common.Utilities.Collections;
using GameServer.Game.Network;

namespace GameServer.Game.Entities.Extensions;

// What the characters did in their life, and the fame that they get for it when they die
public static class FameExtensions {
    private const int BONUS_LEVEL = 20; // Some bonuses need the character to be at least this level
    private const int EQUIPMENT_SLOTS = 4;
    private const double FIRST_BORN_MULT = 0.1;

    // World names
    private static readonly string[] _tunnelRatDungeons = [
        "PirateCave", "UndeadLair", "Abyss", "SnakePit", "SpiderDen", "SpriteWorld", "Tomb", "OceanTrench",
        "ForbiddenJungle", "Manor"
    ];

    private record BonusDesc(string Name, string Description, double Mult, Func<Character, int, bool> IsEarned, int Extra = 0);

    // Each one is calculated on top of the previous ones, so the order matters
    private static readonly BonusDesc[] _bonuses = [
        new("Ancestor", "First character of the account", 0.1, (chr, _) => chr.CharId == 0, 20),
        new("Pacifist", "Never shot a bullet which hit an enemy", 0.25, (chr, _) => chr.CombatStats.ShotsHit == 0),
        new("Thirsty", "Never drank a potion from inventory", 0.25, (chr, _) => chr.CombatStats.PotionsDrank == 0),
        new("Mundane", "Never used special ability (requires level 20)", 0.25,
            (chr, level) => level >= BONUS_LEVEL && chr.CombatStats.AbilitiesUsed == 0),
        new("Boots on the Ground", "Never teleported", 0.25, (chr, _) => chr.ExplorationStats.Teleports == 0),
        new("Tunnel Rat", "Completed every dungeon type", 0.1,
            (chr, _) => _tunnelRatDungeons.All(i => chr.DungeonStats.Completions.GetValueOrDefault(i) > 0)),
        new("Enemy of the Gods", "More than 10% of kills are gods (requires level 20)", 0.1,
            (chr, level) => level >= BONUS_LEVEL && GetGodKillRatio(chr) > 0.1),
        new("Slayer of the Gods", "More than 50% of kills are gods (requires level 20)", 0.1,
            (chr, level) => level >= BONUS_LEVEL && GetGodKillRatio(chr) > 0.5),
        new("Oryx Slayer", "Dealt Killing blow to Oryx", 0.1, (chr, _) => chr.KillStats.OryxKills > 0),
        new("Accurate", "Accuracy of better than 25% (requires level 20)", 0.1,
            (chr, level) => level >= BONUS_LEVEL && GetAccuracy(chr) > 0.25),
        new("Sharpshooter", "Accuracy of better than 50% (requires level 20)", 0.1,
            (chr, level) => level >= BONUS_LEVEL && GetAccuracy(chr) > 0.5),
        new("Sniper", "Accuracy of better than 75% (requires level 20)", 0.1,
            (chr, level) => level >= BONUS_LEVEL && GetAccuracy(chr) > 0.75),
        new("Explorer", "More than 1 million tiles uncovered", 0.05, (chr, _) => chr.ExplorationStats.TilesUncovered > 1_000_000),
        new("Cartographer", "More than 4 million tiles uncovered", 0.05, (chr, _) => chr.ExplorationStats.TilesUncovered > 4_000_000),
        new("Team Player", "More than 100 party member level ups", 0.1, (chr, _) => chr.CombatStats.LevelUpAssists > 100),
        new("Leader of Men", "More than 1000 party member level ups", 0.1, (chr, _) => chr.CombatStats.LevelUpAssists > 1000),
        new("Doer of Deeds", "More than 1000 quests completed", 0.05, (chr, _) => chr.ExplorationStats.QuestsCompleted > 1000),
        new("Friend of the Cubes", "Never killed a cube (requires level 20)", 0.05,
            (chr, level) => level >= BONUS_LEVEL && chr.KillStats.CubeKills == 0)
    ];

    extension(User user) {
        // Everyone nearby gets the assist, only the last one to hit the enemy gets the kill
        public void CountKill(ObjectDesc enemy, EntityId enemyId, bool isKiller) {
            var info = user.GameInfo;
            var chr = info.Char;
            if (chr == null)
                return;

            var kills = chr.KillStats;
            if (enemy.God)
                kills.GodAssists++;
            else
                kills.MonsterAssists++;

            if (info.World.PlayerProgress.Get(info.PlayerId).QuestId == enemyId)
                chr.ExplorationStats.QuestsCompleted++;

            if (!isKiller)
                return;

            if (enemy.God)
                kills.GodKills++;
            else
                kills.MonsterKills++;
            if (enemy.Cube)
                kills.CubeKills++;
            if (enemy.Oryx)
                kills.OryxKills++;
        }

        // Has to be called while the player is still in the world
        public List<FameBonus> GetFameBonuses(out bool firstBorn) {
            var info = user.GameInfo;
            var chr = info.Char;
            ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
            var level = stats.GetInt(StatType.Level);
            var fame = stats.GetInt(StatType.CharFame);

            var ret = new List<FameBonus>();
            foreach (var bonus in _bonuses)
                if (bonus.IsEarned(chr, level))
                    AddBonus(ret, ref fame, bonus.Name, bonus.Description, bonus.Mult, bonus.Extra);

            ref var inv = ref info.World.EntityInventories.Get(info.PlayerId);
            var equipmentBonus = 0;
            for (var i = 0; i < EQUIPMENT_SLOTS; i++)
                equipmentBonus += inv[i]?.FameBonus ?? 0;
            AddBonus(ret, ref fame, "Well Equipped", "Bonus for equipment", equipmentBonus / 100.0);

            var bestFame = info.Account.Stats.ClassStats.Select(i => i.BestFame).DefaultIfEmpty(-1).Max();
            firstBorn = fame > bestFame;
            if (firstBorn)
                AddBonus(ret, ref fame, "First Born", "Best fame of any of your previous incarnations", FIRST_BORN_MULT);
            return ret;
        }

        // Gives a dead character's fame to its account and guild. The account has to be saved after this
        public void GiveDeathFame(int fame) {
            var acc = user.GameInfo.Account;
            acc.Stats.CurrentFame += fame;
            acc.Stats.TotalFame += fame;
            acc.Stats.BestCharFame = Math.Max(acc.Stats.BestCharFame, fame);
            var classStat = PlayerExtensions.GetClassStat(acc, user.GameInfo.Char.ObjectType);
            classStat.BestFame = Math.Max(classStat.BestFame, fame);

            var guild = acc.GuildId == 0 ? null : DbClient.Guilds.FindById(acc.GuildId);
            if (guild == null)
                return;

            guild.CurrentFame += (uint)fame;
            guild.TotalFame += (uint)fame;
            DbClient.Guilds.Update(guild);
            acc.Stats.CurrentGuildFame += fame;
            acc.Stats.TotalGuildFame += fame;
        }
    }

    private static void AddBonus(List<FameBonus> bonuses, ref int fame, string name, string description, double mult, int extra = 0) {
        var bonus = (int)(fame * mult + extra);
        if (bonus <= 0)
            return;

        fame += bonus;
        bonuses.Add(new FameBonus { Name = name, Description = description, Fame = bonus });
    }

    // These are NaN when there's nothing to divide, which isn't higher than anything
    private static double GetGodKillRatio(Character chr) {
        return (double)chr.KillStats.GodKills / (chr.KillStats.GodKills + chr.KillStats.MonsterKills);
    }

    private static double GetAccuracy(Character chr) {
        return (double)chr.CombatStats.ShotsHit / chr.CombatStats.Shots;
    }
}
