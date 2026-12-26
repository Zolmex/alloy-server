using Common;
using Common.Game;
using Common.Resources.Config;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

public enum MerchantType {
    Items,
    VaultChest,
    GuildUpgrade
}

// Something that can be bought with the Buy packet
public struct MerchantData : IEntityIdentifiable, IDisposable {
    private const int MINUTE = 60_000;

    private static readonly Logger _log = new(typeof(MerchantData));

    public EntityId Id { get; set; }

    public readonly MerchantType Type;
    public int Price;
    public int RankReq; // Stars
    public CurrencyType Currency;
    public Item Item;
    public int Stock { get; private set; }

    private readonly World _world;
    private MerchantDesc _desc;
    private int _minutesLeft;
    private long _nextMinute;

    public MerchantData(World world, ref Entity en) {
        Id = en.Id;
        _world = world;

        switch (en.Desc.Class) {
            case "ClosedVaultChest":
                Type = MerchantType.VaultChest;
                Price = NewAccountsConfig.Config.VaultSlotCost;
                Currency = CurrencyType.Fame;
                break;
            case "GuildMerchant":
                Type = MerchantType.GuildUpgrade;
                Price = en.Desc.XML.GetValue<int>("Price");
                Currency = CurrencyType.GuildFame;
                break;
            default: // Has nothing to sell until it's initialized
                Type = MerchantType.Items;
                return;
        }

        UpdatePrice();
    }

    public void Init(MerchantDesc desc) {
        _desc = desc;
        Restock();
    }

    public void TakeOne() {
        Stock--;
        _world.EntityStats.Get(Id).Set(StatType.MerchandiseCount, Stock);
    }

    private void Restock() {
        var entry = _desc.Entries.RandomElement();
        Item = entry == null ? null : XmlLibrary.Id2Item(entry.ObjectId);
        if (Item == null) {
            _log.Error($"Invalid merchandise for {_desc.Region}: {entry?.ObjectId}");
            Stock = 0;
            _minutesLeft = 1;
            return;
        }

        Stock = Random.Shared.Next(entry.MinStock, entry.MaxStock + 1);
        _minutesLeft = Random.Shared.Next(entry.MinDuration, entry.MaxDuration + 1);
        Currency = entry.Currency;
        RankReq = entry.RankReq;

        var discount = 0;
        var roll = Random.Shared.NextDouble();
        foreach (var option in entry.Discounts)
            if (roll < option.Probability)
                discount = Math.Max(discount, option.Value);
        Price = entry.Price - (int)(entry.Price * (discount / 100f));

        ref var stats = ref _world.EntityStats.Get(Id);
        stats.Set(StatType.MerchandiseType, Item.ObjectType);
        stats.Set(StatType.MerchandiseCount, Stock);
        stats.Set(StatType.MerchandiseMinsLeft, _minutesLeft);
        stats.Set(StatType.MerchandiseDiscount, discount);
        UpdatePrice();
    }

    private void UpdatePrice() {
        ref var stats = ref _world.EntityStats.Get(Id);
        stats.Set(StatType.MerchandisePrice, Price);
        stats.Set(StatType.MerchandiseCurrency, (int)Currency);
        stats.Set(StatType.MerchandiseRankReq, RankReq);
    }

    public void Tick(ref RealmTime time) {
        if (_desc == null)
            return;

        if (_nextMinute == 0)
            _nextMinute = time.TotalElapsedMs + MINUTE;
        if (time.TotalElapsedMs < _nextMinute)
            return;

        _nextMinute = time.TotalElapsedMs + MINUTE;
        if (--_minutesLeft <= 0) // Also applies when it's out of stock
            Restock();
        else
            _world.EntityStats.Get(Id).Set(StatType.MerchandiseMinsLeft, _minutesLeft);
    }

    public void Dispose() {
    }
}
