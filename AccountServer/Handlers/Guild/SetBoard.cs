#region

using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Common;
using Common.Database;

#endregion

namespace AccountServer.Handlers.Guild;

public class SetBoard : RequestHandler {
    private const int MaxLength = 4000; // Same as the client

    public override string Path => "/guild/setBoard";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        var board = query["board"];
        if (board == null || board.Length > MaxLength)
            return WriteError("Invalid board text.");

        var acc = DbClient.VerifyAccount(query["username"], query["password"], Guid.Empty).Acc;
        if (acc == null)
            return WriteError("Invalid account credentials.");

        var guild = DbClient.Guilds.FindById(acc.GuildId);
        if (guild == null)
            return WriteError("Invalid guild id.");

        if (acc.GuildRank < (int)GuildRank.Officer)
            return WriteError("Only officers can change the board.");

        guild.GuildBoard = board;
        await DbClient.FlushAsync(guild);

        return guild.GuildBoard;
    }
}
