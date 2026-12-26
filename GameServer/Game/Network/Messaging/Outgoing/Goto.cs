using Common.Network;
using Common.Structs;
using Common.Utilities.Collections;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct Goto(EntityId ObjectId, WorldPosData Pos) : IOutgoingPacket {
    public PacketId ID => PacketId.GOTO;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(ObjectId.Value);
        wtr.Write(Pos);
    }
}
