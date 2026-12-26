using Common.Network;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.CHANGETRADE)]
public record ChangeTrade : IIncomingPacket {
    public bool[] Offer;

    public void Read(ref SpanReader rdr) {
        Offer = ReadOffer(ref rdr);
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.ChangeTrade(Offer);
    }

    // Offers have a fixed size, anything else gets rejected by the trade
    public static bool[] ReadOffer(ref SpanReader rdr) {
        var ret = new bool[Math.Max((short)0, rdr.ReadInt16())];
        for (var i = 0; i < ret.Length; i++)
            ret[i] = rdr.ReadBoolean();
        return ret;
    }
}
