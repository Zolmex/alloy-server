using Common.Network;
using Common.Utilities.Collections;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.PLAYERHIT)]
public record PlayerHit : IIncomingPacket {
    public EntityId OwnerId;
    public ushort ProjectileId;

    public async Task Handle(User user) {
        if (user.State != ConnectionState.Ready || user.GameInfo.State != GameState.Playing)
            return;

        user.GameInfo.World.PlayerTimelines.Get(user.GameInfo.PlayerId).HandleHit(OwnerId, ProjectileId);
    }

    public void Read(ref SpanReader rdr) {
        OwnerId = EntityId.Read(ref rdr);
        ProjectileId = rdr.ReadUInt16();
    }
}
