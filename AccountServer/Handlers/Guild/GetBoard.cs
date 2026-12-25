#region

using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Common.Database;

#endregion

namespace AccountServer.Handlers.Guild;

public class GetBoard : RequestHandler {
    public override string Path => "/guild/getBoard";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        var acc = DbClient.VerifyAccount(query["username"], query["password"], Guid.Empty).Acc;
        if (acc == null)
            return WriteError("Invalid account credentials.");

        var guild = DbClient.Guilds.FindById(acc.GuildId);
        if (guild == null)
            return WriteError("Invalid guild id.");

        return guild.GuildBoard ?? "";
    }
}
