using System.Globalization;
using Common;
using Common.Database;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;

namespace GameServer.Game.Chat.Commands;

// These are saved with the account
public abstract class ColorCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var text = args.Trim();
        var color = 0;
        if (text != "reset") {
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                text = text[2..];
            if (!int.TryParse(text.TrimStart('#'), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out color) ||
                color is < 0 or > 0xFFFFFF) {
                user.SendHelp("You have to write a color like 0xFF0000, or reset to go back to the default one.");
                return;
            }
        }

        SetColor(user, color);
        _ = DbClient.SaveAccountAsync(user.GameInfo.Account);
        user.SendInfo("Color changed.");
    }

    protected abstract void SetColor(User user, int color);
}

[Command("chatcolor", CommandPermissionLevel.Donor1)]
public class ChatColorCommand : ColorCommand {
    protected override void SetColor(User user, int color) {
        user.GameInfo.Account.ChatColor = color;
    }
}

[Command("namecolor", CommandPermissionLevel.Donor1)]
public class NameColorCommand : ColorCommand {
    protected override void SetColor(User user, int color) {
        user.GameInfo.Account.NameColor = color;
    }
}

[Command("glow", CommandPermissionLevel.Donor1)]
public class GlowCommand : ColorCommand {
    protected override void SetColor(User user, int color) {
        var info = user.GameInfo;
        var bodyId = info.World.Focuses.GetBody(info.PlayerId);
        if (bodyId == info.PlayerId)
            info.Account.GlowColor = color;
        info.World.EntityStats.Get(bodyId).Set(StatType.Glow, color);
    }
}

[Command("size", CommandPermissionLevel.Donor1)]
public class SizeCommand : Command {
    private const int MIN_SIZE = 20;
    private const int DEFAULT_SIZE = 100;

    public override async Task ExecuteAsync(User user, string args) {
        var info = user.GameInfo;
        var maxSize = GetMaxSize(user);
        if (!int.TryParse(args, out var size) || size != 0 && (size < MIN_SIZE || size > maxSize)) {
            user.SendHelp($"Usage: /size ({MIN_SIZE} - {maxSize}, 0 to go back to the default one)");
            return;
        }

        var bodyId = info.World.Focuses.GetBody(info.PlayerId);
        if (bodyId != info.PlayerId) { // Only for as long as it lives
            var defaultSize = info.World.Entities.Get(bodyId).Desc.MinSize;
            info.World.EntityStats.Get(bodyId).Set(StatType.Size, size == 0 ? defaultSize : size);
            return;
        }

        info.Account.Size = size;
        info.World.EntityStats.Get(info.PlayerId).Set(StatType.Size, size == 0 ? DEFAULT_SIZE : size);
        _ = DbClient.SaveAccountAsync(info.Account);
    }

    private static int GetMaxSize(User user) {
        var acc = user.GameInfo.Account;
        if (CommandManager.IsAuthorized(acc, CommandPermissionLevel.Donor4))
            return 250;
        if (CommandManager.IsAuthorized(acc, CommandPermissionLevel.Donor3))
            return 200;
        return CommandManager.IsAuthorized(acc, CommandPermissionLevel.Donor2) ? 150 : 120;
    }
}
