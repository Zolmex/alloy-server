using Common;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Chat.Commands;

[Command("realm", CommandPermissionLevel.Player)]
public class RealmCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var realm = RealmManager.GetOpenRealms().ToArray().RandomElement();
        if (realm == null)
            user.SendError("No realms available");
        else if (user.GameInfo.World is Realm)
            user.SendError("You're already in a realm.");
        else
            user.ReconnectTo(realm);
    }
}

[Command("vault", CommandPermissionLevel.Player)]
public class VaultCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (user.GameInfo.World is Vault)
            user.SendError("You're already in your vault.");
        else
            user.ReconnectTo(Vault.GetInstance(user));
    }
}

[Command("reloadvault", CommandPermissionLevel.Player)]
public class ReloadVaultCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        Vault.Reload(user);
    }
}

[Command("glands", CommandPermissionLevel.Player, "godlands")]
public class GodlandsCommand : Command {
    private static readonly WorldPosData[] _positions = [new(1512, 1048), new(983, 985), new(808, 992)]; // One per map

    public override async Task ExecuteAsync(User user, string args) {
        if (user.GameInfo.World is not Realm realm || realm.MapId >= _positions.Length)
            return;

        if (!user.TeleportTo(_positions[realm.MapId]))
            user.SendError($"Wait {user.GetTeleportCooldown() / 1000 + 1} seconds");
    }
}

[Command("gotoEvent", CommandPermissionLevel.Creative)]
public class GotoEventCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (user.GameInfo.World is not Realm realm) {
            user.SendError("You can only use this command in the realm");
            return;
        }

        ref var stats = ref realm.EntityStats.Get(realm.Oryx.ActiveEvent);
        if (stats.Id == EntityId.Null) {
            user.SendError("There is no event alive at the moment.");
            return;
        }

        foreach (var target in CommandManager.GetTargets(user, args))
            if (target.GameInfo.World == realm)
                target.TeleportTo(stats.Pos, true);
    }
}

[Command("recon", CommandPermissionLevel.Creative)]
public class ReconnectCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ', 2);
        if (words.Length < 2) {
            user.SendHelp("Usage: /recon (self/nearby/all/server) (world name or id)");
            SendWorldList(user);
            return;
        }

        var world = FindWorld(user, words[1]);
        if (world == null || world.Deleted) {
            user.SendError($"World {words[1]} not found.");
            return;
        }

        foreach (var target in CommandManager.GetTargets(user, words[0]))
            if (world.CanEnter(target.GameInfo.Account))
                target.ReconnectTo(world);
    }

    // By name or id. Creates it if there isn't any with that name
    public static World FindWorld(User user, string name) {
        if (int.TryParse(name, out var worldId))
            return RealmManager.Worlds.GetValueOrDefault(worldId);

        return RealmManager.Worlds.Values.FirstOrDefault(i => i.DisplayName.EqualsIgnoreCase(name)) ??
               CreateWorld(name, user);
    }

    public static void SendWorldList(User user) {
        var names = WorldLibrary.WorldConfigs.Values
            .Where(i => CanCreate(i) && !i.Setpiece)
            .Select(i => i.DisplayName ?? i.Name)
            .Distinct() // They're in there by both of their names
            .Order();
        user.SendInfo($"Worlds: {string.Join(", ", names)}");

        var active = RealmManager.Worlds.Values
            .Where(i => !i.Deleted)
            .OrderBy(i => i.Id)
            .Select(i => $"{i.DisplayName} (id {i.Id}, {i.Users.Count} players)");
        user.SendInfo($"Active: {string.Join(", ", active)}");
    }

    private static bool CanCreate(WorldConfig config) {
        return config.Name is not ("Realm" or "Test");
    }

    private static World CreateWorld(string name, User user) {
        if (!WorldLibrary.WorldConfigs.TryGetValue(name, out var config) || !CanCreate(config))
            return null;
        return RealmManager.GetWorld(config, user);
    }
}

[Command("setpiece", CommandPermissionLevel.Creative)]
public class SetpieceCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        if (world is not TestWorld &&
            !CommandManager.IsAuthorized(user.GameInfo.Account, CommandPermissionLevel.Moderator)) {
            user.SendError("Can only use this command in a test world.");
            return;
        }

        var words = args.Split(' ');
        var mapIndex = 0;
        if (words[0].Length == 0 || (words.Length > 1 && !int.TryParse(words[1], out mapIndex))) {
            user.SendHelp("Usage: /setpiece (setpiece name) (map index, default 0)");
            user.SendInfo($"Setpieces: {string.Join(", ", WorldLibrary.MapDatas.Keys.Order())}");
            return;
        }

        if (!WorldLibrary.MapDatas.TryGetValue(words[0], out var maps) || maps == null || mapIndex < 0 ||
            mapIndex >= maps.Length) {
            user.SendError($"Invalid setpiece: {args}");
            return;
        }

        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        world.Map.SpawnSetPiece(words[0], (int)pos.X, (int)pos.Y, mapIndex, true);
    }
}

[Command("closerealm", CommandPermissionLevel.Moderator, "cr")]
public class CloseRealmCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (user.GameInfo.World is not Realm realm) {
            user.SendError("This command can only be executed in a realm!");
            return;
        }

        realm.Oryx.Close();
        user.SendInfo("Realm closed!");
    }
}

[Command("chunk", CommandPermissionLevel.Developer)]
public class ChunkCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        var chunk = world.Map.GetChunk((int)pos.X, (int)pos.Y);
        user.SendInfo($"CX: {(int)pos.X / Chunk.CHUNK_SIZE}; CY: {(int)pos.Y / Chunk.CHUNK_SIZE}; " +
                      $"Players: {chunk.Players?.Count ?? 0}; Entities: {chunk.Entities.Count}; Scenery: {chunk.Scenery.Count}");
    }
}
