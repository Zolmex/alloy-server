using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

// An entity that fights for a player. Players can't damage it, and it leaves the world together with its owner
public struct AllyEntity : IEntityIdentifiable, IDisposable {
    public EntityId Id { get; set; }

    public readonly EntityId OwnerId;
    public readonly int OwnerAccId;
    public readonly bool IsDecoy; // Enemies target it before any player

    public AllyEntity(World world, ref Entity en, EntityId ownerId, bool isDecoy) {
        Id = en.Id;
        OwnerId = ownerId;
        OwnerAccId = world.Users.TryGetValue(ownerId, out var owner) ? owner.GameInfo.Account.Id : -1;
        IsDecoy = isDecoy;
    }

    public void Dispose() {
    }
}
