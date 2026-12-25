using Common.Network;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.JOINGUILD)]
public record JoinGuild : IIncomingPacket {
    public string GuildName;

    public void Read(ref SpanReader rdr) {
        GuildName = rdr.ReadUTF();
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.SendGuildResult(user.JoinGuild(GuildName));
    }
}
