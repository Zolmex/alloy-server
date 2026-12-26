using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct InvitedToGuild(string Name, string GuildName) : IOutgoingPacket {
    public PacketId ID => PacketId.INVITEDTOGUILD;

    public void Write(ref SpanWriter wtr) {
        wtr.WriteUTF(Name);
        wtr.WriteUTF(GuildName);
    }
}
