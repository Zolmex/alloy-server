using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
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

        var words = args.Split(' ');
        var hasCount = int.TryParse(words[0], out var count);
        count = hasCount ? Math.Clamp(count, 1, MAX_COUNT) : 1;

        var desc = XmlLibrary.Id2Object(string.Join(' ', hasCount ? words.Skip(1) : words), false);
        if (desc == null) {
            user.SendError("null object desc");
            return;
        }

        if (desc.Player) {
            user.SendError("Can't spawn this entity");
            return;
        }

        user.SendInfo($"Spawning <{count}> <{desc.DisplayId}> in 2 seconds");

        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        world.AddTimedAction(2000, w => {
            for (var i = 0; i < count; i++) {
                var entity = new Entity(desc.ObjectType);
                ref var en = ref w.EnterWorld(ref entity);
                en.Move(w, pos.X, pos.Y);
                w.EntityStats.Get(en.Id).Flags.Set((int)EntityFlags.Spawned); // No XP from these
            }
        });
    }
}

[Command("clearspawn", CommandPermissionLevel.Creative)]
public class ClearspawnCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        var count = 0;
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
        ref var conditions = ref user.GameInfo.World.EntityConditions.Get(user.GameInfo.PlayerId);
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
        if (int.TryParse(args, out var amount))
            user.GameInfo.World.Heal(user.GameInfo.PlayerId, amount);
        else
            user.SendError("Usage: /heal {amount}");
    }
}

[Command("die", CommandPermissionLevel.Creative)]
public class DieCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var playerId = user.GameInfo.PlayerId;
        user.SendPacket(new Notification(playerId, "LOLOLOLOL DYING IN 1 SECOND LOLOLOLOL", 0xFF0000));
        user.GameInfo.World.AddTimedAction(1000, w => w.KillPlayer(playerId, "themselves"));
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

        ref var stats = ref user.GameInfo.World.EntityStats.Get(user.GameInfo.PlayerId);
        stats.Set(type, amount + stats.GetBonus(type)); // The base value is saved with the character
        user.SendInfo($"Set {type} to {amount}");
    }
}

[Command("drop", CommandPermissionLevel.Creative)]
public class DropCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var item = XmlLibrary.Id2Item(args);
        if (item == null) {
            user.SendError($"Item {args} does not exist.");
            return;
        }

        var world = user.GameInfo.World;
        var pos = world.EntityStats.Get(user.GameInfo.PlayerId).Pos;
        world.SpawnBag(InventoryUtils.GetBagIdFromType(BagType.Pink), pos, [new Item(item.Root)],
            user.GameInfo.Account.Id);
    }
}

[Command("give", CommandPermissionLevel.Creative)]
public class GiveCommand : Command {
    public override async Task ExecuteAsync(User user, string args) {
        var item = XmlLibrary.Id2Item(args);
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
