using System;
using System.Linq;
using System.Xml.Linq;
using Common.Utilities;

namespace Common.Resources.Xml.Descriptors;

public class ActivateEffectDesc : ItemData {
    private static readonly Logger _log = new(typeof(ActivateEffectDesc));

    public ActivateEffectDesc(XElement e, ItemData parent = null, byte parentField = 0) {
        SetParent(parent, parentField);
        if (e == null) {
            _initialized = true;
            return;
        }

        AEIndex = ParseIndex(e.Value);
        DurationMS = (int)(e.GetAttribute<float>("duration") * 1000);
        Range = e.GetAttribute<float>("range");
        Amount = e.GetAttribute<int>("amount");
        TotalDamage = e.GetAttribute<int>("totalDamage");
        Radius = e.GetAttribute<float>("radius");
        MaxTargets = e.GetAttribute<int>("maxTargets");

        EffectDesc = new ConditionEffectDesc(
            ParseCondition(e.GetAttribute<string>("condEffect") ?? e.GetAttribute<string>("effect")),
            (int)(e.GetAttribute<float>("condDuration") * 1000));

        Color = ParseColor(e.GetAttribute<string>("color"));
        ObjectId = e.GetAttribute<string>("objectId");
        Id = e.GetAttribute<string>("id");

        NumShots = e.GetAttribute<byte>("numShots");
        Stat = e.GetAttribute("stat", -1);
        SkinType = e.GetAttribute<ushort>("skinType");
        Slot = e.GetAttribute<string>("slot");
        ExistingEffect = ParseCondition(e.GetAttribute<string>("checkExistingEffect"));

        UseWisMod = e.GetAttribute<bool>("useWisMod");
        NoStack = e.HasElement("noStack") || e.GetAttribute<bool>("noStack");
        Target = e.GetAttribute<string>("target");
        Center = e.GetAttribute<string>("center");
        VisualEffect = e.GetAttribute<int>("visualEffect");
        ImpactDamage = e.GetAttribute<int>("impactDamage");
        HealAmount = e.GetAttribute<int>("heal");
        IgnoreDef = e.GetAttribute<int>("ignoreDef");
        WisDamageBase = e.GetAttribute<int>("wisDamageBase");
        DecrDamage = e.GetAttribute<int>("decrDamage");
        ThrowTimeMS = (int)(e.GetAttribute("throwTime", 1.5f) * 1000);
        Sensitivity = e.GetAttribute("sensitivity", 1f);
        MaxDistance = e.GetAttribute<float>("maxDistance");
        MinDistance = e.GetAttribute<float>("minDistance");
        GapAngle = e.GetAttribute<float>("gapAngle");
        GapTiles = e.GetAttribute<float>("gapTiles");
        OffsetAngle = e.GetAttribute("offsetAngle", 90f);
        AngleOffset = e.GetAttribute<float>("angleOffset");
        ArcGap = e.GetAttribute<float>("arcGap");
        Speed = e.GetAttribute<float>("speed");
        Distance = e.GetAttribute("distance", 8f);
        CooldownS = e.GetAttribute<float>("cooldown");
        RemoveSelf = e.GetAttribute<bool>("removeSelf");
        OnlyIn = e.GetAttribute<string>("onlyIn");
        Type = e.GetAttribute<ushort>("type");
        TargetMouseRange = e.GetAttribute<float>("targetMouseRange");
        WisPerTarget = e.GetAttribute<int>("wisPerTarget");
        ArcDegrees = e.GetAttribute("arcDegrees", 45f);

        DungeonName = e.GetAttribute<string>("dungeonName");
        LockedName = e.GetAttribute<string>("lockedName");

        Skin = e.GetAttribute<ushort>("skin");
        Damage = e.GetAttribute<int>("damage");
        TargetId = e.GetAttribute<string>("targetId");
        NewId = e.GetAttribute<string>("newId");
        OnlyInArea = e.GetAttribute<string>("onlyInArea");
        CustomString = e.GetAttribute<string>("customString");
        RetainItem = e.GetAttribute<bool>("retainItem");
        MaxWaitMS = (int)(e.GetAttribute<float>("maxWait") * 1000);

        // What the effects that activate by themselves need to do it, see ItemProcs
        Proc = e.GetAttribute("proc", 1f);
        HealthThreshold = (int)e.GetAttribute<float>("hpMinThreshold");
        HealthRequired = (int)e.GetAttribute<float>("hpRequired");
        HealthRequiredRelative = e.GetAttribute<float>("hpRequiredRelative");
        ManaCost = (int)e.GetAttribute<float>("manaCost");
        ManaRequired = (int)e.GetAttribute<float>("manaRequired");
        DamageThreshold = (int)e.GetAttribute<float>("damageThreshold");
        RequiredConditions = e.GetAttribute<string>("requiredConditions");
        MustWear = e.GetAttribute<ushort>("mustWear");
        TargetMouse = e.GetAttribute<bool>("targetMouse");
        HealthThresholdRelative = e.GetAttribute<float>("hpMinThresholdRelative");

        _initialized = true;
    }

    // An unknown name can't stop the XMLs from loading, the client has effects that the server doesn't
    private static ActivateEffectIndex ParseIndex(string name) {
        name = name.Replace(" ", "").Trim();
        if (name == "ShurikenAbility")
            return ActivateEffectIndex.SheatheAttack;
        if (Enum.TryParse<ActivateEffectIndex>(name, out var ret))
            return ret;

        _log.Warn($"Unknown activate effect: '{name}'");
        return ActivateEffectIndex.None;
    }

    private static ConditionEffectIndex ParseCondition(string name) {
        if (string.IsNullOrWhiteSpace(name))
            return ConditionEffectIndex.Nothing;
        if (Enum.TryParse<ConditionEffectIndex>(name.Replace(" ", ""), out var ret))
            return ret;

        _log.Warn($"Unknown condition effect: '{name}'");
        return ConditionEffectIndex.Nothing;
    }

    // Always hexadecimal, but some don't have the prefix
    private static uint ParseColor(string color) {
        if (string.IsNullOrWhiteSpace(color))
            return 0;
        return color == "-1" ? uint.MaxValue : Convert.ToUInt32(color, 16);
    }

    public override Type FieldsEnum => typeof(ActivateEffectField);

    // XMLs use either of these to name the object that's created
    public string CreatedObjectId => ObjectId ?? Id;

    public ActivateEffectIndex AEIndex {
        get => GetValue<ActivateEffectIndex>(0);
        set => SetValue(0, value);
    }

    public ConditionEffectDesc EffectDesc {
        get => GetValue<ConditionEffectDesc>(1);
        set => SetValue(1, value);
    }

    public int DurationMS {
        get => GetValue<int>(2);
        set => SetValue(2, value);
    }

    public float Range {
        get => GetValue<float>(3);
        set => SetValue(3, value);
    }

    public int Amount {
        get => GetValue<int>(4);
        set => SetValue(4, value);
    }

    public int TotalDamage {
        get => GetValue<int>(5);
        set => SetValue(5, value);
    }

    public float Radius {
        get => GetValue<float>(6);
        set => SetValue(6, value);
    }

    public uint Color {
        get => GetValue<uint>(7);
        set => SetValue(7, value);
    }

    public int MaxTargets {
        get => GetValue<int>(8);
        set => SetValue(8, value);
    }

    public string ObjectId {
        get => GetValue<string>(9);
        set => SetValue(9, value);
    }

    public string DungeonName {
        get => GetValue<string>(10);
        set => SetValue(10, value);
    }

    public byte NumShots {
        get => GetValue<byte>(11);
        set => SetValue(11, value);
    }

    public int Stat {
        get => GetValue<int>(12);
        set => SetValue(12, value);
    }

    public ushort SkinType {
        get => GetValue<ushort>(13);
        set => SetValue(13, value);
    }

    public string Slot {
        get => GetValue<string>(14);
        set => SetValue(14, value);
    }

    public ConditionEffectIndex ExistingEffect {
        get => GetValue<ConditionEffectIndex>(15);
        set => SetValue(15, value);
    }

    public bool UseWisMod {
        get => GetValue<bool>(16);
        set => SetValue(16, value);
    }

    public bool NoStack {
        get => GetValue<bool>(17);
        set => SetValue(17, value);
    }

    public string Target {
        get => GetValue<string>(18);
        set => SetValue(18, value);
    }

    public string Center {
        get => GetValue<string>(19);
        set => SetValue(19, value);
    }

    public int VisualEffect {
        get => GetValue<int>(20);
        set => SetValue(20, value);
    }

    public int ImpactDamage {
        get => GetValue<int>(21);
        set => SetValue(21, value);
    }

    public int HealAmount { // Not used, allies are healed by the damage dealt
        get => GetValue<int>(22);
        set => SetValue(22, value);
    }

    public int IgnoreDef { // Not used
        get => GetValue<int>(23);
        set => SetValue(23, value);
    }

    public int WisDamageBase { // Not used
        get => GetValue<int>(24);
        set => SetValue(24, value);
    }

    public int DecrDamage { // Not used, every target takes the same damage
        get => GetValue<int>(25);
        set => SetValue(25, value);
    }

    public int ThrowTimeMS {
        get => GetValue<int>(26);
        set => SetValue(26, value);
    }

    public float Sensitivity { // Not used
        get => GetValue<float>(27);
        set => SetValue(27, value);
    }

    public float MaxDistance {
        get => GetValue<float>(28);
        set => SetValue(28, value);
    }

    public float MinDistance {
        get => GetValue<float>(29);
        set => SetValue(29, value);
    }

    public float GapAngle {
        get => GetValue<float>(30);
        set => SetValue(30, value);
    }

    public float GapTiles {
        get => GetValue<float>(31);
        set => SetValue(31, value);
    }

    public float OffsetAngle {
        get => GetValue<float>(32);
        set => SetValue(32, value);
    }

    public float AngleOffset {
        get => GetValue<float>(33);
        set => SetValue(33, value);
    }

    public float ArcGap {
        get => GetValue<float>(34);
        set => SetValue(34, value);
    }

    public float Speed {
        get => GetValue<float>(35);
        set => SetValue(35, value);
    }

    public float Distance {
        get => GetValue<float>(36);
        set => SetValue(36, value);
    }

    public float CooldownS {
        get => GetValue<float>(37);
        set => SetValue(37, value);
    }

    public bool RemoveSelf { // Not used
        get => GetValue<bool>(38);
        set => SetValue(38, value);
    }

    public string OnlyIn {
        get => GetValue<string>(39);
        set => SetValue(39, value);
    }

    public string Id {
        get => GetValue<string>(40);
        set => SetValue(40, value);
    }

    public ushort Type {
        get => GetValue<ushort>(41);
        set => SetValue(41, value);
    }

    public float TargetMouseRange {
        get => GetValue<float>(42);
        set => SetValue(42, value);
    }

    public int WisPerTarget { // Not used
        get => GetValue<int>(43);
        set => SetValue(43, value);
    }

    public float ArcDegrees {
        get => GetValue<float>(44);
        set => SetValue(44, value);
    }

    public string LockedName {
        get => GetValue<string>(45);
        set => SetValue(45, value);
    }

    public float Proc {
        get => GetValue<float>(46);
        set => SetValue(46, value);
    }

    public int HealthThreshold {
        get => GetValue<int>(47);
        set => SetValue(47, value);
    }

    public int HealthRequired {
        get => GetValue<int>(48);
        set => SetValue(48, value);
    }

    public float HealthRequiredRelative {
        get => GetValue<float>(49);
        set => SetValue(49, value);
    }

    public int ManaCost {
        get => GetValue<int>(50);
        set => SetValue(50, value);
    }

    public int ManaRequired {
        get => GetValue<int>(51);
        set => SetValue(51, value);
    }

    public int DamageThreshold {
        get => GetValue<int>(52);
        set => SetValue(52, value);
    }

    public string RequiredConditions {
        get => GetValue<string>(53);
        set => SetValue(53, value);
    }

    public ushort Skin {
        get => GetValue<ushort>(54);
        set => SetValue(54, value);
    }

    public ushort MustWear {
        get => GetValue<ushort>(55);
        set => SetValue(55, value);
    }

    public float HealthThresholdRelative {
        get => GetValue<float>(56);
        set => SetValue(56, value);
    }

    public string TargetId {
        get => GetValue<string>(57);
        set => SetValue(57, value);
    }

    public string NewId {
        get => GetValue<string>(58);
        set => SetValue(58, value);
    }

    public string OnlyInArea {
        get => GetValue<string>(59);
        set => SetValue(59, value);
    }

    public string CustomString {
        get => GetValue<string>(60);
        set => SetValue(60, value);
    }

    public bool RetainItem {
        get => GetValue<bool>(61);
        set => SetValue(61, value);
    }

    public int MaxWaitMS {
        get => GetValue<int>(62);
        set => SetValue(62, value);
    }

    public int Damage {
        get => GetValue<int>(63);
        set => SetValue(63, value);
    }

    public bool TargetMouse {
        get => GetValue<bool>(64);
        set => SetValue(64, value);
    }
}
