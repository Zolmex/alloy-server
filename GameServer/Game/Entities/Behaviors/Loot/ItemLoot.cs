using Common;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Utilities;
using GameServer.Game.Entities.Components.Data;

namespace GameServer.Game.Entities.Behaviors.Loot;

public class ItemLoot : ILoot {
    private static readonly Logger _log = new(typeof(ItemLoot));

    private readonly string _objectId;
    private readonly float _dropChance;
    private readonly float _threshold;
    
    // Threshold is the fraction of the enemy's health that has to be dealt as damage to be able to get this item
    public ItemLoot(string objectId, float dropChance, float threshold = 0) {
        _objectId = objectId;
        _dropChance = dropChance;
        _threshold = threshold;
    }
    
    public void Populate(ref EntityView host, ref Queue<Item> drops, ref DamageRecord record,
        LootBoosts boosts) {
        if ((float)record.DamageDealt / host.Stats.GetInt(StatType.MaxHP) < _threshold)
            return;
        
        if (!boosts.Roll(_dropChance))
            return;

        var item = XmlLibrary.Id2Item(_objectId);
        if (item == null) {
            _log.Warn($"Loot item '{_objectId}' not found");
            return;
        }

        drops.Enqueue(new Item(boosts.UpgradeTier(item).Root));
    }
}
