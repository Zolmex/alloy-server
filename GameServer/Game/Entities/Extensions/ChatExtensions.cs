using Common;
using Common.Database;
using Common.Database.Models;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Entities.Extensions;

public static class ChatExtensions {
    public const string PARTY_CHANNEL = "*Party*";
    public const string GUILD_CHANNEL = "*Guild*";

    extension(User user) {
        public void SendInfo(string text) {
            user.SendPacket(new Text(
                "",
                EntityId.Null,
                -1,
                0,
                null,
                text));
        }

        // The recipient is the name of a player or one of the channels. Null for everyone that's nearby
        public void SendChat(User speaker, string recipient, string text) {
            var info = speaker.GameInfo;
            if (user.IsIgnoring(speaker))
                return;

            ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
            var isInSameWorld = user.GameInfo.World == info.World; // Another entity has the same id in other worlds
            user.SendPacket(new Text(
                info.Account.Name,
                isInSameWorld ? info.PlayerId : EntityId.Null,
                stats.GetInt(StatType.NumStars),
                (byte)(isInSameWorld ? 5 : 0),
                recipient,
                text,
                info.Account.NameColor,
                info.Account.ChatColor));
        }

        public bool IsIgnoring(User other) {
            return user.GameInfo.Account.IgnoredAccounts.Contains(other.GameInfo.Account.Id);
        }

        // Tells the player when they aren't allowed to
        public bool CanChat() {
            var acc = user.GameInfo.Account;
            if (acc.IsMuted && acc.MutedUntil?.ToUniversalTime() <= DateTime.UtcNow)
                _ = DbClient.UnmuteAccountAsync(acc);

            if (!acc.IsMuted)
                return true;

            user.SendError(acc.MutedUntil == null
                ? "You are muted."
                : $"You are muted for {Math.Ceiling((acc.MutedUntil.Value.ToUniversalTime() - DateTime.UtcNow).TotalMinutes)} more minutes.");
            return false;
        }

        // Locked or ignored players. Returns the reason why it couldn't be done, null if it was
        public string EditAccountList(int listId, Account target, bool add) {
            var acc = user.GameInfo.Account;
            if (target.Id == acc.Id)
                return "You can't do that to yourself.";

            var list = listId switch {
                AccountList.Locked => acc.LockedAccounts,
                AccountList.Ignored => acc.IgnoredAccounts,
                _ => null
            };
            if (list == null)
                return "Invalid list.";

            list.Remove(target.Id);
            if (add)
                list.Add(target.Id);

            _ = DbClient.SaveAccountAsync(acc);
            user.SendPacket(new AccountList(listId, list.ToArray()));
            return null;
        }

        public void SendPartyAnnounce(string text) {
            user.SendPacket(new Text(
                null,
                EntityId.Null,
                -1,
                0,
                PARTY_CHANNEL,
                text));
        }

        public void SendError(string text) {
            user.SendPacket(new Text(
                "*Error*",
                EntityId.Null,
                -1,
                0,
                null,
                text));
        }

        public void SendHelp(string text) {
            user.SendPacket(new Text(
                "*Help*",
                EntityId.Null,
                -1,
                0,
                null,
                text));
        }

        public void SendEnemy(ref Entity entity, string text) {
            user.SendPacket(new Text($"#{entity.Desc.DisplayName}", entity.Id, -1, 3, null, text));
        }

        public void SendEnemy(string name, string text) {
            user.SendPacket(new Text($"#{name}", EntityId.Null, -1, 3, null, text));
        }
    }
}