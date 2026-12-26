using System;
using System.Buffers;
using Common;
using Common.Database;
using Common.Database.Models;
using Common.Game;
using Common.Resources.World;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

public struct EntityInventory : IEntityIdentifiable, IDisposable {
    public const int ABILITY_SLOT = 1;
    public const int FIRST_BAG_SLOT = 4; // Slots before this one are equipment
    public const int BACKPACK_SLOT = 12;
    public const int HEALTH_POTION = 2594;
    public const int MAGIC_POTION = 2595;
    public const int HEALTH_POTION_SLOT = 255;
    public const int MAGIC_POTION_SLOT = 254;
    public const int MAX_POTIONS = 6;

    public EntityId Id { get; set; }

    public readonly List<int> OwnerAccIds = [];
    public readonly int Size => _size;
    public readonly int HealthPotions => _potionStacks[0];
    public readonly int MagicPotions => _potionStacks[1];
    public Item this[int slot] {
        get {
            if (slot < 0 || slot >= _size)
                return null;
            return _items[slot];
        }
    }

    private readonly World _world;
    private readonly int _size;
    private readonly int[] _slotTypes;
    private readonly Item[] _items;
    private readonly int[] _potionStacks;
    private BitMask256 _itemUpdates;
    private bool _potionUpdate;

    public EntityInventory(World world, ref Entity en, int size) {
        Id = en.Id;
        _world = world;
        _size = size;
        
        _slotTypes = ArrayPool<int>.Shared.Rent(size);
        Array.Fill(_slotTypes, 0);
        _items = ArrayPool<Item>.Shared.Rent(size);
        Array.Fill(_items, null);
        _potionStacks = ArrayPool<int>.Shared.Rent(2);
        Array.Fill(_potionStacks, 0);
    }

    public void Init(Span<int> slotTypes, Span<int> itemTypes) {
        slotTypes.CopyTo(_slotTypes);
        for (var i = 0; i < itemTypes.Length; i++) {
            var itemType = itemTypes[i];
            if (itemType == -1)
                continue;

            _items[i] = new Item(XmlLibrary.ItemDescs[(ushort)itemType].Root);
        }
    }

    public void SetPotions(int healthPotions, int magicPotions) {
        _potionStacks[0] = Math.Clamp(healthPotions, 0, MAX_POTIONS);
        _potionStacks[1] = Math.Clamp(magicPotions, 0, MAX_POTIONS);
        _potionUpdate = true;
    }

    public void SetItem(int slot, Item item) {
        if (!IsEquippable(item, slot))
            return;
        
        _items[slot] = item;
        _itemUpdates.Set(slot);
    }
    
    public void SetItems(IEnumerable<Item> items) {
        var slot = 0;
        foreach (var item in items) {
            SetItem(slot, item);
            slot++;
        }
    }

    public readonly bool IsValidSlot(int slot) {
        return slot >= 0 && slot < _size;
    }

    public readonly bool IsEmpty() {
        for (var i = 0; i < _size; i++)
            if (_items[i] != null)
                return false;
        return true;
    }

    // An empty slot can always be left empty, so null items are valid anywhere
    public readonly bool IsEquippable(Item item, int slot) {
        if (!IsValidSlot(slot))
            return false;

        var slotType = _slotTypes[slot];
        return item == null || slotType == 0 || slotType == item.SlotType;
    }

    // Returns -1 when there's no room left. Equipment slots are never considered
    public readonly int GetFreeSlot(int firstSlot = FIRST_BAG_SLOT, int lastSlot = BACKPACK_SLOT) {
        for (var i = firstSlot; i < Math.Min(lastSlot, _size); i++)
            if (_items[i] == null)
                return i;
        return -1;
    }

    public bool StackPotion(Item item) {
        if (item == null || item.ObjectType is not (HEALTH_POTION or MAGIC_POTION) || item.Doses > 1)
            return false;
        
        var stackIdx = item.ObjectType == HEALTH_POTION ? 0 : 1;
        if (_potionStacks[stackIdx] >= MAX_POTIONS)
            return false;

        _potionStacks[stackIdx]++;
        _potionUpdate = true;
        return true;
    }

    public Item UnstackPotion(int slotFrom) {
        if (slotFrom is not (HEALTH_POTION_SLOT or MAGIC_POTION_SLOT))
            return null;

        var stackIdx = slotFrom == HEALTH_POTION_SLOT ? 0 : 1;
        if (_potionStacks[stackIdx] <= 0)
            return null;

        _potionStacks[stackIdx]--;
        _potionUpdate = true;

        var itemType = slotFrom == HEALTH_POTION_SLOT ? HEALTH_POTION : MAGIC_POTION;
        return new Item(XmlLibrary.ItemDescs[(ushort)itemType].Root);
    }

    public void SwapSlots(int slot1, int slot2) {
        if (!IsValidSlot(slot1) || !IsValidSlot(slot2))
            return;
        
        var temp = _items[slot1];
        _items[slot1] = _items[slot2];
        _items[slot2] = temp;
        _itemUpdates.Set(slot1);
        _itemUpdates.Set(slot2);
    }

    // Moves as many doses as possible to another item of the same type, see Item.CanStackOn. The rest stay where they were
    public static void MoveDoses(ref EntityInventory from, int fromSlot, ref EntityInventory to, int toSlot) {
        var source = from[fromSlot];
        var target = to[toSlot];
        var sourceDoses = Math.Max(source.Doses, 1); // It's one dose when it doesn't say how many
        var targetDoses = Math.Max(target.Doses, 1);
        var moved = Math.Min(sourceDoses, target.MaxDoses - targetDoses);
        target.Doses = targetDoses + moved;
        to.UpdateSlot(toSlot);

        source.Doses = sourceDoses - moved;
        if (source.Doses == 0)
            from.SetItem(fromSlot, null);
        else
            from.UpdateSlot(fromSlot);
    }

    // Item data can change without the item leaving its slot
    public void UpdateSlot(int slot) {
        if (IsValidSlot(slot))
            _itemUpdates.Set(slot);
    }

    public bool OwnedBy(int accId) {
        return OwnerAccIds.Count == 0 || OwnerAccIds.Contains(accId);
    }
    
    public void Tick(ref RealmTime time) {
        ref var stats = ref _world.EntityStats.Get(Id);
        if (stats.Id == EntityId.Null)
            return;

        if (_potionUpdate) {
            stats.Set(StatType.HealthPotionStack, _potionStacks[0]);
            stats.Set(StatType.MagicPotionStack, _potionStacks[1]);
            _potionUpdate = false;
        }

        if (_itemUpdates.IsEmpty)
            return;
        
        var equipmentChanged = false;
        for (var i = 0; i < _size; i++)
            if (_itemUpdates.IsSet(i)) {
                equipmentChanged |= i < FIRST_BAG_SLOT;

                // Backpack slots don't follow the inventory ones, Inventory11 is followed by Attack
                var statType = i < BACKPACK_SLOT
                    ? StatType.Inventory0 + i
                    : StatType.Backpack0 + (i - BACKPACK_SLOT);
                stats.Set(statType, _items[i]?.ObjectType ?? -1);
                stats.Set(StatType.InventoryData0 + i, _items[i]?.ExportString());
            }

        _itemUpdates.Clear();
        if (equipmentChanged && _world.Entities.Get(Id).Type == EntityType.Player)
            _world.UpdateStatBonuses(Id);
    }

    public void Load(int[] itemTypes, byte[] itemDatas) {
        var items = ReadItems(itemTypes, itemDatas);
        for (var i = 0; i < _size; i++)
            SetItem(i, i < items.Length ? items[i] : null);
    }

    public readonly (int[] ItemTypes, byte[] ItemDatas) Save() {
        return WriteItems(_items.AsSpan(0, _size));
    }

    // How a list of items is stored in the database. Empty slots are saved as an item without any fields
    public static Item[] ReadItems(int[] itemTypes, byte[] itemDatas) {
        var ret = new Item[itemTypes?.Length ?? 0];
        using var stream = new MemoryStream(itemDatas ?? []);
        using var rdr = new BinaryReader(stream);
        for (var i = 0; i < ret.Length; i++) {
            var hasData = stream.Position < stream.Length;
            if (itemTypes[i] == -1 || !XmlLibrary.ItemDescs.TryGetValue((ushort)itemTypes[i], out var desc)) {
                if (hasData)
                    rdr.ReadByte();
                continue;
            }

            ret[i] = new Item(desc.Root);
            if (hasData)
                ret[i].Import(rdr);
        }

        return ret;
    }

    public static (int[] ItemTypes, byte[] ItemDatas) WriteItems(ReadOnlySpan<Item> items) {
        var itemTypes = new int[items.Length];
        var itemDatas = new List<byte>();
        for (var i = 0; i < items.Length; i++) {
            var item = items[i];
            if (item == null) {
                itemTypes[i] = -1;
                itemDatas.Add(0);
                continue;
            }

            itemTypes[i] = item.ObjectType;
            item.Export(itemDatas);
        }

        return (itemTypes, itemDatas.ToArray());
    }

    public readonly void Save(Character chr) {
        (chr.ItemTypes, chr.ItemDatas) = Save();
        chr.HealthPotions = _potionStacks[0];
        chr.MagicPotions = _potionStacks[1];
    }

    public void Dispose() {
        ArrayPool<int>.Shared.Return(_slotTypes);
        ArrayPool<Item>.Shared.Return(_items, true);
        ArrayPool<int>.Shared.Return(_potionStacks);
    }
}
