using Common.Database;
using Common.Database.Models;
using Common.Resources.World;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;

namespace GameServer.Game.Worlds.Logic;

public class GuildHall : World {
    public const string CONFIG_NAME = "Guild Hall";
    public const int MAX_LEVEL = 3;

    private static readonly Dictionary<int, GuildHall> _guildHalls = [];

    public readonly int GuildId;

    private GuildHall(Guild guild)
        : base(0, guild.Level, WorldLibrary.WorldConfigs[CONFIG_NAME]) { // There's a map for each level
        GuildId = guild.Id;
    }

    public static GuildHall GetInstance(User user) {
        var guildId = user.GameInfo.Account?.GuildId ?? 0;
        if (guildId == 0) {
            user.SendError("You're not in a guild.");
            return null;
        }

        if (_guildHalls.TryGetValue(guildId, out var ret))
            return ret;

        var guild = DbClient.Guilds.FindById(guildId);
        if (guild == null)
            return null;

        ret = _guildHalls[guildId] = new GuildHall(guild);
        RealmManager.AddWorld(ret);
        return ret;
    }

    // The next one to enter gets a new hall
    public static void Reload(int guildId) {
        if (_guildHalls.TryGetValue(guildId, out var guildHall))
            RealmManager.RemoveWorld(guildHall);
    }

    public override void OnRemoved() {
        _guildHalls.Remove(GuildId);
    }

    public override bool CanEnter(Account acc) {
        return acc.GuildId == GuildId || acc.IsAdmin;
    }
}
