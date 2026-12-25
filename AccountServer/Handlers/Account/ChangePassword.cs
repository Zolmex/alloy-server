#region

using System;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Common;
using Common.Database;
using Common.Utilities;

#endregion

namespace AccountServer.Handlers.Account;

public class ChangePassword : RequestHandler {
    public override string Path => "/account/changePassword";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        var verify = DbClient.VerifyAccount(query["username"], query["password"], Guid.Empty);

        var acc = verify.Acc;
        var status = verify.Status;
        if (acc == null)
            return WriteError(status.GetDescription());

        var newPassword = query["newPassword"];
        if (!DbClient.IsValidPassword(newPassword))
            return WriteError(RegisterStatus.InvalidPassword.GetDescription());

        if (!await DbClient.ChangePasswordAsync(acc, newPassword))
            return WriteError("Internal server error.");

        return WriteSuccess();
    }
}
