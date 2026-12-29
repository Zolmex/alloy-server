using System.Xml.Linq;
using Common.Network;
using Common.Utilities;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.REQUESTCHARSTATS)]
public record RequestCharStats : IIncomingPacket {
    public void Read(ref SpanReader rdr) {
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.SendPacket(new CharStats(user.GameInfo.Char.ToStatsXml().ToString(SaveOptions.DisableFormatting)));
    }
}
