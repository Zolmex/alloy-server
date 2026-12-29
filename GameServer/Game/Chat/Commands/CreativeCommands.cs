using System.Text.Json;
using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds.Logic;
using GameServer.Utilities;

namespace GameServer.Game.Chat.Commands;

[Command("spawn", CommandPermissionLevel.Creative)]
public class SpawnCommand : Command {
    private const int MAX_COUNT = 500;

    public override async Task ExecuteAsync(User user, string args) {
        if (string.IsNullOrWhiteSpace(args)) {
            user.SendHelp("/spawn <count> <entity>");
            return;
        }

        if (user.GameInfo.World is not TestWorld &&
            !CommandManager.IsAuthorized(user.GameInfo.Account, CommandPermissionLevel.Moderator)) {
            user.SendError("Can only use this command in a test world.");
            return;
        }

        if (args.TrimStart().StartsWith('{')) {
            SpawnFromJson(user, args);
            return;
        }

        var words = args.Split(' ');
        var hasCount = int.TryParse(words[0], out var count);
        count = hasCount ? Math.Clamp(count, 1, MAX_COUNT) : 1;

        var desc = FindObject(string.Join(' ', hasCount ? words.Skip(1) : words));
        if (desc == null) {
            user.SendError("Unknown entity");
            return;
        }

        user.SendInfo($"Spawning <{count}> <{desc.DisplayId}> in 2 seconds");

        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        world.AddTimedAction(2000, w => {
            for (var i = 0; i < count; i++) {
                var entity = new Entity(desc.ObjectType);
                ref var en = ref w.EnterWorld(ref entity);
                en.Init(w, pos); // Static ones also block their tile
                w.EntityStats.Get(en.Id).Flags.Set((int)EntityFlags.Spawned); // No XP from these
            }
        });
    }

    // When there's no exact match, the strongest one that has the text in its name
    private static ObjectDesc FindObject(string name) {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        var desc = XmlLibrary.Id2Object(name, false);
        if (desc == null)
            desc = XmlLibrary.ObjectDescs.Values
                .Where(i => !i.Player && i.ObjectId.Contains(name, StringComparison.OrdinalIgnoreCase))
                .MaxBy(i => i.MaxHP);
        return desc is { Player: false } ? desc : null;
    }

    // {"notif": "text", "spawns": [{"name": "Pirate", "count": 2, "hp": 500, "size": 150, "x": [10, 12], "y": [10, 10]}]}
    private record SpawnList(string Notif, SpawnEntry[] Spawns);

    private record SpawnEntry(string Name, int? Hp, int? Size, int? Count, int[] X, int[] Y);

    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    private static void SpawnFromJson(User user, string json) {
        SpawnList list;
        try {
            list = JsonSerializer.Deserialize<SpawnList>(json, _jsonOptions);
        }
        catch (JsonException) {
            user.SendError("JSON not formatted correctly");
            return;
        }

        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        foreach (var spawn in list.Spawns ?? []) {
            var desc = FindObject(spawn?.Name);
            if (desc == null) {
                user.SendError($"Unknown entity: {spawn?.Name}");
                return;
            }

            var count = Math.Clamp(spawn.Count ?? 1, 1, MAX_COUNT);
            for (var i = 0; i < count; i++) {
                var x = i < spawn.X?.Length ? spawn.X[i] : pos.X;
                var y = i < spawn.Y?.Length ? spawn.Y[i] : pos.Y;
                if (!world.Map.Contains((int)x, (int)y))
                    continue;

                var entity = new Entity(desc.ObjectType);
                ref var en = ref world.EnterWorld(ref entity);
                en.Init(world, new WorldPosData(x, y));
                ref var stats = ref world.EntityStats.Get(en.Id);
                stats.Flags.Set((int)EntityFlags.Spawned);
                if (spawn.Hp > 0) {
                    stats.Set(StatType.MaxHP, spawn.Hp.Value);
                    stats.Set(StatType.HP, spawn.Hp.Value);
                }

                if (spawn.Size is >= 25 and <= 500)
                    stats.Set(StatType.Size, spawn.Size.Value);
            }
        }

        if (list.Notif != null)
            foreach (var other in world.Map.GetUsersWithin(pos, PlayerSightManager.SIGHT_RADIUS_SQR))
                other.SendPacket(new Notification(user.GameInfo.PlayerId, list.Notif, 0xFF0000));
    }
}

[Command("clearspawn", CommandPermissionLevel.Creative, "cs")]
public class ClearspawnCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        var count = 0;
        if (string.IsNullOrWhiteSpace(args)) { // Everything in the world
            foreach (ref var stats in world.EntityStats)
                if (stats.Flags.IsSet((int)EntityFlags.Spawned)) {
                    world.LeaveWorld(stats.Id);
                    count++;
                }

            user.SendInfo($"Cleared {count} spawned entities");
            return;
        }

        foreach (var id in world.Map.GetEntitiesByName(pos, args, 32f * 32f)) {
            if (!world.EntityStats.Get(id).Flags.IsSet((int)EntityFlags.Spawned))
                continue;

            world.LeaveWorld(id);
            count++;
        }

        user.SendInfo($"Cleared {count} {args}");
    }
}

[Command("eff", CommandPermissionLevel.Creative)]
public class EffCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (!Enum.TryParse<ConditionEffectIndex>(args, true, out var eff) || !Enum.IsDefined(eff)) {
            user.SendError($"Invalid effect: {args}");
            return;
        }

        Toggle(user, eff);
    }

    public static void Toggle(User user, ConditionEffectIndex eff) {
        var world = user.GameInfo.World;
        ref var conditions = ref world.EntityConditions.Get(world.Focuses.GetBody(user.GameInfo.PlayerId));
        if (conditions.Id == EntityId.Null)
            return;

        if (conditions.Has(eff))
            conditions.Remove(eff);
        else
            conditions.Apply(eff, -1);
    }
}

[Command("god", CommandPermissionLevel.Creative)]
public class GodCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        EffCommand.Toggle(user, ConditionEffectIndex.Invincible);
    }
}

[Command("heal", CommandPermissionLevel.Creative)]
public class HealCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        if (int.TryParse(args, out var amount))
            world.Heal(world.Focuses.GetBody(user.GameInfo.PlayerId), amount);
        else
            user.SendError("Usage: /heal {amount}");
    }
}

[Command("die", CommandPermissionLevel.Creative)]
public class DieCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var playerId = user.GameInfo.PlayerId;
        var bodyId = user.GameInfo.World.Focuses.GetBody(playerId);
        user.SendPacket(new Notification(bodyId, "LOLOLOLOL DYING IN 1 SECOND LOLOLOLOL", 0xFF0000));
        user.GameInfo.World.AddTimedAction(1000, w => {
            ref var combat = ref w.EntityCombat.Get(bodyId);
            if (bodyId == playerId)
                w.KillPlayer(playerId, "themselves");
            else if (combat.Id != EntityId.Null)
                combat.Kill();
            else // Can't be killed
                w.LeaveWorld(bodyId);
        });
    }
}

[Command("level", CommandPermissionLevel.Creative)]
public class LevelCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (!int.TryParse(args, out var levels)) {
            user.SendInfo("Usage: /level (increases level by amount by giving xp)");
            return;
        }

        var info = user.GameInfo;
        for (var i = 0; i < Math.Min(levels, ProgressExtensions.LEVEL_CAP); i++) {
            var xp = info.World.EntityStats.Get(info.PlayerId).GetInt(StatType.NextLevelXp);
            user.GainXp(xp);
            user.SendInfo($"Given {xp} xp.");
        }
    }
}

[Command("xp", CommandPermissionLevel.Creative)]
public class XpCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        if (!int.TryParse(args, out var xp) || xp <= 0) {
            user.SendInfo("Usage: /xp (amount)");
            return;
        }

        user.GainXp(xp);
        user.SendInfo($"Given {xp} xp.");
    }
}

[Command("setstat", CommandPermissionLevel.Creative)]
public class SetStatCommand : Command {
    private static readonly StatType[] _allowed = [
        StatType.MaxHP, StatType.HP, StatType.MaxMP, StatType.MP, StatType.Attack, StatType.Defense, StatType.Speed,
        StatType.Dexterity, StatType.Vitality, StatType.Wisdom
    ];

    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ');
        if (words.Length != 2 || !int.TryParse(words[1], out var amount) || amount <= 0) {
            user.SendInfo("Usage: /setstat {statname} {value}");
            return;
        }

        var type = EnumUtils.TextToStatType(words[0]);
        if (!_allowed.Contains(type) && !Enum.TryParse(words[0], true, out type) || !_allowed.Contains(type)) {
            user.SendInfo("Invalid Stat Type!");
            return;
        }

        var world = user.GameInfo.World;
        ref var stats = ref world.EntityStats.Get(world.Focuses.GetBody(user.GameInfo.PlayerId));
        stats.Set(type, amount + stats.GetBonus(type)); // The base value is saved with the character
        user.SendInfo($"Set {type} to {amount}");
    }
}

[Command("max", CommandPermissionLevel.Creative)]
public class MaxCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var info = user.GameInfo;
        ref var stats = ref info.World.EntityStats.Get(info.PlayerId);
        foreach (var (stat, desc) in XmlLibrary.PlayerDescs[info.Char.ObjectType].Stats)
            stats.Set(stat, desc.MaxValue + stats.GetBonus(stat));

        user.BoostToLevel(20);
        stats.Set(StatType.HP, stats.GetInt(StatType.MaxHP));
        stats.Set(StatType.MP, stats.GetInt(StatType.MaxMP));
        user.SendInfo("Your stats have been maxed.");
    }
}

[Command("drop", CommandPermissionLevel.Creative)]
public class DropCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var item = GiveCommand.FindItem(args);
        if (item == null) {
            user.SendError($"Item {args} does not exist.");
            return;
        }

        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        world.SpawnDropBag(pos, new Item(item.Root), user.GameInfo.Account.Id);
    }
}

[Command("give", CommandPermissionLevel.Creative)]
public class GiveCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var item = FindItem(args);
        if (item == null) {
            user.SendError($"Item {args} does not exist.");
            return;
        }

        ref var inv = ref user.GameInfo.World.EntityInventories.Get(user.GameInfo.PlayerId);
        var slot = inv.GetFreeSlot();
        if (slot == -1) {
            user.SendError("Not enough space in inventory.");
            return;
        }

        inv.SetItem(slot, new Item(item.Root));
    }

    // By id or by the name shown in the game
    public static Item FindItem(string name) {
        return XmlLibrary.Id2Item(name) ??
               XmlLibrary.ItemDescs.Values.FirstOrDefault(i => i.DisplayName.EqualsIgnoreCase(name));
    }
}

[Command("mod", CommandPermissionLevel.Creative)]
public class ModifyCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var words = args.Split(' ');
        if (words.Length != 3 || !int.TryParse(words[0], out var slot) ||
            !Enum.TryParse<ItemField>(words[1], true, out var field)) {
            user.SendHelp("Usage: /mod (slot) (item field) (value)");
            return;
        }

        ref var inv = ref user.GameInfo.World.EntityInventories.Get(user.GameInfo.PlayerId);
        var item = inv[slot];
        if (item == null)
            return;

        item.UpdateField((byte)field, words[2]);
        inv.UpdateSlot(slot);
    }
}
