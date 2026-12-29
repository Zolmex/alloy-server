using Common;
using Common.Database.Models;
using Common.Resources.Config;
using Common.Resources.World;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Chat.Commands;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Extensions;

public static class PlayerExtensions {
    extension(ref Entity player) {
        public void InitPlayer(User user, World world, Account acc, Character chr) {
            ref var stats = ref world.EntityStats.Get(player.Id);
            ref var inv = ref world.EntityInventories.Get(player.Id);
            Entity.InitPlayerStats(ref stats, acc, chr);
            Entity.InitPlayerInventory(ref inv, acc, chr);
            if (acc.IsHidden)
                world.EntityConditions.Get(player.Id).Apply(ConditionEffectIndex.Invincible, EntityConditions.PERMANENT);

            ref var progress = ref world.PlayerProgress.Get(player.Id);
            progress.XpBoostMs = chr.XpBoostMs;
            progress.LootDropBoostMs = chr.LootDropBoostMs;
            progress.LootTierBoostMs = chr.LootTierBoostMs;
        }

        private static void InitPlayerStats(ref EntityStats stats, Account acc, Character chr) {
            stats.Set(StatType.Name, acc.Name);
            stats.Set(StatType.AccountId, acc.Id);
            stats.Set(StatType.Fame, acc.Stats.CurrentFame);
            stats.Set(StatType.Credits, acc.Stats.CurrentCredits);
            stats.Set(StatType.GuildName, acc.GuildName);
            stats.Set(StatType.GuildRank, acc.GuildRank);
            stats.Set(StatType.PartyId, PartyManager.GetPartyId(acc.Id));
            stats.Set(StatType.NumStars, GetStars(acc.Stats.ClassStats));
            stats.Set(StatType.AccRank, acc.Rank);
            if (acc.GlowColor != 0)
                stats.Set(StatType.Glow, acc.GlowColor);
            if (acc.Size != 0)
                stats.Set(StatType.Size, acc.Size);
            Entity.LoadCharacterStats(ref stats, acc, chr);
        }

        private static void LoadCharacterStats(ref EntityStats entityStats, Account acc, Character chr) {
            entityStats.Set(StatType.Level, chr.Level);
            entityStats.Set(StatType.CharFame, chr.CurrentFame, true);
            entityStats.Set(StatType.Experience, chr.XpPoints, true);
            var classStat = GetClassStat(acc, chr.ObjectType);
            entityStats.Set(StatType.NextClassQuestFame, GetNextClassQuestFame(Math.Max(classStat.BestFame, chr.CurrentFame)), true);
            entityStats.Set(StatType.NextLevelXp, GetNextLevelXPGoal(chr.Level), true);
            entityStats.Set(StatType.Skin, chr.SkinType);
            entityStats.Set(StatType.Tex1, chr.TextureOne);
            entityStats.Set(StatType.Tex2, chr.TextureTwo);
            entityStats.Set(StatType.HasBackpack, chr.HasBackpack ? 1 : 0);
            
            if (chr.Stats != null) {
                entityStats.Set(StatType.MaxHP, chr.Stats.MaxHp);
                entityStats.Set(StatType.HP, chr.Stats.Hp);
                entityStats.Set(StatType.MaxMP, chr.Stats.MaxMp);
                entityStats.Set(StatType.MP, chr.Stats.Mp);
                entityStats.Set(StatType.Attack, chr.Stats.Attack);
                entityStats.Set(StatType.Defense, chr.Stats.Defense);
                entityStats.Set(StatType.Speed, chr.Stats.Speed);
                entityStats.Set(StatType.Dexterity, chr.Stats.Dexterity);
                entityStats.Set(StatType.Vitality, chr.Stats.Vitality);
                entityStats.Set(StatType.Wisdom, chr.Stats.Wisdom);
            }
        }

        private static void InitPlayerInventory(ref EntityInventory inv, Account acc, Character chr) {
            inv.Load(chr.ItemTypes, chr.ItemDatas);
            inv.SetPotions(chr.HealthPotions, chr.MagicPotions);
        }

        public void SaveCharacter(World world, Character chr) {
            ref var stats = ref world.EntityStats.Get(player.Id);
            if (stats.Id == EntityId.Null)
                return;

            chr.Level = stats.GetInt(StatType.Level);
            chr.CurrentFame = stats.GetInt(StatType.CharFame);
            chr.XpPoints = stats.GetInt(StatType.Experience);
            chr.Stats ??= new CharacterStats();
            chr.Stats.MaxHp = stats.GetBase(StatType.MaxHP);
            chr.Stats.Hp = Math.Max(1, stats.GetInt(StatType.HP));
            chr.Stats.MaxMp = stats.GetBase(StatType.MaxMP);
            chr.Stats.Mp = stats.GetInt(StatType.MP);
            chr.Stats.Attack = stats.GetBase(StatType.Attack);
            chr.Stats.Defense = stats.GetBase(StatType.Defense);
            chr.Stats.Speed = stats.GetBase(StatType.Speed);
            chr.Stats.Dexterity = stats.GetBase(StatType.Dexterity);
            chr.Stats.Vitality = stats.GetBase(StatType.Vitality);
            chr.Stats.Wisdom = stats.GetBase(StatType.Wisdom);

            ref var progress = ref world.PlayerProgress.Get(player.Id);
            if (progress.Id != EntityId.Null) {
                chr.XpBoostMs = progress.XpBoostMs;
                chr.LootDropBoostMs = progress.LootDropBoostMs;
                chr.LootTierBoostMs = progress.LootTierBoostMs;
            }

            ref var inv = ref world.EntityInventories.Get(player.Id);
            if (inv.Id != EntityId.Null)
                inv.Save(chr);
        }
        
        public void MoveToSpawn(World world) {
            var spawnTile = world.Map.Data.Regions.TryGetValue(TileRegion.Spawn, out var spawns)
                ? spawns.RandomElement()
                : new IntPoint(world.Map.Data.Width / 2, world.Map.Data.Height / 2); // Test maps may not have any
            player.Move(world, spawnTile.X, spawnTile.Y);
        }
        
        public void Speak(World world, string text) {
            ref var chat = ref world.PlayerChat.Get(player.Id);

            if (!chat.ValidateSpeak(GameLogic.WorldTime, text))
                return;
            
            if (text.StartsWith('/')) {
                ExecuteCommand(world.Users[player.Id], text);
                return;
            }

            var user = world.Users[player.Id];
            if (!user.CanChat())
                return;

            var mobId = world.Focuses.GetControlledMob(player.Id);
            if (mobId != EntityId.Null) { // The mob does the talking
                foreach (var otherUser in world.Users.Values)
                    otherUser.SendEnemy(ref world.Entities.Get(mobId), text);
                return;
            }

            world.PlayerText(text);
            foreach (var otherUser in world.Users.Values)
                otherUser.SendChat(user, null, text);
        }
    }
    
    public static void ExecuteCommand(User user, string text) {
        var spaceIndex = text.IndexOf(' ');
        var command = text.Substring(0, spaceIndex == -1 ? text.Length : spaceIndex);
        var args = spaceIndex == -1 ? null : text.Substring(spaceIndex + 1);
        CommandManager.ExecuteCommand(user, command, args);
    }
    
    public static ClassStats GetClassStat(Account acc, ushort objectType) {
        var classStat = acc.Stats.ClassStats.FirstOrDefault(i => i.ObjectType == objectType);
        if (classStat == null) { // Class was added after the account was made
            classStat = new ClassStats { ObjectType = objectType };
            acc.Stats.ClassStats.Add(classStat);
        }

        return classStat;
    }

    public static int GetStars(ICollection<ClassStats> classStats) {
        var goals = GameConfig.Config.StarGoals;
        var stars = 0;
        foreach (var classStat in classStats)
            for (var i = 0; i < goals.Length; i++)
                if (classStat.BestFame >= goals[i])
                    stars++;
        return stars;
    }
        
    public static int GetNextLevelXPGoal(int level) {
        return (int)(50f + (level - 1f) * 100f * (1f + level / 10f));
    }

    public static int GetNextClassQuestFame(int fame) {
        var goals = GameConfig.Config.StarGoals;
        for (var i = 0; i < goals.Length; i++) {
            if (fame >= goals[i] && i == goals.Length - 1)
                return 0;
            if (fame < goals[i])
                return goals[i];
        }

        return -1;
    }
}