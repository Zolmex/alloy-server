using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

// Something about the whole dungeon that clients show on their screen, like the keys that were found
public readonly record struct GlobalNotification(int Type, string Text) : IOutgoingPacket {
    public PacketId ID => PacketId.GLOBALNOTIFICATION;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(Type);
        wtr.WriteUTF(Text);
    }
}
