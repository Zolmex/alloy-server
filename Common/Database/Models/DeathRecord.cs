using System;
using System.Collections.Generic;

namespace Common.Database.Models;

public class DeathRecord {
    public int Id { get; set; }
    public int AccId { get; set; }
    public int CharId { get; set; }
    public ushort ObjectType { get; set; }
    public int Level { get; set; }
    public string Killer { get; set; }
    public int TotalFame { get; set; }
    public DateTime DeathTime { get; set; }
    public bool FirstBorn { get; set; } // Got more fame than any other character of the account
    public List<FameBonus> Bonuses { get; set; } = []; // Already included in the total
}
