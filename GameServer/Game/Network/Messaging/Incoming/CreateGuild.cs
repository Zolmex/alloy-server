using Common.Network;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.CREATEGUILD)]
public record CreateGuild : IIncomingPacket {
    public string Name;

    public void Read(ref SpanReader rdr) {
        Name = rdr.ReadUTF();
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.SendGuildResult(user.CreateGuild(Name));
    }
}
