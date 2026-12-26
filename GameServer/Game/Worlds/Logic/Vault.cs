using Common.Database;
using Common.Database.Models;
using Common.Resources.World;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;

namespace GameServer.Game.Worlds.Logic;

public class Vault : World {
    public const string CONFIG_NAME = "Vault";

    private const ushort CHEST = 0x0504;
    private const ushort CLOSED_CHEST = 0x0505;
    private const ushort CLOSED_GIFT_CHEST = 0x0743;
    private const ushort GIFT_CHEST = 0x0744;
    private const int CHEST_SIZE = 8;

    private static readonly Dictionary<int, Vault> _vaults = [];

    private readonly int _ownerAccId;
    private readonly List<EntityId> _chests = []; // Same order as in the account
    private readonly List<EntityId> _giftChests = [];
    private Item[] _remainingGifts = []; // The ones that didn't fit
    private bool _loaded;

    private Vault(int ownerAccId)
        : base(0, -1, WorldLibrary.WorldConfigs[CONFIG_NAME]) {
        _ownerAccId = ownerAccId;
    }

    public static Vault GetInstance(User user) {
        var acc = user.GameInfo.Account;
        if (acc == null)
            return null;

        if (_vaults.TryGetValue(acc.Id, out var ret))
            return ret;

        ret = _vaults[acc.Id] = new Vault(acc.Id);
        RealmManager.AddWorld(ret);
        return ret;
    }

    public static void Reload(User user) {
        if (_vaults.TryGetValue(user.GameInfo.Account.Id, out var vault) && user.GameInfo.World != vault)
            RealmManager.RemoveWorld(vault);
    }

    public override bool CanEnter(Account acc) {
        return IsOwner(acc) || acc.IsAdmin;
    }

    public bool IsOwner(Account acc) {
        return acc.Id == _ownerAccId;
    }

    // A chest for it shows up the next time that the vault gets loaded
    public static void AddGift(Account acc, Item item) {
        var gifts = EntityInventory.ReadItems(acc.Gifts?.ItemTypes, acc.Gifts?.ItemDatas).Append(item).ToArray();
        acc.Gifts ??= new AccountGifts();
        (acc.Gifts.ItemTypes, acc.Gifts.ItemDatas) = EntityInventory.WriteItems(gifts);
        if (_vaults.TryGetValue(acc.Id, out var vault) && vault._loaded) // Replaces the account's gifts when saving
            vault._remainingGifts = [..vault._remainingGifts, item];

        _ = DbClient.SaveAccountAsync(acc);
    }

    public override void OnRemoved() {
        _vaults.Remove(_ownerAccId);
    }

    public override void OnPlayerEntered(User user) {
        if (_loaded || !IsOwner(user.GameInfo.Account)) // Chests stay the same until the world gets deleted
            return;

        _loaded = true;
        LoadChests(user.GameInfo.Account);
        LoadGifts(user.GameInfo.Account);
    }

    private void LoadChests(Account acc) {
        var positions = GetChestPositions(TileRegion.Vault);
        for (var i = 0; i < positions.Length; i++) {
            if (i >= acc.VaultCount) {
                Spawn(CLOSED_CHEST, positions[i]);
                continue;
            }

            var chestId = SpawnChest(CHEST, positions[i]);
            _chests.Add(chestId);
            var data = acc.VaultChests.FirstOrDefault(c => c.ChestId == i);
            if (data != null)
                EntityInventories.Get(chestId).Load(data.ItemTypes, data.ItemDatas);
        }
    }

    private void LoadGifts(Account acc) {
        var gifts = EntityInventory.ReadItems(acc.Gifts?.ItemTypes, acc.Gifts?.ItemDatas)
            .Where(i => i != null).ToArray();
        var positions = GetChestPositions(TileRegion.Gifting_Chest);
        for (var i = 0; i < positions.Length; i++) {
            var items = gifts.Skip(i * CHEST_SIZE).Take(CHEST_SIZE).ToArray();
            if (items.Length == 0) {
                Spawn(CLOSED_GIFT_CHEST, positions[i]);
                continue;
            }

            var chestId = SpawnChest(GIFT_CHEST, positions[i]);
            _giftChests.Add(chestId);
            EntityInventories.Get(chestId).SetItems(items);
        }

        _remainingGifts = gifts.Skip(positions.Length * CHEST_SIZE).ToArray();
    }

    // Replaces a closed chest that has been bought
    public void OpenChest(EntityId closedChestId) {
        var pos = EntityStats.Get(closedChestId).Pos;
        LeaveWorld(closedChestId);
        _chests.Add(SpawnChest(CHEST, pos));
    }

    public void OnChestEmptied(EntityId chestId) {
        if (!_giftChests.Remove(chestId))
            return;

        var pos = EntityStats.Get(chestId).Pos;
        LeaveWorld(chestId);
        Spawn(CLOSED_GIFT_CHEST, pos);
    }

    public override void OnSavingPlayer(User user) {
        var acc = user.GameInfo.Account;
        if (!_loaded || acc.Id != _ownerAccId)
            return;

        for (var i = 0; i < _chests.Count; i++) {
            var data = acc.VaultChests.FirstOrDefault(c => c.ChestId == i);
            if (data == null)
                acc.VaultChests.Add(data = new VaultChest { ChestId = i });
            (data.ItemTypes, data.ItemDatas) = EntityInventories.Get(_chests[i]).Save();
        }

        var gifts = new List<Item>();
        foreach (var chestId in _giftChests)
            for (var i = 0; i < CHEST_SIZE; i++) {
                var item = EntityInventories.Get(chestId)[i];
                if (item != null)
                    gifts.Add(item);
            }

        gifts.AddRange(_remainingGifts);
        acc.Gifts ??= new AccountGifts();
        (acc.Gifts.ItemTypes, acc.Gifts.ItemDatas) = EntityInventory.WriteItems(gifts.ToArray());
    }

    private EntityId SpawnChest(ushort type, WorldPosData pos) {
        var id = Spawn(type, pos);
        EntityInventories.Get(id).OwnerAccIds.Add(_ownerAccId);
        return id;
    }

    private EntityId Spawn(ushort type, WorldPosData pos) {
        var entity = new Entity(type);
        ref var en = ref EnterWorld(ref entity);
        en.Move(this, pos.X, pos.Y);
        return en.Id;
    }

    // The ones closest to the bottom center go first
    private WorldPosData[] GetChestPositions(TileRegion region) {
        if (!Map.Regions.TryGetValue(region, out var tiles) || tiles.Count == 0)
            return [];

        var centerX = (tiles.Min(t => t.X) + tiles.Max(t => t.X)) / 2f;
        var bottomY = tiles.Max(t => t.Y);
        return tiles
            .OrderBy(t => (t.X - centerX) * (t.X - centerX) + (t.Y - bottomY) * (t.Y - bottomY))
            .ThenBy(t => t.X)
            .Select(t => new WorldPosData(t.X + 0.5f, t.Y + 0.5f))
            .ToArray();
    }
}
