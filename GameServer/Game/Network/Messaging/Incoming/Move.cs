#region

using Common.Network;
using Common.Structs;
using GameServer.Game.Entities.Extensions;

#endregion

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.MOVE)]
public record Move : IIncomingPacket {
    public WorldPosData Pos;

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.MoveFromClient(Pos);
    }

    public void Read(ref SpanReader rdr) {
        Pos = WorldPosData.Read(ref rdr);
    }
}