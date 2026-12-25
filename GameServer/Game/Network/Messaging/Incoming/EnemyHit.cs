using Common.Network;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.ENEMYHIT)]
public record EnemyHit : IIncomingPacket {
    public ushort ProjectileId;
    public EntityId TargetId;

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        var world = user.GameInfo.World;
        ref var target = ref world.Entities.Get(TargetId);
        if (target.Id == EntityId.Null || target.Type is not (EntityType.Enemy or EntityType.StaticObject))
            return;

        if (world.EntityCombat.Get(TargetId).Id == EntityId.Null) // Most scenery can't be damaged
            return;

        ref var enProjs = ref world.EntityProjectiles.Get(user.GameInfo.PlayerId);
        if (enProjs.Id == EntityId.Null)
            return;
            
        ref var proj = ref world.Projectiles.Get(enProjs.GetGlobalId(ProjectileId));
        if (proj.Id == EntityId.Null)
            return;

        // TODO: Validate hit position
        proj.TryHitEntity(TargetId);
    }

    public void Read(ref SpanReader rdr) {
        ProjectileId = rdr.ReadUInt16();
        TargetId = EntityId.Read(ref rdr);
    }
}