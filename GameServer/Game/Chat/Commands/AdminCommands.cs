using System.Diagnostics;
using Common;
using Common.Database;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Chat.Commands;

[Command("hide", CommandPermissionLevel.Moderator)]
public class HideCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var info = user.GameInfo;
        info.Account.IsHidden = !info.Account.IsHidden;
        _ = DbClient.SaveAccountAsync(info.Account);

        ref var conditions = ref info.World.EntityConditions.Get(info.PlayerId);
        if (info.Account.IsHidden) {
            conditions.Apply(ConditionEffectIndex.Invincible, EntityConditions.PERMANENT);
            user.SendInfo("Other players can't see you anymore.");
        }
        else {
            conditions.Remove(ConditionEffectIndex.Invincible);
            info.World.PlayerSights.RefreshPlayers();
            user.SendInfo("Other players can see you again.");
        }
    }
}

[Command("killall", CommandPermissionLevel.Moderator)]
public class KillAllCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var name = args.Trim(); // Every enemy when it's empty
        var enemies = new List<EntityId>();
        foreach (ref var en in world.Entities)
            if (en.Type == EntityType.Enemy && en.Desc.Enemy &&
                en.Desc.ObjectId.Contains(name, StringComparison.OrdinalIgnoreCase))
                enemies.Add(en.Id);

        foreach (var id in enemies)
            world.EntityCombat.Get(id).Damage(user.GameInfo.PlayerId, world.EntityStats.Get(id).GetInt(StatType.HP),
                user.GameInfo.Account.Id);

        user.SendInfo($"{enemies.Count} enemies killed!");
    }
}

[Command("cleargraves", CommandPermissionLevel.Moderator)]
public class ClearGravesCommand : Command {
    private const float RADIUS_SQR = 15 * 15;

    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        var count = 0;
        foreach (var en in world.Map.GetEntitiesWithin(pos, RADIUS_SQR))
            count += TryRemove(world, en);
        foreach (var en in world.Map.GetSceneryWithin(pos, RADIUS_SQR))
            count += TryRemove(world, en);

        user.SendInfo($"{count} gravestones removed!");
    }

    private static int TryRemove(World world, ChunkEntity en) {
        if (!XmlLibrary.ObjectDescs[en.ObjectType].ObjectId.StartsWith("Gravestone"))
            return 0;

        world.LeaveWorld(en.Id);
        return 1;
    }
}

[Command("createrealm", CommandPermissionLevel.Moderator)]
public class CreateRealmCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        Create(user, 1);
    }

    public static void Create(User user, int count) {
        var nexus = (Nexus)RealmManager.Worlds[World.NEXUS_ID];
        var created = 0;
        while (created < count && nexus.AddRealmPortal())
            created++;

        if (created < count)
            user.SendError("There's no space for more realm portals in the Nexus.");
        user.SendInfo($"{created} realms created.");
    }
}

[Command("spawn15", CommandPermissionLevel.Admin)]
public class CreateManyRealmsCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        CreateRealmCommand.Create(user, 15);
    }
}

[Command("remove15", CommandPermissionLevel.Admin)]
public class CloseAllRealmsCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        foreach (var realm in RealmManager.GetOpenRealms().ToArray())
            realm.Oryx.Close();
        user.SendInfo("Closing all realms.");
    }
}

[Command("visit", CommandPermissionLevel.Moderator)]
public class VisitCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var name = args.Trim();
        if (name.Length == 0) {
            user.SendHelp("Usage: /visit (player)");
            return;
        }

        var target = RealmManager.FindUser(name);
        if (target is not { GameInfo.State: GameState.Playing }) {
            user.SendError($"{name} not found.");
            return;
        }

        var world = target.GameInfo.World;
        if (world == user.GameInfo.World)
            user.SendError($"{name} is already in this world.");
        else if (!world.CanEnter(user.GameInfo.Account))
            user.SendError($"You can't enter {world.DisplayName}.");
        else
            user.ReconnectTo(world);
    }
}

[Command("tppos", CommandPermissionLevel.Moderator)]
public class TeleportToPositionCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length != 2 || !int.TryParse(words[0], out var x) || !int.TryParse(words[1], out var y) ||
            !user.GameInfo.World.Map.Contains(x, y)) {
            user.SendError("Invalid coordinates! Usage: /tppos (x) (y)");
            return;
        }

        user.TeleportTo(new WorldPosData(x + 0.5f, y + 0.5f), true);
    }
}

[Command("tq", CommandPermissionLevel.Moderator)]
public class TeleportToQuestCommand : Command {
    private const int HERMIT_OFFSET = 6; // It's surrounded by water

    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var questId = world.PlayerProgress.Get(user.GameInfo.PlayerId).QuestId;
        ref var quest = ref world.Entities.Get(questId);
        if (quest.Id == EntityId.Null) {
            user.SendError("You don't have a quest.");
            return;
        }

        var pos = world.EntityStats.Get(questId).Pos;
        if (quest.Desc.ObjectId.Contains("Hermit"))
            pos = new WorldPosData(pos.X, pos.Y + HERMIT_OFFSET);

        user.TeleportTo(pos, true);
        user.SendInfo($"Teleported to {quest.Desc.DisplayName} ({(int)pos.X}, {(int)pos.Y})");
    }
}

[Command("gift", CommandPermissionLevel.Admin)]
public class GiftCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ', 2);
        if (words.Length < 2) {
            user.SendHelp("Usage: /gift (player) (item)");
            return;
        }

        var item = GiveCommand.FindItem(words[1]);
        if (item == null) {
            user.SendError($"Item {words[1]} does not exist.");
            return;
        }

        var target = RealmManager.FindUser(words[0]);
        var acc = target?.GameInfo.Account ?? DbClient.GetAccount(words[0]);
        if (acc == null) {
            user.SendError($"Player {words[0]} could not be found.");
            return;
        }

        Vault.AddGift(acc, new Item(item.Root));
        user.SendInfo($"You have gifted {acc.Name} - {item.DisplayName}.");
        if (target is { GameInfo.State: GameState.Playing })
            target.SendInfo($"You received a gift from {user.GameInfo.Account.Name}. Enjoy your {item.DisplayName}. " +
                            "It's in your vault, use /reloadvault from outside if you don't see it.");
    }
}

[Command("rename", CommandPermissionLevel.Admin)]
public class RenameCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length != 2) {
            user.SendHelp("Usage: /rename (player) (new name)");
            return;
        }

        var acc = ModerationUtils.FindTarget(user, words[0]);
        if (acc == null)
            return;

        var status = DbClient.RenameAccount(acc, words[1]);
        if (status != RenameStatus.Success) {
            user.SendError(status.GetDescription());
            return;
        }

        user.SendInfo($"{words[0]} is now called {acc.Name}.");
        var target = RealmManager.FindUser(acc.Id);
        if (target is not { GameInfo.State: GameState.Playing })
            return;

        target.GameInfo.World.EntityStats.Get(target.GameInfo.PlayerId).Set(StatType.Name, acc.Name);
        target.SendInfo($"Your name is now {acc.Name}. Use it the next time that you log in.");
    }
}

[Command("rank", CommandPermissionLevel.Admin)]
public class RankCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length != 2 || !Enum.TryParse<CommandPermissionLevel>(words[1], true, out var level) ||
            level is < CommandPermissionLevel.Player or > CommandPermissionLevel.Admin) {
            var ranks = Enum.GetValues<CommandPermissionLevel>().Select(i => $"{i} ({(int)i})");
            user.SendHelp($"Usage: /rank (player) (rank). Ranks: {string.Join(", ", ranks)}");
            return;
        }

        var acc = ModerationUtils.FindTarget(user, words[0]);
        if (acc == null)
            return;

        var ownAcc = user.GameInfo.Account;
        if (acc.Id == ownAcc.Id) { // There might not be anyone else to undo it
            user.SendError("You can't change your own rank.");
            return;
        }

        if ((int)level >= ownAcc.Rank && !ownAcc.IsAdmin) {
            user.SendError("You can only give ranks that are lower than yours.");
            return;
        }

        acc.Rank = (int)level;
        if (level < CommandPermissionLevel.Admin) // Otherwise they could still use everything
            acc.IsAdmin = false;
        _ = DbClient.SaveAccountAsync(acc);

        user.SendInfo($"{acc.Name} now has the rank {level}.");
        var target = RealmManager.FindUser(acc.Id);
        if (target is not { GameInfo.State: GameState.Playing })
            return;

        target.GameInfo.World.EntityStats.Get(target.GameInfo.PlayerId).Set(StatType.AccRank, acc.Rank);
        target.SendInfo($"Your rank is now {level}. Log in again to update the options of your client.");
    }
}

[Command("banip", CommandPermissionLevel.Admin)]
public class BanIpCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ', 2);
        if (words.Length < 2 || string.IsNullOrWhiteSpace(words[1])) {
            user.SendHelp("Usage: /banip (player) (reason). Use /unban to undo it");
            return;
        }

        var acc = ModerationUtils.FindTarget(user, words[0]);
        if (acc == null)
            return;

        var ip = RealmManager.FindUser(acc.Id)?.Network.IP ?? DbClient.GetRegisteredIp(acc);
        if (string.IsNullOrEmpty(ip)) {
            user.SendError("The player's IP is unknown.");
            return;
        }

        if (ip == user.Network.IP) {
            user.SendError("You have the same IP, you would be banned too.");
            return;
        }

        _ = DbClient.BanAccountAsync(acc, user.GameInfo.Account.Id, words[1], null, ip);
        foreach (var other in RealmManager.Users.Values)
            if (other.IsActive && other.Network.IP == ip && other.GameInfo.Account is not { IsAdmin: true })
                other.Kick("You have been banned.");

        user.SendInfo($"Banned {acc.Name} (both account and IP).");
    }
}

[Command("memory", CommandPermissionLevel.Developer)]
public class MemoryCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        using var process = Process.GetCurrentProcess();
        user.SendInfo($"Server is using: {process.WorkingSet64 / 1024f / 1024f:0.00} MB");
    }
}

[Command("deltatime", CommandPermissionLevel.Developer)]
public class DeltaTimeCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        user.GameInfo.ShowTickTime = !user.GameInfo.ShowTickTime;
    }
}
