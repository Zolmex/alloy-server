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

        if (user.GameInfo.World.PlayerProgress.Get(user.GameInfo.PlayerId).Teleporting)
            return;

        ref var player = ref user.GameInfo.Player;
        player.Move(user.GameInfo.World, Pos.X, Pos.Y);
    }

    public void Read(ref SpanReader rdr) {
        Pos = WorldPosData.Read(ref rdr);
    }
}