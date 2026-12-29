#region

using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Common;
using Common.Database;
using Common.Messaging;
using Common.Utilities;

#endregion

namespace AccountServer.Handlers.Account;

public class ChangeName : RequestHandler {
    public override string Path => "/account/changeName";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        var verify = DbClient.VerifyAccount(query["username"], query["password"], Guid.Empty);

        var acc = verify.Acc;
        var status = verify.Status;
        if (acc == null)
            return WriteError(status.GetDescription());

        var newName = query["newName"];
        var renameStatus = await IpcServer.ChangeInGameAsync(server => server.ChangeName(acc.Id, newName)) ??
                           await DbClient.BuyNameAsync(DbClient.Accounts.FindById(acc.Id), newName); // Could have just been saved
        if (renameStatus != RenameStatus.Success)
            return WriteError(renameStatus.GetDescription());

        return WriteSuccess();
    }
}
