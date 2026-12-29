using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Common.Utilities;

namespace Common.Resources.Xml.Descriptors;

public class PlayerDesc : ObjectDesc {
    public readonly int[] Equipment;
    public readonly int[] SlotTypes;
    public Dictionary<StatType, StatDesc> Stats;

    public PlayerDesc(XElement e, string id, ushort type)
        : base(e, id, type) {
        SlotTypes = e.GetValue<string>("SlotTypes")?.CommaToArray<int>();
        Equipment = e.GetValue<string>("Equipment")?.CommaToArray<int>();

        Stats = new Dictionary<StatType, StatDesc> {
            { StatType.MaxHP, new StatDesc(e, "MaxHitPoints") },
            { StatType.MaxMP, new StatDesc(e, "MaxMagicPoints") },
            { StatType.Attack, new StatDesc(e, "Attack") },
            { StatType.Defense, new StatDesc(e, "Defense") },
            { StatType.Speed, new StatDesc(e, "Speed") },
            { StatType.Dexterity, new StatDesc(e, "Dexterity") },
            { StatType.Vitality, new StatDesc(e, "HpRegen") },
            { StatType.Wisdom, new StatDesc(e, "MpRegen") }
        };
    }
}

public class StatDesc {
    public readonly int MaxValue;
    public readonly int StartValue;
    public readonly int MinIncrease; // For each level, both are included
    public readonly int MaxIncrease;

    public StatDesc(XElement player, string name) {
        var e = player.Element(name);
        StartValue = int.Parse(e.Value);
        MaxValue = e.GetAttribute<int>("max");

        var increase = player.Elements("LevelIncrease").FirstOrDefault(i => i.Value.Trim() == name);
        if (increase == null)
            return;

        MinIncrease = increase.GetAttribute<int>("min");
        MaxIncrease = Math.Max(MinIncrease, increase.GetAttribute<int>("max"));
    }
}