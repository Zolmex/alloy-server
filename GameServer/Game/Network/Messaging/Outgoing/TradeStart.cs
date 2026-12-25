using Common.Network;
using Common.Structs;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct TradeStart(TradeItem[] MyItems, string YourName, TradeItem[] YourItems) : IOutgoingPacket {
    public PacketId ID => PacketId.TRADESTART;

    public void Write(ref SpanWriter wtr) {
        wtr.Write((short)MyItems.Length);
        foreach (var item in MyItems)
            item.Write(ref wtr);

        wtr.WriteUTF(YourName);
        wtr.Write((short)YourItems.Length);
        foreach (var item in YourItems)
            item.Write(ref wtr);
    }
}
