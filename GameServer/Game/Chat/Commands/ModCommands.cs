using Common;
using Common.Database;
using Common.Database.Models;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;

namespace GameServer.Game.Chat.Commands;

[Command("find", CommandPermissionLevel.Moderator, "findPlayer")]
public class FindPlayerCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrEmpty(args)) {
            user.SendError("Usage: /findPlayer {player}");
            return;
        }

        // Find locally first
        var localUser = RealmManager.FindUser(args);
        var target = localUser is { GameInfo.State: GameState.Playing }
            ? localUser.GameInfo.Data
            : await Program.AccountServerRpc.GetUserInfo(args, -1);
        if (target == null) {
            user.SendError($"Player {args} not found.");
            return;
        }

        user.SendInfo($"Player {args} is in {target?.WorldName}({target?.WorldId}) at {target?.Position}");
    }
}

[Command("effAll", CommandPermissionLevel.Moderator)]
public class EffAllCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (!Enum.TryParse<ConditionEffectIndex>(args, true, out var eff) || !Enum.IsDefined(eff)) {
            user.SendError($"Invalid effect: {args}");
            return;
        }

        foreach (var target in user.GameInfo.World.Users.Values)
            EffCommand.Toggle(target, eff);
    }
}

[Command("godAll", CommandPermissionLevel.Moderator)]
public class GodAllCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        foreach (var target in user.GameInfo.World.Users.Values)
            EffCommand.Toggle(target, ConditionEffectIndex.Invincible);
    }
}

[Command("kill", CommandPermissionLevel.Moderator)]
public class KillCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var playerId = user.GameInfo.PlayerId;
        var count = 0;
        foreach (var id in world.Map.GetEntitiesByName(world.EntityStats.Get(playerId).Pos, args, 32f * 32f)) {
            ref var combat = ref world.EntityCombat.Get(id);
            if (combat.Id == EntityId.Null || world.Users.ContainsKey(id))
                continue;

            combat.Damage(playerId, world.EntityStats.Get(id).GetInt(StatType.HP), user.GameInfo.Account.Id);
            count++;
        }

        if (count > 0)
            user.SendInfo($"You just killed {count} {args}{(count > 1 ? "s" : "")}. How could you?");
    }
}

[Command("ban", CommandPermissionLevel.Moderator)]
public class BanCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        // Quotes separate the reason from the rest, it might contain spaces
        var parts = args.Split('"');
        var name = parts[0].Trim();
        var days = 0;
        if (parts.Length != 3 || name.Length == 0 ||
            (parts[2].Trim().Length > 0 && (!int.TryParse(parts[2], out days) || days <= 0))) {
            user.SendError("Usage: /ban {player} \"{reason}\" {duration in days, permanent if missing}");
            return;
        }

        var acc = ModerationUtils.FindTarget(user, name);
        if (acc == null)
            return;

        await DbClient.BanAccountAsync(acc, user.GameInfo.Account.Id, parts[1],
            days == 0 ? null : TimeSpan.FromDays(days));
        RealmManager.FindUser(acc.Id)?.Kick("You have been banned.");
        user.SendInfo($"Player {name} successfully banned.");
    }
}

[Command("unban", CommandPermissionLevel.Moderator)]
public class UnbanCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrEmpty(args)) {
            user.SendError("Usage: /unban {player}");
            return;
        }

        var acc = ModerationUtils.FindTarget(user, args);
        if (acc == null)
            return;

        await DbClient.UnbanAccountAsync(acc);
        user.SendInfo($"Player {args} successfully unbanned.");
    }
}

[Command("kick", CommandPermissionLevel.Moderator)]
public class KickCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrEmpty(args)) {
            user.SendError("Usage: /kick {player}");
            return;
        }

        var target = RealmManager.FindUser(args);
        if (target == null) {
            user.SendError($"Player {args} could not be found.");
            return;
        }

        target.Kick("You were kicked by a moderator.");
        user.SendInfo($"Player {args} successfully disconnected.");
    }
}

[Command("mute", CommandPermissionLevel.Moderator)]
public class MuteCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrEmpty(args)) {
            user.SendError("Usage: /mute {player} {duration in minutes, permanent if missing}");
            return;
        }

        var words = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var minutes = 0;
        if (words.Length is 0 or > 2 || words.Length == 2 && (!int.TryParse(words[1], out minutes) || minutes <= 0)) {
            user.SendError("Usage: /mute {player} {duration in minutes, permanent if missing}");
            return;
        }

        var name = words[0];
        var acc = ModerationUtils.FindTarget(user, name);
        if (acc == null)
            return;

        var duration = minutes == 0 ? "" : $" for {minutes} minutes";
        RealmManager.FindUser(acc.Id)?.SendInfo($"You have been muted{duration}.");
        await DbClient.MuteAccountAsync(acc, user.GameInfo.Account.Id, null,
            minutes == 0 ? null : TimeSpan.FromMinutes(minutes));
        user.SendInfo($"Player {name} successfully muted{duration}.");
    }
}

[Command("unmute", CommandPermissionLevel.Moderator)]
public class UnmuteCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrEmpty(args)) {
            user.SendError("Usage: /unmute {player}");
            return;
        }

        var acc = ModerationUtils.FindTarget(user, args);
        if (acc == null)
            return;

        RealmManager.FindUser(acc.Id)?.SendInfo("You are no longer muted.");
        await DbClient.UnmuteAccountAsync(acc);
        user.SendInfo($"Player {args} successfully unmuted.");
    }
}

[Command("summon", CommandPermissionLevel.Moderator)]
public class SummonCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrEmpty(args)) {
            user.SendHelp("Usage: /summon (player name or all)");
            return;
        }

        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        foreach (var target in world.Users.Values)
            if (target != user && (args == "all" || target.GameInfo.Account.Name.EqualsIgnoreCase(args)))
                target.TeleportTo(pos, true);
    }
}

[Command("announce", CommandPermissionLevel.Moderator, "sannounce")]
public class AnnounceCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        ChatManager.Announce(args);
    }
}

public static class ModerationUtils {
    // The account in use if the player is online, otherwise the one in the database
    public static Account FindTarget(User moderator, string name) {
        var acc = RealmManager.FindUser(name)?.GameInfo.Account ?? DbClient.GetAccount(name);
        if (acc == null) {
            moderator.SendError($"Player {name} could not be found.");
            return null;
        }

        if ((acc.IsAdmin || acc.Rank >= moderator.GameInfo.Account.Rank) && !moderator.GameInfo.Account.IsAdmin) {
            moderator.SendError("You can't do that to someone of your rank or higher.");
            return null;
        }

        return acc;
    }
}
