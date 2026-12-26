#region

using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Common.Database;
using Common.Utilities;

#endregion

namespace AccountServer.Handlers.Legends;

public class FameList : RequestHandler {
    public override string Path => "/fame/list";

    public override async Task<string> Handle(string ip, NameValueCollection query) {
        var legends = DbClient.GetLegends(query["timespan"]);
        if (legends == null)
            return WriteError("Invalid legends timespan");

        // Accounts come with all of their characters, so each one is only read once
        var accounts = legends.Select(d => d.AccId).Distinct()
            .Select(id => DbClient.Accounts.FindById(id))
            .Where(acc => acc != null)
            .ToDictionary(acc => acc.Id);

        var xml = new XElement("FameList");
        foreach (var death in legends) {
            if (!accounts.TryGetValue(death.AccId, out var acc))
                continue;

            var chr = acc.Characters.FirstOrDefault(c => c.CharId == death.CharId);
            if (chr != null)
                xml.Add(death.ToLegendXml(acc, chr));
        }

        return xml.ToString();
    }
}