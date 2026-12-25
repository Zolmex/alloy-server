using Common.Network;
using Common.Utilities.Collections;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct Notification(EntityId ObjectId, string Txt, int Color)
    : IOutgoingPacket {
    public PacketId ID => PacketId.NOTIFICATION;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(ObjectId.Value);
        wtr.WriteUTF(Txt);
        wtr.WriteColor(Color);
    }
}