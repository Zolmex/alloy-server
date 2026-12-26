using Common.Network;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.BUY)]
public record Buy : IIncomingPacket {
    public EntityId ObjectId;

    public void Read(ref SpanReader rdr) {
        ObjectId = EntityId.Read(ref rdr);
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        var error = user.Buy(ObjectId);
        user.SendPacket(error == null
            ? new BuyResult(BuyResult.SUCCESS, "Success!")
            : new BuyResult(BuyResult.ERROR_DIALOG, error));
    }
}
