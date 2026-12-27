#region

using Common.Network;
using GameServer.Game.Entities.Components.Data;

#endregion

namespace GameServer.Game.Network.Messaging.Incoming;

// Everything that happened on the client's screen since the last one. Sent after every tick, when the player gets hit and
// before acknowledging a Goto
[Packet(PacketId.MOVE)]
public record Move : IIncomingPacket {
    public int TickId; // Last one that was handled
    public TimedPos[] Volleys; // When and where each EnemyShoot was shown
    public TimedPos[] Samples; // Where the player was

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.GameInfo.World.PlayerTimelines.Get(user.GameInfo.PlayerId).HandleMove(user, TickId, Volleys, Samples);
    }

    public void Read(ref SpanReader rdr) {
        TickId = rdr.ReadInt32();
        Volleys = TimedPos.ReadArray(ref rdr);
        Samples = TimedPos.ReadArray(ref rdr);
    }
}
