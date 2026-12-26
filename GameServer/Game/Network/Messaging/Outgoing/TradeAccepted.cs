using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct TradeAccepted(bool[] MyOffer, bool[] YourOffer) : IOutgoingPacket {
    public PacketId ID => PacketId.TRADEACCEPTED;

    public void Write(ref SpanWriter wtr) {
        wtr.Write((short)MyOffer.Length);
        foreach (var included in MyOffer)
            wtr.Write(included);

        wtr.Write((short)YourOffer.Length);
        foreach (var included in YourOffer)
            wtr.Write(included);
    }
}
