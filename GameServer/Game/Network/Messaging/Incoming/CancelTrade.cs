using Common.Network;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.CANCELTRADE)]
public record CancelTrade : IIncomingPacket {
    public void Read(ref SpanReader rdr) { }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.CancelTrade();
    }
}
