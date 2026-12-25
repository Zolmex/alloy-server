using Common.Database.Models;
using GameServer.Game.Entities.Systems;
using System.Reflection;
using Common.Utilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;

namespace GameServer.Game.Chat.Commands;

public static class CommandManager {
    private static readonly Dictionary<string, Command> _commands = new();
    private static Logger _log;

    public static void Load() {
        _log = new Logger(typeof(CommandManager));

        var types = Assembly.GetExecutingAssembly().GetTypes();
        for (var i = 0; i < types.Length; i++) {
            var type = types[i];
            if (!type.IsAbstract && type.IsSubclassOf(typeof(Command))) {
                var cmd = (Command)Activator.CreateInstance(type);
                var commandAttribute = Attribute.GetCustomAttribute(type, typeof(CommandAttribute)) as CommandAttribute;
                cmd.PermissionLevel = commandAttribute.PermissionLevel;
                _commands.Add($"/{commandAttribute.Command.ToLower()}", cmd);

                if (commandAttribute.Aliases is null)
                    continue;

                foreach (var alias in commandAttribute.Aliases)
                    if (!_commands.TryAdd($"/{alias.ToLower()}", cmd))
                        _log.Error($"Conflict: alias '{alias}' already exists.");
            }
        }
    }

    public static void ExecuteCommand(User user, string name, string args) {
        if (!_commands.TryGetValue(name.ToLower(), out var cmd)) {
            user.SendError($"Command not found: {name}");
            return;
        }

        if (!IsAuthorized(user.GameInfo.Account, cmd.PermissionLevel)) {
            user.SendError("You're not authorized to use this command.");
            return;
        }

        _ = RunAsync(cmd, user, name, args);
    }

    private static async Task RunAsync(Command cmd, User user, string name, string args) {
        try {
            await cmd.ExecuteAsync(user, args ?? "");
        }
        catch (Exception ex) {
            _log.Error($"Command {name} failed: {ex}");
            user.SendError("Command failed.");
        }
    }

    public static bool IsAuthorized(Account acc, CommandPermissionLevel level) {
        return acc.IsAdmin || acc.Rank >= (int)level;
    }

    // Resolves who a command is for: self, nearby, all (this world) or server
    public static List<User> GetTargets(User user, string selector) {
        var world = user.GameInfo.World;
        if (IsAuthorized(user.GameInfo.Account, CommandPermissionLevel.Moderator))
            switch (selector) {
                case "nearby":
                    return world.Map.GetUsersWithin(world.EntityStats.Get(user.GameInfo.PlayerId).Pos,
                        PlayerSightManager.SIGHT_RADIUS_SQR).ToList();
                case "all":
                    return world.Users.Values.ToList();
                case "server" when IsAuthorized(user.GameInfo.Account, CommandPermissionLevel.Admin):
                    return RealmManager.Users.Values.Where(i => i.GameInfo.State == GameState.Playing).ToList();
            }

        return [user];
    }

    public static IEnumerable<string> GetCommandList(Account acc) {
        foreach (var kvp in _commands) {
            if (!IsAuthorized(acc, kvp.Value.PermissionLevel))
                continue;
            yield return kvp.Key;
        }
    }
}