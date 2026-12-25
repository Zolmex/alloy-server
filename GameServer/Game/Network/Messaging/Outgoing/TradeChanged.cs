using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct TradeChanged(bool[] Offer) : IOutgoingPacket {
    public PacketId ID => PacketId.TRADECHANGED;

    public void Write(ref SpanWriter wtr) {
        wtr.Write((short)Offer.Length);
        foreach (var included in Offer)
            wtr.Write(included);
    }
}
