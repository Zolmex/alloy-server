using Common.Network;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.ACCEPTTRADE)]
public record AcceptTrade : IIncomingPacket {
    public bool[] MyOffer;
    public bool[] YourOffer;

    public void Read(ref SpanReader rdr) {
        MyOffer = ChangeTrade.ReadOffer(ref rdr);
        YourOffer = ChangeTrade.ReadOffer(ref rdr);
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.AcceptTrade(MyOffer, YourOffer);
    }
}
