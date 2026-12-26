using System;
using System.Linq;
using System.Xml.Linq;
using Common.Utilities;

namespace Common.Resources.Xml.Descriptors;

public class Item : ItemData {
    public const int PERMANENT_BOOST = -1;

    public readonly XElement Root;
    public readonly TextureDesc Texture;
    public readonly BreakDownDesc BreakDown; // Null when the item can't be broken down

    public Item(XElement e) {
        if (e == null) // Null when instanced by itemdata import
        {
            _initialized = true;
            return;
        }

        Root = e;
        ObjectType = e.GetAttribute<ushort>("type");
        ObjectId = e.GetAttribute<string>("id");
        Class = e.GetValue<string>("Class");
        DisplayId = e.GetValue<string>("DisplayId");
        Texture1 = (int)e.GetValue<uint>("Tex1");
        Texture2 = (int)e.GetValue<uint>("Tex2");
        SlotType = e.GetValue<int>("SlotType");
        Description = e.GetValue<string>("Description");
        Consumable = e.HasElement("Consumable");
        InvUse = e.HasElement("InvUse");
        Soulbound = e.HasElement("Soulbound");
        Potion = e.HasElement("Potion");
        Usable = e.HasElement("Usable");
        Resurrects = e.HasElement("Resurrects");
        RateOfFire = e.GetValue<float>("RateOfFire", 1);
        Tier = e.GetValue("Tier", -1);
        BagType = e.GetValue<int>("BagType");
        FameBonus = e.GetValue<int>("FameBonus");
        NumProjectiles = e.GetValue("NumProjectiles", 1);
        ArcGap = e.GetValue("ArcGap", 11.25f);
        MpCost = e.GetValue("MpCost", e.Element("Spell")?.GetValue<int>("MpCost") ?? 0); // Some spells only have it in there
        MpEndCost = e.GetValue<int>("MpEndCost");
        ManaCostPerSecond = e.GetValue<int>("MpCostPerSecond");
        Cooldown = e.GetValue("Cooldown", 0.5f);
        Doses = e.GetValue<int>("Doses");
        MaxDoses = e.GetValue<int>("MaxDoses");
        SuccessorId = e.GetValue<string>("SuccessorId");
        Backpack = e.HasElement("Backpack");
        LDBoosted = e.HasElement("LDBoosted");
        LTBoosted = e.HasElement("LTBoosted");
        XpBoost = e.HasElement("XpBoost");
        Timer = e.GetValue<float>("Timer");
        MultiPhase = e.HasElement("MultiPhase");
        Treasure = e.HasElement("Treasure");
        PermaPet = e.HasElement("PermaPet");
        Quantity = e.GetValue<int>("Quantity");
        QuantityLimit = e.GetValue<int>("QuantityLimit");
        ActivateOnEquips = e.Elements("ActivateOnEquip")
            .Select(i => new EquipmentBoost(i, this, (byte)ItemField.ActivateOnEquips))
            .ToArray();
        ActivateEffects = e.Elements("Activate")
            .Select(i => new ActivateEffectDesc(i, this, (byte)ItemField.ActivateEffects))
            .ToArray();
        OnPlayerHitActivateEffects = e.Elements("OnPlayerHitActivate")
            .Select(i => new ActivateEffectDesc(i, this, (byte)ItemField.OnPlayerHitActivateEffects))
            .ToArray();
        OnPlayerShootActivateEffects = e.Elements("OnPlayerShootActivate")
            .Select(i => new ActivateEffectDesc(i, this, (byte)ItemField.OnPlayerShootActivateEffects))
            .ToArray();
        OnPlayerAbilityActivateEffects = e.Elements("OnPlayerAbilityActivate")
            .Select(i => new ActivateEffectDesc(i, this, (byte)ItemField.OnPlayerAbilityActivateEffects))
            .ToArray();
        OnPlayerPassiveActivateEffects = e.Elements("OnPlayerPassiveHitActivate")
            .Select(i => new ActivateEffectDesc(i, this, (byte)ItemField.OnPlayerPassiveActivateEffects))
            .ToArray();
        OnEnemyHitActivateEffects = e.Elements("OnEnemyHitActivate")
            .Select(i => new ActivateEffectDesc(i, this, (byte)ItemField.OnEnemyHitActivateEffects))
            .ToArray();
        Projectiles = e.Elements("Projectile")
            .Select(i => {
                var proj = new ProjectileDesc(i, this, (byte)ItemField.Projectiles);
                proj.SetContainer(ObjectType);
                return proj;
            }).ToArray();

        Texture = e.HasElement("Texture") ? new TextureDesc(e.Element("Texture")) : null;
        BreakDown = e.HasElement("BreakDown") ? new BreakDownDesc(e.Element("BreakDown")) : null;

        _initialized = true;
    }

    public override Type FieldsEnum => typeof(ItemField);

    public string DisplayName => string.IsNullOrWhiteSpace(DisplayId) ? ObjectId : DisplayId;
    public bool TypeOfConsumable => InvUse || Consumable;

    // Items with a limit of doses can be put together in one slot. The others have a different item for each amount
    public bool IsStackable => MaxDoses > 0;

    public bool CanStackOn(Item target) {
        return IsStackable && target != null && target != this && target.ObjectType == ObjectType &&
               target.MaxDoses == MaxDoses && Math.Max(target.Doses, 1) < target.MaxDoses;
    }

    // Potions that improve XP or loot for some time. They don't have any activate effects
    public bool IsBoost => XpBoost || LDBoosted || LTBoosted;
    public int BoostDurationMs => Timer < 0 ? PERMANENT_BOOST : (int)(Timer * 1000);

    public ushort ObjectType {
        get => GetValue<ushort>((byte)ItemField.ObjectType);
        set => SetValue((byte)ItemField.ObjectType, value);
    }

    public string ObjectId {
        get => GetValue<string>((byte)ItemField.ObjectId);
        set => SetValue((byte)ItemField.ObjectId, value);
    }

    public string Class {
        get => GetValue<string>((byte)ItemField.Class);
        set => SetValue((byte)ItemField.Class, value);
    }

    public string DisplayId {
        get => GetValue<string>((byte)ItemField.DisplayId);
        set => SetValue((byte)ItemField.DisplayId, value);
    }

    public int Texture1 {
        get => GetValue<int>((byte)ItemField.Texture1);
        set => SetValue((byte)ItemField.Texture1, value);
    }

    public int Texture2 {
        get => GetValue<int>((byte)ItemField.Texture2);
        set => SetValue((byte)ItemField.Texture2, value);
    }

    public int SlotType {
        get => GetValue<int>((byte)ItemField.SlotType);
        set => SetValue((byte)ItemField.SlotType, value);
    }

    public string Description {
        get => GetValue<string>((byte)ItemField.Description);
        set => SetValue((byte)ItemField.Description, value);
    }

    public bool Consumable {
        get => GetValue<bool>((byte)ItemField.Consumable);
        set => SetValue((byte)ItemField.Consumable, value);
    }

    public bool InvUse {
        get => GetValue<bool>((byte)ItemField.InvUse);
        set => SetValue((byte)ItemField.InvUse, value);
    }

    public bool Soulbound {
        get => GetValue<bool>((byte)ItemField.Soulbound);
        set => SetValue((byte)ItemField.Soulbound, value);
    }

    public bool Potion {
        get => GetValue<bool>((byte)ItemField.Potion);
        set => SetValue((byte)ItemField.Potion, value);
    }

    public bool Usable {
        get => GetValue<bool>((byte)ItemField.Usable);
        set => SetValue((byte)ItemField.Usable, value);
    }

    public bool Resurrects {
        get => GetValue<bool>((byte)ItemField.Resurrects);
        set => SetValue((byte)ItemField.Resurrects, value);
    }

    public float RateOfFire {
        get => GetValue<float>((byte)ItemField.RateOfFire);
        set => SetValue((byte)ItemField.RateOfFire, value);
    }

    public int Tier {
        get => GetValue<int>((byte)ItemField.Tier);
        set => SetValue((byte)ItemField.Tier, value);
    }

    public int BagType {
        get => GetValue<int>((byte)ItemField.BagType);
        set => SetValue((byte)ItemField.BagType, value);
    }

    public int FameBonus {
        get => GetValue<int>((byte)ItemField.FameBonus);
        set => SetValue((byte)ItemField.FameBonus, value);
    }

    public int NumProjectiles {
        get => GetValue<int>((byte)ItemField.NumProjectiles);
        set => SetValue((byte)ItemField.NumProjectiles, value);
    }

    public float ArcGap {
        get => GetValue<float>((byte)ItemField.ArcGap);
        set => SetValue((byte)ItemField.ArcGap, value);
    }

    public int MpCost {
        get => GetValue<int>((byte)ItemField.MpCost);
        set => SetValue((byte)ItemField.MpCost, value);
    }

    public int MpEndCost {
        get => GetValue<int>((byte)ItemField.MpEndCost);
        set => SetValue((byte)ItemField.MpEndCost, value);
    }

    public int ManaCostPerSecond {
        get => GetValue<int>((byte)ItemField.ManaCostPerSecond);
        set => SetValue((byte)ItemField.ManaCostPerSecond, value);
    }

    public float Cooldown {
        get => GetValue<float>((byte)ItemField.Cooldown);
        set => SetValue((byte)ItemField.Cooldown, value);
    }

    public int Doses {
        get => GetValue<int>((byte)ItemField.Doses);
        set => SetValue((byte)ItemField.Doses, value);
    }

    public int MaxDoses {
        get => GetValue<int>((byte)ItemField.MaxDoses);
        set => SetValue((byte)ItemField.MaxDoses, value);
    }

    public string SuccessorId {
        get => GetValue<string>((byte)ItemField.SuccessorId);
        set => SetValue((byte)ItemField.SuccessorId, value);
    }

    public bool Backpack {
        get => GetValue<bool>((byte)ItemField.Backpack);
        set => SetValue((byte)ItemField.Backpack, value);
    }

    public bool LDBoosted {
        get => GetValue<bool>((byte)ItemField.LDBoosted);
        set => SetValue((byte)ItemField.LDBoosted, value);
    }

    public bool LTBoosted {
        get => GetValue<bool>((byte)ItemField.LTBoosted);
        set => SetValue((byte)ItemField.LTBoosted, value);
    }

    public bool XpBoost {
        get => GetValue<bool>((byte)ItemField.XpBoost);
        set => SetValue((byte)ItemField.XpBoost, value);
    }

    public float Timer {
        get => GetValue<float>((byte)ItemField.Timer);
        set => SetValue((byte)ItemField.Timer, value);
    }

    public bool MultiPhase {
        get => GetValue<bool>((byte)ItemField.MultiPhase);
        set => SetValue((byte)ItemField.MultiPhase, value);
    }

    public bool Treasure {
        get => GetValue<bool>((byte)ItemField.Treasure);
        set => SetValue((byte)ItemField.Treasure, value);
    }

    public bool PermaPet {
        get => GetValue<bool>((byte)ItemField.PermaPet);
        set => SetValue((byte)ItemField.PermaPet, value);
    }

    public int Quantity {
        get => GetValue<int>((byte)ItemField.Quantity);
        set => SetValue((byte)ItemField.Quantity, value);
    }

    public int QuantityLimit {
        get => GetValue<int>((byte)ItemField.QuantityLimit);
        set => SetValue((byte)ItemField.QuantityLimit, value);
    }

    public EquipmentBoost[] ActivateOnEquips {
        get => GetValue<EquipmentBoost[]>((byte)ItemField.ActivateOnEquips);
        set => SetValue((byte)ItemField.ActivateOnEquips, value);
    }

    public ActivateEffectDesc[] ActivateEffects {
        get => GetValue<ActivateEffectDesc[]>((byte)ItemField.ActivateEffects);
        set => SetValue((byte)ItemField.ActivateEffects, value);
    }

    public ActivateEffectDesc[] OnPlayerHitActivateEffects {
        get => GetValue<ActivateEffectDesc[]>((byte)ItemField.OnPlayerHitActivateEffects);
        set => SetValue((byte)ItemField.OnPlayerHitActivateEffects, value);
    }

    public ActivateEffectDesc[] OnPlayerShootActivateEffects {
        get => GetValue<ActivateEffectDesc[]>((byte)ItemField.OnPlayerShootActivateEffects);
        set => SetValue((byte)ItemField.OnPlayerShootActivateEffects, value);
    }

    public ActivateEffectDesc[] OnPlayerAbilityActivateEffects {
        get => GetValue<ActivateEffectDesc[]>((byte)ItemField.OnPlayerAbilityActivateEffects);
        set => SetValue((byte)ItemField.OnPlayerAbilityActivateEffects, value);
    }

    public ActivateEffectDesc[] OnPlayerPassiveActivateEffects {
        get => GetValue<ActivateEffectDesc[]>((byte)ItemField.OnPlayerPassiveActivateEffects);
        set => SetValue((byte)ItemField.OnPlayerPassiveActivateEffects, value);
    }

    public ActivateEffectDesc[] OnEnemyHitActivateEffects {
        get => GetValue<ActivateEffectDesc[]>((byte)ItemField.OnEnemyHitActivateEffects);
        set => SetValue((byte)ItemField.OnEnemyHitActivateEffects, value);
    }

    public ProjectileDesc[] Projectiles {
        get => GetValue<ProjectileDesc[]>((byte)ItemField.Projectiles);
        set => SetValue((byte)ItemField.Projectiles, value);
    }
}

public class BreakDownDesc(XElement e) {
    public readonly int Fame = e.GetAttribute<int>("fame");
    public readonly string ItemName = e.Value;
}
