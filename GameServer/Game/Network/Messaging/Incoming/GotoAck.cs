using Common.Network;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.GOTOACK)]
public record GotoAck : IIncomingPacket {
    public int Time;

    public void Read(ref SpanReader rdr) {
        Time = rdr.ReadInt32();
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.GameInfo.World.PlayerProgress.Get(user.GameInfo.PlayerId).Teleporting = false;
    }
}
