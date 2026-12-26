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

public class PurchaseSkin : RequestHandler {
    public override string Path => "/account/purchaseSkin";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        var verify = DbClient.VerifyAccount(query["username"], query["password"], Guid.Empty);

        var acc = verify.Acc;
        var status = verify.Status;
        if (acc == null)
            return WriteError(status.GetDescription());

        if (!ushort.TryParse(query["skinType"], out var skinType))
            return WriteError(BuyStatus.InvalidSkin.GetDescription());

        var buyStatus = await IpcServer.ChangeInGameAsync(server => server.BuySkin(acc.Id, skinType)) ??
                        await DbClient.BuySkinAsync(DbClient.Accounts.FindById(acc.Id), skinType); // Could have just been saved
        if (buyStatus != BuyStatus.Success)
            return WriteError(buyStatus.GetDescription());

        return WriteSuccess();
    }
}
