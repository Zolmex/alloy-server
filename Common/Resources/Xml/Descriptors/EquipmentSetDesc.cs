using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Common.Utilities;

namespace Common.Resources.Xml.Descriptors;

// Items that give more stats when they're equipped together
public class EquipmentSetDesc {
    private const int FULL_SET = 4;

    // Each one also has the bonuses of the ones before it
    private static readonly (string Name, int Pieces)[] _bonusElements = [
        ("ActivateOnEquip2", 2),
        ("ActivateOnEquip3", 3),
        ("ActivateOnEquipAll", FULL_SET)
    ];

    public readonly string Id;
    public readonly ushort Type;
    public readonly (int Slot, ushort ItemType)[] Pieces; // There can be more than one for the same slot
    public readonly (int Pieces, int Stat, int Amount)[] Bonuses;
    public readonly ushort SkinType; // Only with the full set, 0 if it doesn't change it

    public EquipmentSetDesc(XElement e, string id, ushort type) {
        Id = id;
        Type = type;
        Pieces = e.Elements("Setpiece").Where(p => p.Value.Trim() == "Equipment")
            .Select(p => (p.GetAttribute<int>("slot"), p.GetAttribute<ushort>("itemtype"))).ToArray();

        var bonuses = new List<(int, int, int)>();
        foreach (var (name, pieces) in _bonusElements)
            foreach (var bonus in e.Elements(name))
                switch (bonus.Value.Trim()) {
                    case "IncrementStat":
                        bonuses.Add((pieces, bonus.GetAttribute<int>("stat"), bonus.GetAttribute<int>("amount")));
                        break;
                    case "ChangeSkin" when pieces == FULL_SET:
                        SkinType = bonus.GetAttribute<ushort>("skinType");
                        break;
                }

        Bonuses = bonuses.ToArray();
    }

    public bool HasPiece(int slot, ushort itemType) {
        return Array.IndexOf(Pieces, (slot, itemType)) != -1;
    }

    public bool IsFull(int pieces) {
        return pieces >= FULL_SET;
    }
}
