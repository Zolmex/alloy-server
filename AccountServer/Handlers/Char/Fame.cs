#region

using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using Common.Database;
using Common.Messaging;
using Common.Utilities;

#endregion

namespace AccountServer.Handlers.Char;

public class Fame : RequestHandler {
    public override string Path => "/char/fame";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        // No login needed, anyone can see the legends
        if (!int.TryParse(query["accountId"], out var accId) || !int.TryParse(query["charId"], out var charId))
            return WriteError("An account Id and a character Id are required");

        await IpcServer.WaitForSaveAsync(accId); // They could have just died

        var death = DbClient.GetDeathRecord(accId, charId);
        var acc = death == null ? null : DbClient.Accounts.FindById(accId);
        var chr = acc?.Characters.FirstOrDefault(c => c.CharId == charId);
        if (chr == null)
            return WriteError("No death info available");

        return death.ToFameXml(acc, chr).ToString();
    }
}