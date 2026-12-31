using Common.Resources.World;
using Common.Resources.Xml;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;
using GameServer.Utilities;

namespace GameServer.Game.Chat.Commands;

[Command("link", CommandPermissionLevel.Creative)]
public class LinkCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        if (!CanLink(user))
            return;

        var nexus = (Nexus)RealmManager.Worlds[World.NEXUS_ID];
        if (nexus.HasPortalTo(world))
            user.SendError("There's already a portal to this world in the Nexus.");
        else if (!nexus.AddPortal(world))
            user.SendError("There's no space for more portals in the Nexus.");
        else
            ChatManager.ServerInfo($"A portal to {world.DisplayName} has opened up in the Nexus.");
    }

    public static bool CanLink(User user) {
        var world = user.GameInfo.World;
        if (world is Nexus or Vault or GuildHall or Realm) { // Realms take care of their own portals
            user.SendError("You can't do that in this world.");
            return false;
        }

        if (world is TestWorld || CommandManager.IsAuthorized(user.GameInfo.Account, CommandPermissionLevel.Moderator))
            return true;

        user.SendError("Can only use this command in a test world.");
        return false;
    }
}

[Command("unlink", CommandPermissionLevel.Creative)]
public class UnlinkCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (!LinkCommand.CanLink(user))
            return;

        if (((Nexus)RealmManager.Worlds[World.NEXUS_ID]).RemovePortal(user.GameInfo.World))
            user.SendInfo("Portal removed.");
        else
            user.SendError("There's no portal to this world in the Nexus.");
    }
}

[Command("warg", CommandPermissionLevel.Moderator)]
public class WargCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var name = args.Trim();
        if (name.Length == 0) {
            user.SendHelp("Usage: /warg (name of any mob or object). Use /self to go back to yourself");
            return;
        }

        var world = user.GameInfo.World;
        var mobId = FindMob(world, world.EntityStats.Get(user.GameInfo.PlayerId).Pos, name);
        if (mobId == EntityId.Null) {
            user.SendError($"There's no {name} that you can control in this world.");
            return;
        }

        world.Focuses.Control(user, mobId);
        user.SendInfo($"You're now controlling {world.Entities.Get(mobId).Desc.DisplayName}. " +
                      "It says everything you write, use /self to go back to yourself.");
    }

    // The nearest one, of any type. The ones with that exact name go before the ones that only have it as a part of theirs
    private static EntityId FindMob(World world, WorldPosData pos, string name) {
        var ret = EntityId.Null;
        var bestIsExact = false;
        var bestDist = float.MaxValue;
        foreach (ref var en in world.Entities) {
            if (en.Type == EntityType.Player) // Their own client moves them
                continue;

            var isExact = en.Desc.ObjectId.EqualsIgnoreCase(name) || en.Desc.DisplayName.EqualsIgnoreCase(name);
            if (!isExact && (bestIsExact || !en.Desc.ObjectId.Contains(name, StringComparison.OrdinalIgnoreCase)))
                continue;

            var dist = world.EntityStats.Get(en.Id).DistSqr(pos.X, pos.Y);
            if (isExact == bestIsExact && dist >= bestDist)
                continue;

            if (world.EntityCombat.Get(en.Id).Killed || world.Focuses.IsControlled(en.Id))
                continue;

            ret = en.Id;
            bestIsExact = isExact;
            bestDist = dist;
        }

        return ret;
    }
}

[Command("spectate", CommandPermissionLevel.Player)]
public class SpectateCommand : Command {
    private const float ENEMY_RADIUS_SQR = 8f * 8f;

    public override async Task ExecuteAsync(User user, string args) {
        var name = args.Trim();
        if (name.Length == 0) {
            user.SendHelp("Usage: /spectate (player). Use /self to go back to yourself");
            return;
        }

        var world = user.GameInfo.World;
        var playerId = user.GameInfo.PlayerId;
        var (targetId, target) = world.Users.FirstOrDefault(i =>
            i.Key != playerId && !world.IsHidden(i.Key) && i.Value.GameInfo.Account.Name.EqualsIgnoreCase(name));
        if (target == null) {
            user.SendError($"{name} not found, you have to be in the same world.");
            return;
        }

        // Can't be used to get out of a fight
        if (!world.Focuses.IsActive(playerId) &&
            !CommandManager.IsAuthorized(user.GameInfo.Account, CommandPermissionLevel.Moderator) &&
            HasEnemiesNearby(world, playerId)) {
            user.SendError("You can't do that with enemies nearby.");
            return;
        }

        world.Focuses.Spectate(user, targetId);
        user.SendInfo($"You're now spectating {target.GameInfo.Account.Name}. Use /self to go back to yourself.");
    }

    private static bool HasEnemiesNearby(World world, EntityId playerId) {
        foreach (var en in world.Map.GetEntitiesWithin(world.EntityStats.Get(playerId).Pos, ENEMY_RADIUS_SQR))
            if (en.Type == EntityType.Enemy)
                return true;
        return false;
    }
}

[Command("self", CommandPermissionLevel.Player)]
public class SelfCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (!user.GameInfo.World.Focuses.Stop(user.GameInfo.PlayerId))
            user.SendError("You aren't spectating or controlling anything.");
    }
}

[Command("music", CommandPermissionLevel.Moderator)]
public class MusicCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var songs = WorldLibrary.WorldConfigs.Values
            .Select(i => i.Music)
            .Where(i => !string.IsNullOrEmpty(i))
            .Distinct()
            .Order()
            .ToArray();
        var name = args.Trim();
        if (name.Length == 0) {
            user.SendHelp("Usage: /music (song, or reset to go back to the usual one)");
            user.SendInfo($"Songs: {string.Join(", ", songs)}. Any other file that clients have in their music folder works too.");
            return;
        }

        // The names of files can be case sensitive
        var song = name.EqualsIgnoreCase("reset")
            ? world.Config.Music
            : songs.FirstOrDefault(i => i.EqualsIgnoreCase(name)) ?? name;
        world.SetMusic(song);
        ChatManager.WorldInfo(world, $"The music was changed to {song}.");
    }
}

[Command("quake", CommandPermissionLevel.Moderator)]
public class QuakeCommand : Command {
    private const int DELAY_MS = 5000;

    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var name = args.Trim();
        if (name.Length == 0) {
            user.SendHelp("Usage: /quake (world name or id)");
            return;
        }

        if (world is Nexus) {
            user.SendError("You can't send everyone out of the Nexus.");
            return;
        }

        var target = ReconnectCommand.FindWorld(user, name);
        if (target == null || target.Deleted || target == world) {
            user.SendError($"World {name} not found.");
            ReconnectCommand.SendWorldList(user);
            return;
        }

        if (!world.Users.Values.Any(i => target.CanEnter(i.GameInfo.Account))) {
            user.SendError($"Nobody here can enter {target.DisplayName}.");
            return;
        }

        world.Shake();
        world.AddTimedAction(DELAY_MS, w => {
            foreach (var other in w.Users.Values)
                if (target.CanEnter(other.GameInfo.Account))
                    other.ReconnectTo(target);
        });
    }
}

[Command("oryxsay", CommandPermissionLevel.Moderator, "osay")]
public class OryxSayCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrWhiteSpace(args))
            user.SendHelp("Usage: /oryxsay (text)");
        else
            ChatManager.Oryx(user.GameInfo.World, args);
    }
}

// Any skin of the player's class, even without owning it
[Command("reskin", CommandPermissionLevel.Creative)]
public class ReskinCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var info = user.GameInfo;
        var name = args.Trim();
        ushort skinType = 0;
        if (!name.EqualsIgnoreCase("reset")) {
            var skins = XmlLibrary.SkinDescs.Values
                .Where(i => i.PlayerClassType == info.Char.ObjectType)
                .OrderBy(i => i.Id)
                .ToArray();
            var skin = name.Length == 0
                ? null
                : skins.FirstOrDefault(i => i.Id.EqualsIgnoreCase(name)) ??
                  skins.FirstOrDefault(i => i.Id.Contains(name, StringComparison.OrdinalIgnoreCase));
            if (skin == null) {
                user.SendHelp("Usage: /reskin (skin name, or reset to go back to the default one)");
                user.SendInfo($"Skins: {string.Join(", ", skins.Select(i => i.Id))}");
                return;
            }

            skinType = skin.Type;
        }

        info.Char.SkinType = skinType;
        info.World.UpdateSkin(info.PlayerId);
    }
}

[Command("lefttomax", CommandPermissionLevel.Player)]
public class LeftToMaxCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var info = user.GameInfo;
        var left = new List<string>();
        foreach (var (stat, desc) in XmlLibrary.PlayerDescs[info.Char.ObjectType].Stats) {
            var amount = desc.MaxValue - info.World.EntityStats.Get(info.PlayerId).GetBase(stat);
            if (amount > 0)
                left.Add($"{stat}: {amount}");
        }

        user.SendInfo(left.Count == 0 ? "All of your stats are maxed." : $"Left to max: {string.Join(", ", left)}");
    }
}
