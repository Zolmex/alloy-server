using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Chat.Commands;

[Command("guild", CommandPermissionLevel.Player, "g")]
public class GuildChatCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var guildId = user.GameInfo.Account.GuildId;
        if (guildId == 0) {
            user.SendError("You're not in a guild.");
            return;
        }

        if (string.IsNullOrWhiteSpace(args)) {
            user.SendHelp("Usage: /guild (message)");
            return;
        }

        if (!user.CanChat())
            return;

        foreach (var member in GuildExtensions.GetOnlineMembers(guildId))
            member.SendChat(user, ChatExtensions.GUILD_CHANNEL, args);
    }
}

[Command("guildhall", CommandPermissionLevel.Player, "ghall")]
public class GuildHallCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var guildHall = GuildHall.GetInstance(user); // Tells the player when they're not in a guild
        if (guildHall != null && guildHall == user.GameInfo.World)
            user.SendError("You're already in your guild hall.");
        else
            user.ReconnectTo(guildHall);
    }
}

[Command("invite", CommandPermissionLevel.Player, "ginvite")]
public class GuildInviteCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrWhiteSpace(args))
            user.SendHelp("Usage: /invite (player)");
        else if (user.InviteToGuild(args.Trim()) is { } error)
            user.SendError(error);
    }
}

[Command("guildkick", CommandPermissionLevel.Player, "gkick")]
public class GuildKickCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrWhiteSpace(args))
            user.SendHelp("Usage: /guildkick (player, yourself to leave)");
        else if (user.RemoveFromGuild(args.Trim()) is { } error)
            user.SendError(error);
    }
}

[Command("join", CommandPermissionLevel.Player)]
public class JoinGuildCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrWhiteSpace(args))
            user.SendHelp("Usage: /join (guild name)");
        else if (user.JoinGuild(args.Trim()) is { } error)
            user.SendError(error);
    }
}

[Command("guildwho", CommandPermissionLevel.Player, "gwho")]
public class GuildWhoCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var guildId = user.GameInfo.Account.GuildId;
        if (guildId == 0) {
            user.SendError("You're not in a guild.");
            return;
        }

        var names = GuildExtensions.GetOnlineMembers(guildId).Select(i => i.GameInfo.Account)
            .Where(i => !i.IsHidden).Select(i => i.Name).ToArray();
        user.SendInfo($"Guild members online ({names.Length}): {string.Join(", ", names)}");
    }
}
