using Common.Network;
using Common.Utilities.Collections;

namespace GameServer.Game.Network.Messaging.Outgoing;

// What the camera follows, the player itself to go back to normal. Something that's controlled moves along with the player
public readonly record struct SetFocus(EntityId TargetId, bool IsControlled) : IOutgoingPacket {
    public PacketId ID => PacketId.SETFOCUS;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(TargetId.Value);
        wtr.Write(IsControlled);
    }
}
