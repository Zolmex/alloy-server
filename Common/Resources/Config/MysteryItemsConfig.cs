#region

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Common.Resources.Xml;
using Common.Utilities;

#endregion

namespace Common.Resources.Config;

// What can come out of the items that give a random one. The real chances were never published
public class MysteryItemsConfig {
    private const string ConfigFile = "Resources/Config/Data/mysteryItemsConfig.xml";

    private static readonly Logger _log = new(typeof(MysteryItemsConfig));
    private static MysteryItemsConfig _config;

    private readonly Dictionary<string, MysteryTable> _items = new(StringComparer.OrdinalIgnoreCase);

    public MysteryItemsConfig(XElement e) {
        var tables = e.Elements("Table").ToDictionary(x => x.GetAttribute<string>("name"), ReadItems);
        foreach (var item in e.Elements("Item")) {
            var id = item.GetAttribute<string>("id");
            var tableName = item.GetAttribute<string>("table");
            if (tableName == null)
                _items[id] = ReadItems(item);
            else if (tables.TryGetValue(tableName, out var table))
                _items[id] = table;
            else
                _log.Error($"Mystery table '{tableName}' not found ({id})");
        }

        Portals = new MysteryTable(e.Elements("Portal"), id => XmlLibrary.Id2Object(id) != null);
    }

    public static MysteryItemsConfig Config
        => _config ??= Load();

    public MysteryTable Portals { get; private set; } // For the keys that open a random dungeon

    // Null when the item isn't there
    public MysteryTable GetTable(string itemId) {
        return _items.TryGetValue(itemId, out var table) && !table.IsEmpty ? table : null;
    }

    private static MysteryTable ReadItems(XElement e) {
        return new MysteryTable(e.Elements("Reward"), id => XmlLibrary.Id2Item(id) != null);
    }

    private static MysteryItemsConfig Load() {
        return new MysteryItemsConfig(XElement.Parse(File.ReadAllText(ConfigFile)));
    }
}

// All of them have the same chance, unless they have a weight. One with 2 is twice as likely
public class MysteryTable {
    private static readonly Logger _log = new(typeof(MysteryTable));

    private readonly (string Id, float Weight)[] _rewards;
    private readonly float _totalWeight;

    public MysteryTable(IEnumerable<XElement> rewards, Func<string, bool> exists) {
        _rewards = rewards.Select(x => (Id: x.Value.Trim(), Weight: x.GetAttribute("weight", 1f)))
            .Where(x => {
                var valid = exists(x.Id);
                if (!valid)
                    _log.Error($"Mystery reward '{x.Id}' not found");
                return valid && x.Weight > 0;
            })
            .ToArray();
        _totalWeight = _rewards.Sum(x => x.Weight);
    }

    public bool IsEmpty => _rewards.Length == 0;

    public string Pick() {
        var roll = Random.Shared.NextSingle() * _totalWeight;
        foreach (var (id, weight) in _rewards) {
            roll -= weight;
            if (roll < 0)
                return id;
        }

        return _rewards[^1].Id; // Rounding errors
    }
}
