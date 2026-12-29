using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct PartyInvite(string Name, int PartyId) : IOutgoingPacket {
    public PacketId ID => PacketId.PARTYINVITE;

    public void Write(ref SpanWriter wtr) {
        wtr.WriteUTF(Name);
        wtr.Write(PartyId);
    }
}
