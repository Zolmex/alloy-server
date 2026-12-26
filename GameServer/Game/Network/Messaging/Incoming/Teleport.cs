using Common.Network;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.TELEPORT)]
public record Teleport : IIncomingPacket {
    public EntityId ObjectId;

    public void Read(ref SpanReader rdr) {
        ObjectId = EntityId.Read(ref rdr);
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.TeleportToPlayer(ObjectId);
    }
}
