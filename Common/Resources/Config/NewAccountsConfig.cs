#region

using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Common.Database.Models;
using Common.Resources.Xml;
using Common.Utilities;

#endregion

namespace Common.Resources.Config;

public class NewAccountsConfig {
    private const string ConfigFile = "Resources/Config/Data/newAccountsConfig.xml";

    private static NewAccountsConfig _config;

    public NewAccountsConfig(XElement e) {
        Fame = e.GetValue<int>("Fame");
        Credits = e.GetValue<int>("Credits");
        MaxChars = e.GetValue<int>("MaxChars");
        VaultCount = e.GetValue<int>("VaultCount");
        CharSlotCost = e.GetValue<int>("CharSlotCost");
        VaultSlotCost = e.GetValue<int>("VaultSlotCost");
        SkinCost = e.GetValue("SkinCost", 1000);
        NameCost = e.GetValue("NameCost", 1000);
    }

    public static NewAccountsConfig Config
        => _config ??= Load();

    public int Fame { get; private set; }
    public int Credits { get; private set; }
    public int MaxChars { get; private set; }
    public int VaultCount { get; private set; }
    public int CharSlotCost { get; private set; }
    public int VaultSlotCost { get; private set; }
    public int SkinCost { get; private set; } // The client shows its own price, they have to match
    public int NameCost { get; private set; } // Same here

    private static NewAccountsConfig Load() {
        return new NewAccountsConfig(XElement.Parse(File.ReadAllText(ConfigFile)));
    }

    public static List<ClassStats> CreateClassStats() {
        var classStats = new List<ClassStats>();
        foreach (var player in XmlLibrary.PlayerDescs.Values)
            classStats.Add(new ClassStats {
                ObjectType = player.ObjectType,
                BestFame = 0,
                BestLevel = 0
            });

        return classStats;
    }
}