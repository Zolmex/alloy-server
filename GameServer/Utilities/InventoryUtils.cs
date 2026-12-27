namespace GameServer.Utilities;

public static class InventoryUtils {
    private const ushort DROP_BAG = 0x0500;
    private const ushort SOULBOUND_DROP_BAG = 0x0503;

    // Indexed by the BagType of the items, these are the objects called "Loot Bag N" and "Loot Bag N Boost"
    private static readonly ushort[] _lootBags = [0x0500, 0x0506, 0x0507, 0x0508, 0x0509, 0x050B, 0x050C, 0x050E, 0x050F, 0x06AC];
    private static readonly ushort[] _boostedLootBags = [0x06AD, 0x06AE, 0x06BA, 0x06BB, 0x06BD, 0x06BE, 0x0510, 0x06BC, 0x06BF, 0x06C0];

    // Which one is used when there are items with different types. White bags (6) go above all of the others
    private static readonly int[] _bagWeights = [0, 1, 2, 3, 4, 5, 9, 6, 7, 8];

    public static ushort GetLootBag(int bagType, bool boosted) {
        return (boosted ? _boostedLootBags : _lootBags)[IsValidBag(bagType) ? bagType : 0];
    }

    // For items dropped by players
    public static ushort GetDropBag(bool soulbound) {
        return soulbound ? SOULBOUND_DROP_BAG : DROP_BAG;
    }

    public static int GetBestBagType(int bagType, int otherType) {
        return IsValidBag(otherType) && _bagWeights[otherType] > _bagWeights[bagType] ? otherType : bagType;
    }

    private static bool IsValidBag(int bagType) {
        return bagType >= 0 && bagType < _lootBags.Length;
    }
}
