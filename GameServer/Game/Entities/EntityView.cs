using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Events;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities;

// Components are looked up on every access. Adding or removing entities can relocate them in memory, so never keep
// a component ref across those operations
public readonly ref struct EntityView {
    public readonly World World;
    public readonly EntityId Id;
    public readonly int OwnerAccId;

    public ref Entity Entity => ref World.Entities.Get(Id);

    public ref EntityBehavior Behavior => ref World.EntityBehaviors.Get(Id);
    public ref EntityStats Stats => ref World.EntityStats.Get(Id);
    public ref EntityEvents Events => ref World.EntityEvents.Get(Id);
    public ref EntityCombat Combat => ref World.EntityCombat.Get(Id);
    public ref EntityConditions Conditions => ref World.EntityConditions.Get(Id);
    public ref EntityInventory Inventory => ref World.EntityInventories.Get(Id);

    public ref PlayerSight PlayerSight => ref World.PlayerSights.Get(Id);
    public ref PlayerProgress PlayerProgress => ref World.PlayerProgress.Get(Id);
    public ref PlayerTrade Trade => ref World.PlayerTrades.Get(Id);
    public ref PlayerChat PlayerChat => ref World.PlayerChat.Get(Id);

    public EntityView(World world, EntityId id) {
        World = world;
        Id = id;
        // ref var ally = ref world.AllyEntities.Get(id); // TODO: Ally entities
        // OwnerId = ally.OwnerId;
        // OwnerAccId = ally.OwnerAccId;
    }
}