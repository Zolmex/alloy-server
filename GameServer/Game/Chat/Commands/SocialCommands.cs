using Common.Database;
using Common.Resources.Config;
using Common.Utilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Chat.Commands;

[Command("tell", CommandPermissionLevel.Player, "t")]
public class TellCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ', 2);
        if (words.Length < 2 || string.IsNullOrWhiteSpace(words[1])) {
            user.SendHelp("Usage: /tell (player) (message)");
            return;
        }

        if (!user.CanChat())
            return;

        var target = SocialUtils.FindOnline(user, words[0]);
        if (target == null)
            return;

        if (target == user) {
            user.SendError("Quit telling yourself!");
            return;
        }

        var recipient = target.GameInfo.Account.Name;
        target.SendChat(user, recipient, words[1]);
        user.SendChat(user, recipient, words[1]);
    }
}

[Command("teleport", CommandPermissionLevel.Player, "tp")]
public class TeleportCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var name = args.Trim();
        var target = user.GameInfo.World.Users.Values.FirstOrDefault(i => i.GameInfo.Account.Name.EqualsIgnoreCase(name));
        if (target == user)
            user.SendError("You can't teleport to yourself.");
        else if (target == null || target.GameInfo.Account.IsHidden)
            user.SendError($"Unable to find player: {name}");
        else
            user.TeleportToPlayer(target.GameInfo.PlayerId);
    }
}

[Command("ignore", CommandPermissionLevel.Player)]
public class IgnoreCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        SocialUtils.EditAccountList(user, args, AccountList.Ignored, true, "has been added to your ignore list");
    }
}

[Command("unignore", CommandPermissionLevel.Player)]
public class UnignoreCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        SocialUtils.EditAccountList(user, args, AccountList.Ignored, false, "is no longer ignored");
    }
}

[Command("lock", CommandPermissionLevel.Player)]
public class LockCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        SocialUtils.EditAccountList(user, args, AccountList.Locked, true, "has been locked");
    }
}

[Command("unlock", CommandPermissionLevel.Player)]
public class UnlockCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        SocialUtils.EditAccountList(user, args, AccountList.Locked, false, "is no longer locked");
    }
}

[Command("where", CommandPermissionLevel.Player)]
public class WhereCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var name = args.Trim();
        if (name.Length == 0) {
            user.SendHelp("Usage: /where (player)");
            return;
        }

        var target = RealmManager.FindUser(name);
        if (target is { GameInfo: { State: GameState.Playing, Account.IsHidden: false } info }) {
            user.SendInfo($"{info.Account.Name} is playing on {GameServerConfig.Config.ServerName} at [{info.World.Id}] {info.World.DisplayName}.");
            return;
        }

        var acc = target?.GameInfo.Account ?? DbClient.GetAccount(name);
        if (acc == null)
            user.SendInfo($"No player with the name {name}.");
        else if (acc.LastSeenAt == default)
            user.SendInfo($"{acc.Name} is not online. Has not been seen since the dawn of time.");
        else
            user.SendInfo($"{acc.Name} is not online. Last seen {TimeUtils.TimeAgo(acc.LastSeenAt.ToLocalTime())}.");
    }
}

[Command("whereall", CommandPermissionLevel.Player)]
public class WhereAllCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var players = RealmManager.Users.Values
            .Where(i => i.GameInfo is { State: GameState.Playing, Account.IsHidden: false })
            .Select(i => (i.GameInfo.Account.Name, i.GameInfo.World))
            .ToArray();

        user.SendInfo($"Players online ({players.Length}):");
        foreach (var group in players.GroupBy(i => i.World).OrderBy(i => i.Key.Id))
            user.SendInfo($"[{group.Key.Id}] {group.Key.DisplayName}: {string.Join(", ", group.Select(i => i.Name).Order())}");
    }
}

[Command("who", CommandPermissionLevel.Player)]
public class WhoCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var names = user.GameInfo.World.Users.Values.Select(i => i.GameInfo.Account)
            .Where(i => !i.IsHidden).Select(i => i.Name).ToArray();
        user.SendInfo($"Players in this area ({names.Length}): {string.Join(", ", names)}");
    }
}

[Command("world", CommandPermissionLevel.Player)]
public class WorldCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var count = world.Users.Values.Count(i => !i.GameInfo.Account.IsHidden);
        user.SendInfo($"[{world.Id}] {world.DisplayName} ({count} players)");
    }
}

[Command("servers", CommandPermissionLevel.Player)]
public class ServersCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var config = GameServerConfig.Config; // Game servers don't know about each other
        user.SendInfo($"You're on {config.ServerName} ({RealmManager.Users.Count}/{config.MaxPlayers} players){(config.AdminOnly ? " [Admin]" : "")}");
    }
}

[Command("nexus", CommandPermissionLevel.Player)]
public class NexusCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (user.GameInfo.World.Id == World.NEXUS_ID)
            user.SendError("You're already in the Nexus!");
        else
            user.ReconnectTo(RealmManager.Worlds[World.NEXUS_ID]);
    }
}

[Command("boosts", CommandPermissionLevel.Player)]
public class BoostsCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        ref var progress = ref user.GameInfo.World.PlayerProgress.Get(user.GameInfo.PlayerId);
        Describe(user, "XP", "twice as much XP", progress.XpBoostMs);
        Describe(user, "Loot drop", "50% more chance of getting items", progress.LootDropBoostMs);
        Describe(user, "Loot tier", "a chance of getting better tiers", progress.LootTierBoostMs);
    }

    private static void Describe(User user, string name, string effect, int timeLeftMs) {
        if (timeLeftMs == 0)
            user.SendInfo($"{name} boost: none");
        else if (timeLeftMs < 0)
            user.SendInfo($"{name} boost: {effect}, until level {ProgressExtensions.XP_BOOST_LEVEL}");
        else
            user.SendInfo($"{name} boost: {effect}, {TimeSpan.FromMilliseconds(timeLeftMs):h\\:mm\\:ss} left");
    }
}

public static class SocialUtils {
    // Hidden players can't be found. Tells the player when there's nobody with that name
    public static User FindOnline(User user, string name) {
        var target = RealmManager.FindUser(name);
        if (target is { GameInfo.State: GameState.Playing } && (target == user || !target.GameInfo.Account.IsHidden))
            return target;

        user.SendError($"{name} not found.");
        return null;
    }

    public static void EditAccountList(User user, string name, int listId, bool add, string result) {
        name = name.Trim();
        if (name.Length == 0) {
            user.SendError("You have to write the name of a player.");
            return;
        }

        var target = RealmManager.FindUser(name)?.GameInfo.Account ?? DbClient.GetAccount(name);
        if (target == null) {
            user.SendError("Player not found.");
            return;
        }

        var error = user.EditAccountList(listId, target, add);
        if (error != null)
            user.SendError(error);
        else
            user.SendInfo($"{target.Name} {result}.");
    }
}
