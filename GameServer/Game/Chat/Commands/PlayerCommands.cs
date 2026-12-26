using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;

namespace GameServer.Game.Chat.Commands;

[Command("commands", CommandPermissionLevel.Player)]
public class CommandListCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var cmdList = string.Join(", ", CommandManager.GetCommandList(user.GameInfo.Account));
        user.SendInfo($"Available commands: {cmdList}");
    }
}

[Command("online", CommandPermissionLevel.Player)]
public class OnlineCommand : Command
{
    public override async Task ExecuteAsync(User user, string args)
    {
        var totalCount = RealmManager.Users.Values.Count(i => i.GameInfo is { State: GameState.Playing, Account.IsHidden: false });
        var localCount = user.GameInfo.World.Users.Values.Count(i => !i.GameInfo.Account.IsHidden);
        user.SendInfo($"There are {totalCount} players online. {localCount} of them are in this world.");
    }
}

[Command("getQuest", CommandPermissionLevel.Player)]
public class GetQuestCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        ref var stats = ref world.EntityStats.Get(world.PlayerProgress.Get(user.GameInfo.PlayerId).QuestId);
        if (stats.Id == EntityId.Null) {
            user.SendError("You don't have a quest.");
            return;
        }

        user.SendInfo($"Quest is at X:{stats.Pos.X} Y:{stats.Pos.Y}");
    }
}

[Command("accId", CommandPermissionLevel.Player, "checkid")]
public class AccIdCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        user.SendInfo($"Account id: {user.GameInfo.Account.Id}");
    }
}

[Command("pos", CommandPermissionLevel.Player, "position")]
public class PosCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var pos = user.GameInfo.World.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        user.SendInfo($"{pos.X} {pos.Y}");
    }
}

[Command("uptime", CommandPermissionLevel.Player)]
public class UptimeCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var time = TimeSpan.FromMilliseconds(GameLogic.WorldTime.TotalElapsedMs);
        user.SendInfo($"The server has been up for {time.Days} days, {time.Hours} hours, {time.Minutes} minutes and {time.Seconds} seconds.");
    }
}

[Command("trade", CommandPermissionLevel.Player)]
public class TradeCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrWhiteSpace(args))
            user.AcceptTradeRequest();
        else
            user.RequestTrade(args.Trim());
    }
}
