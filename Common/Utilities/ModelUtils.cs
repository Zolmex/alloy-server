using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Common.Database;
using Common.Database.Models;
using Common.Resources.Config;
using Common.Resources.World;
using Common.Resources.Xml;

namespace Common.Utilities;

public static class ModelUtils {
    private const int MaxDeathNews = 10;

    extension(Account acc) {
        public XElement ToXml() {
            return new XElement("Account",
                new XElement("AccountId", acc.Id),
                new XElement("Rank", acc.Rank),
                new XElement("Name", acc.Name),
                !string.IsNullOrEmpty(acc.GuildName)
                    ? new XElement("Guild",
                        new XElement("Name", acc.GuildName),
                        new XElement("Rank", acc.GuildRank))
                    : null,
                acc.IsAdmin ? new XElement("Admin") : null,
                acc.Stats.ToXml(acc)
            );
        }

        public XElement ToCharListXml(int playerCount) {
            return new XElement("Chars",
                new XAttribute("nextCharId", acc.NextCharId),
                new XAttribute("maxNumChars", acc.MaxChars),
                new XAttribute("charSlotCost", NewAccountsConfig.Config.CharSlotCost),
                new XElement("OwnedSkins", acc.OwnedSkins.ToCommaSepString(",")),
                acc.ToXml(),
                acc.Characters.Where(c => !c.IsDead && !c.IsDeleted).Select(c => c.ToXml(acc)),
                NewsConfig.Config.Models.Select(n => n.ToXml()),
                DbClient.GetDeathsForAccount(acc.Id, MaxDeathNews).Select(d => d.ToNewsXml()), // Shown in the graveyard
                new XElement("Servers",
                    new XElement("Server",
                        new XElement("Name", GameServerConfig.Config.ServerName),
                        new XElement("DNS", GameServerConfig.Config.Address),
                        new XElement("Port", GameServerConfig.Config.Port),
                        new XElement("Players", playerCount),
                        new XElement("MaxPlayers", GameServerConfig.Config.MaxPlayers),
                        new XElement("AdminOnly", GameServerConfig.Config.AdminOnly ? "true" : "false")
                    )
                )
            );
        }
    }

    extension(AccountStats stat) {
        public XElement ToXml(Account acc) {
            return new XElement("Stats",
                new XElement("BestCharFame", stat.BestCharFame),
                new XElement("TotalFame", stat.TotalFame),
                new XElement("Fame", stat.CurrentFame),
                new XElement("TotalCredits", stat.TotalCredits),
                new XElement("Credits", stat.CurrentCredits),
                new XElement("TotalGuildFame", stat.TotalGuildFame),
                new XElement("GuildFame", stat.CurrentGuildFame),
                stat.ClassStats.Select(s => s.ToXml())
            );
        }
    }

    extension(Character chr) {
        public XElement ToXml(Account acc) {
            var elements = new List<XElement> {
                new("ObjectType", chr.ObjectType),
                new("Level", chr.Level),
                new("CurrentFame", chr.CurrentFame),
                new("CharFame", chr.CurrentFame),
                new("NextLevelXp", GameUtils.GetNextLevelXp(chr.Level)),
                new("NextClassQuestFame", GameUtils.GetNextClassQuestFame(chr, acc)),
                new("Experience", chr.XpPoints),
                new("Fame", chr.CurrentFame),
                new("Equipment", chr.ItemTypes.ToCommaSepString(",")),
                new("ItemDatas", chr.ItemDatas.ToCommaSepString(",")),
                new("HasBackpack", chr.HasBackpack ? 1 : 0),
                new("MaxHitPoints", chr.Stats.MaxHp),
                new("HitPoints", chr.Stats.Hp),
                new("MaxMagicPoints", chr.Stats.MaxMp),
                new("MagicPoints", chr.Stats.Mp),
                new("Attack", chr.Stats.Attack),
                new("Defense", chr.Stats.Defense),
                new("Speed", chr.Stats.Speed),
                new("Dexterity", chr.Stats.Dexterity),
                new("Vitality", chr.Stats.Vitality),
                new("Wisdom", chr.Stats.Wisdom),
                new("Tex1", chr.TextureOne),
                new("Tex2", chr.TextureTwo),
                new("Texture", chr.SkinType)
            };
            return new XElement("Char", new XAttribute("id", chr.CharId), elements);
        }

        // For the stats that players can see in the game. The dungeons are only in this one
        public XElement ToStatsXml() {
            var dungeons = chr.DungeonStats ?? new DungeonStats();
            return new XElement("Stats",
                chr.GetStatElements(),
                dungeons.Completions.Select(d => new XElement("Dungeon",
                    new XAttribute("name", WorldLibrary.WorldConfigs.TryGetValue(d.Key, out var config) && !string.IsNullOrEmpty(config.DisplayName) ? config.DisplayName : d.Key),
                    d.Value))
            );
        }

        private XElement[] GetStatElements() {
            // Old characters may not have all of them
            var combat = chr.CombatStats ?? new CombatStats();
            var exploration = chr.ExplorationStats ?? new ExplorationStats();
            var kills = chr.KillStats ?? new KillStats();
            var dungeons = chr.DungeonStats ?? new DungeonStats();
            return [
                new XElement("MinutesActive", exploration.MinutesActive),
                new XElement("Shots", combat.Shots),
                new XElement("ShotsThatDamage", combat.ShotsHit),
                new XElement("AbilitiesUsed", combat.AbilitiesUsed),
                new XElement("TilesUncovered", exploration.TilesUncovered),
                new XElement("MonsterKills", kills.MonsterKills),
                new XElement("GodKills", kills.GodKills),
                new XElement("OryxKills", kills.OryxKills),
                new XElement("CubeKills", kills.CubeKills),
                new XElement("CyanBags", kills.CyanBags),
                new XElement("BlueBags", kills.BlueBags),
                new XElement("WhiteBags", kills.WhiteBags),
                new XElement("DamageTaken", combat.DamageTaken),
                new XElement("DamageDealt", combat.DamageDealt),
                new XElement("Teleports", exploration.Teleports),
                new XElement("PotionsDrank", combat.PotionsDrank),
                new XElement("QuestsCompleted", exploration.QuestsCompleted),
                new XElement("DungeonsCompleted", dungeons.Completions.Values.Sum()),
                new XElement("Escapes", exploration.Escapes),
                new XElement("NearDeathEscapes", exploration.NearDeathEscapes),
                new XElement("LevelUpAssists", combat.LevelUpAssists)
            ];
        }
    }

    extension(DeathRecord death) {
        // For the death screen
        public XElement ToFameXml(Account acc, Character chr) {
            var charXml = chr.ToXml(acc);
            charXml.Add(new XElement("Account", new XElement("Name", acc.Name)));

            return new XElement("Fame",
                charXml,
                new XElement("KilledBy", death.Killer),
                new XElement("KilledOn", death.GetUnixTime()),
                new XElement("BaseFame", chr.CurrentFame),
                new XElement("TotalFame", death.TotalFame),
                chr.GetStatElements(),
                death.Bonuses.Select(b => new XElement("Bonus",
                    new XAttribute("id", b.Name),
                    new XAttribute("desc", b.Description),
                    b.Fame))
            );
        }

        public XElement ToLegendXml(Account acc, Character chr) {
            return new XElement("FameListElem",
                new XAttribute("accountId", death.AccId),
                new XAttribute("charId", death.CharId),
                new XElement("Name", acc.Name),
                new XElement("TotalFame", death.TotalFame),
                new XElement("ObjectType", death.ObjectType),
                new XElement("Level", death.Level),
                new XElement("Texture", chr.SkinType),
                new XElement("Tex1", chr.TextureOne),
                new XElement("Tex2", chr.TextureTwo),
                new XElement("Equipment", chr.ItemTypes.ToCommaSepString(",")),
                new XElement("ItemDatas", chr.ItemDatas.ToCommaSepString(","))
            );
        }

        public XElement ToNewsXml() {
            var className = XmlLibrary.PlayerDescs.TryGetValue(death.ObjectType, out var desc) ? desc.DisplayName : "character";
            return new NewsItemModel {
                Icon = "fame",
                Title = $"Your {className} died at level {death.Level}",
                TagLine = $"You earned {death.TotalFame} glorious Fame",
                Link = $"fame:{death.CharId}",
                Date = death.GetUnixTime()
            }.ToXml();
        }

        private int GetUnixTime() {
            return death.DeathTime.ToUniversalTime().ToUnixTimestamp(); // Dates are read in local time
        }
    }

    extension(ClassStats stat) {
        public XElement ToXml() {
            return new XElement("ClassStats",
                new XAttribute("objectType", stat.ObjectType),
                new XElement("BestLevel", stat.BestLevel),
                new XElement("BestFame", stat.BestFame)
            );
        }
    }

    extension(Guild guild) {
        public XElement ToXml() {
            return new XElement("Guild",
                new XAttribute("name", guild.Name),
                new XElement("CurrentFame", guild.CurrentFame),
                DbClient.Accounts.Find(x => x.GuildId == guild.Id).Select(acc =>
                    new XElement("Member",
                        new XElement("Name", acc.Name),
                        new XElement("Rank", acc.GuildRank),
                        new XElement("Fame", acc.Stats.CurrentGuildFame)
                    )
                )
            );
        }
    }
}