#region

using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Common.Database;
using Common.Messaging;
using Common.Utilities;

#endregion

namespace AccountServer.Handlers.Char;

public class ListMembers : RequestHandler {
    public override string Path => "/char/list";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        var verify = DbClient.VerifyAccount(query["username"], query["password"], Guid.Empty);

        var acc = Common.Database.Models.Account.Guest;
        if (verify.Acc != null) {
            await IpcServer.WaitForSaveAsync(verify.Acc.Id);
            acc = DbClient.Accounts.FindById(verify.Acc.Id);
        }

        return acc.ToCharListXml(await IpcServer.GetPlayerCountAsync()).ToString();
    }
}