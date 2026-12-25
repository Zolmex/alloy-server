using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct TradeRequested(string Name) : IOutgoingPacket {
    public PacketId ID => PacketId.TRADEREQUESTED;

    public void Write(ref SpanWriter wtr) {
        wtr.WriteUTF(Name);
    }
}
