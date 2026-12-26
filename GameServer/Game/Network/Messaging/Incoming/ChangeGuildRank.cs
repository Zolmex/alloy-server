using Common.Network;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.CHANGEGUILDRANK)]
public record ChangeGuildRank : IIncomingPacket {
    public string Name;
    public int GuildRank;

    public void Read(ref SpanReader rdr) {
        Name = rdr.ReadUTF();
        GuildRank = rdr.ReadInt32();
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.SendGuildResult(user.ChangeGuildRank(Name, GuildRank));
    }
}
