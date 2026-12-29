using Common;
using Common.Database;
using Common.Database.Models;
using Common.Utilities;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Entities.Extensions;

// These return the reason why it couldn't be done, null if it was.
// Guilds are always read from the database because the AccountServer changes them too
public static class GuildExtensions {
    private const int MAX_NAME_LENGTH = 20;
    private const int MAX_MEMBERS = 50;
    private const int CREATION_PRICE = 1000; // Fame, the client shows the same

    extension(User user) {
        public void SendGuildResult(string error) {
            user.SendPacket(new GuildResult(error == null, error ?? ""));
        }

        public string CreateGuild(string name) {
            var acc = user.GameInfo.Account;
            if (acc.GuildId != 0)
                return "You're already in a guild.";

            name = name?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > MAX_NAME_LENGTH ||
                !name.All(i => char.IsLetter(i) || i == ' '))
                return "Invalid guild name.";
            if (DbClient.Guilds.Exists(i => i.Name == name))
                return "Guild name already in use.";
            if (!user.GameInfo.World.SavesProgress) // Nothing can be bought there
                return "Can't create a guild here.";
            if (!user.TryPay(CurrencyType.Fame, CREATION_PRICE))
                return "Not enough fame.";

            var guild = new Guild { Name = name, CreatedAt = DateTime.UtcNow };
            DbClient.Guilds.Insert(guild); // Sets the guild id
            SetGuild(acc, guild, GuildRank.Founder);
            return null;
        }

        public string InviteToGuild(string name) {
            var acc = user.GameInfo.Account;
            if (acc.GuildId == 0)
                return "You're not in a guild.";
            if (acc.GuildRank < (int)GuildRank.Officer)
                return "Only officers can invite members.";

            var target = RealmManager.FindUser(name);
            if (target == null || target.GameInfo.State != GameState.Playing)
                return $"{name} not found.";
            if (target.GameInfo.Account.GuildId != 0)
                return $"{name} is already in a guild.";

            target.GameInfo.GuildInviteId = acc.GuildId;
            target.SendPacket(new InvitedToGuild(acc.Name, acc.GuildName));
            user.SendInfo($"{target.GameInfo.Account.Name} has been invited to the guild.");
            return null;
        }

        public string JoinGuild(string guildName) {
            var info = user.GameInfo;
            if (info.Account.GuildId != 0)
                return "You're already in a guild.";

            var guild = info.GuildInviteId == 0 ? null : DbClient.Guilds.FindById(info.GuildInviteId);
            if (guild == null || !guild.Name.EqualsIgnoreCase(guildName))
                return $"You haven't been invited to {guildName}.";
            if (DbClient.Accounts.Count(i => i.GuildId == guild.Id) >= MAX_MEMBERS)
                return "Guild is full.";

            info.GuildInviteId = 0;
            SetGuild(info.Account, guild, GuildRank.Initiate);
            AnnounceToGuild(guild.Id, $"{info.Account.Name} has joined the guild!");
            return null;
        }

        // Also used to leave the guild
        public string RemoveFromGuild(string name) {
            var acc = user.GameInfo.Account;
            if (acc.GuildId == 0)
                return "You're not in a guild.";

            if (acc.Name.EqualsIgnoreCase(name)) {
                var guildId = acc.GuildId;
                if (acc.GuildRank == (int)GuildRank.Founder && !ReplaceFounder(acc)) {
                    SetGuild(acc, null, GuildRank.Initiate);
                    DbClient.Guilds.Delete(guildId); // Nobody left
                    return null;
                }

                SetGuild(acc, null, GuildRank.Initiate);
                AnnounceToGuild(guildId, $"{acc.Name} has left the guild.");
                return null;
            }

            if (acc.GuildRank < (int)GuildRank.Officer)
                return "Only officers can remove members.";

            var target = FindAccount(name);
            if (target == null || target.GuildId != acc.GuildId)
                return $"{name} is not in your guild.";
            if (target.GuildRank >= acc.GuildRank)
                return "You can't remove someone of your rank or higher.";

            SetGuild(target, null, GuildRank.Initiate);
            AnnounceToGuild(acc.GuildId, $"{target.Name} has been removed from the guild by {acc.Name}.");
            return null;
        }

        public string ChangeGuildRank(string name, int rank) {
            var acc = user.GameInfo.Account;
            if (acc.GuildId == 0)
                return "You're not in a guild.";
            if (acc.GuildRank < (int)GuildRank.Officer)
                return "Only officers can change ranks.";
            if (!Enum.IsDefined((GuildRank)rank) || rank >= acc.GuildRank)
                return "You can't give this rank.";

            var target = FindAccount(name);
            if (target == null || target.GuildId != acc.GuildId)
                return $"{name} is not in your guild.";
            if (target.GuildRank >= acc.GuildRank)
                return "You can't change the rank of someone of your rank or higher.";

            target.GuildRank = rank;
            UpdateMember(target);
            AnnounceToGuild(acc.GuildId, $"{target.Name}'s rank is now {(GuildRank)rank}.");
            return null;
        }
    }

    // Returns false if there are no other members
    private static bool ReplaceFounder(Account founder) {
        var heir = DbClient.Accounts.Find(i => i.GuildId == founder.GuildId).ToArray()
            .Where(i => i.Id != founder.Id)
            .Select(i => RealmManager.FindUser(i.Id)?.GameInfo.Account ?? i)
            .Where(i => i.GuildId == founder.GuildId)
            .OrderByDescending(i => i.GuildRank)
            .ThenByDescending(i => i.Stats.CurrentGuildFame)
            .FirstOrDefault();
        if (heir == null)
            return false;

        heir.GuildRank = (int)GuildRank.Founder;
        UpdateMember(heir);
        AnnounceToGuild(founder.GuildId, $"{heir.Name} is the new founder of the guild.");
        return true;
    }

    // The account in use if the player is online, otherwise the one in the database
    private static Account FindAccount(string name) {
        return RealmManager.FindUser(name)?.GameInfo.Account ?? DbClient.GetAccount(name);
    }

    private static void SetGuild(Account acc, Guild guild, GuildRank rank) {
        acc.GuildId = guild?.Id ?? 0;
        acc.GuildName = guild?.Name;
        acc.GuildRank = (int)rank;
        acc.Stats.CurrentGuildFame = 0; // What they earned for this guild
        UpdateMember(acc);

        var user = RealmManager.FindUser(acc.Id);
        if (guild == null && user?.GameInfo is { State: GameState.Playing, World: GuildHall })
            user.ReconnectTo(RealmManager.Worlds[World.NEXUS_ID]);
    }

    private static void UpdateMember(Account acc) {
        _ = DbClient.SaveAccountAsync(acc);

        var info = RealmManager.FindUser(acc.Id)?.GameInfo;
        if (info is not { State: GameState.Playing })
            return;

        ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
        stats.Set(StatType.GuildName, acc.GuildName);
        stats.Set(StatType.GuildRank, acc.GuildRank);
    }

    public static List<User> GetOnlineMembers(int guildId) {
        return RealmManager.Users.Values
            .Where(i => i.GameInfo.State == GameState.Playing && i.GameInfo.Account.GuildId == guildId).ToList();
    }

    private static void AnnounceToGuild(int guildId, string text) {
        RealmManager.BroadcastAll(user => {
            if (user.GameInfo.State == GameState.Playing && user.GameInfo.Account.GuildId == guildId)
                user.SendInfo(text);
        });
    }
}
