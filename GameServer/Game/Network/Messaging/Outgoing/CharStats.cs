using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

// Everything that the player's character has done, as XML. Same elements as in the death screen
public readonly record struct CharStats(string Xml) : IOutgoingPacket {
    public PacketId ID => PacketId.CHARSTATS;

    public void Write(ref SpanWriter wtr) {
        wtr.WriteUTF(Xml);
    }
}
