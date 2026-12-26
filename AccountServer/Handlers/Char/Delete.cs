#region

using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Common;
using Common.Database;
using Common.Messaging;
using Common.Utilities;

#endregion

namespace AccountServer.Handlers.Char;

public class Delete : RequestHandler {
    public override string Path => "/char/delete";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        var verify = DbClient.VerifyAccount(query["username"], query["password"], Guid.Empty);
        
        var acc = verify.Acc;
        var status = verify.Status;
        if (acc == null)
            return WriteError(status.GetDescription());
        
        if (!int.TryParse(query["charId"], out var charId))
            return WriteError("A character Id is required to delete the character");
        
        var deleteStatus = await IpcServer.ChangeInGameAsync(server => server.DeleteCharacter(acc.Id, charId)) ??
                           await DbClient.DeleteCharacterAsync(DbClient.Accounts.FindById(acc.Id), charId); // Could have just been saved
        if (deleteStatus != DeleteCharStatus.Success)
            return WriteError(deleteStatus.GetDescription());

        return WriteSuccess();
    }
}