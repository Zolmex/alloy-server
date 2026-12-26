using Common.Network;
using Common.Structs;
using Common.Utilities.Collections;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct Death(int AccountId, int CharId, string KilledBy) : IOutgoingPacket {
    public PacketId ID => PacketId.DEATH;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(AccountId);
        wtr.Write(CharId);
        wtr.WriteUTF(KilledBy);
    }
}
