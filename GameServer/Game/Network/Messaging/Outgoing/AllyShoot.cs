using Common.Network;
using Common.Utilities.Collections;

namespace GameServer.Game.Network.Messaging.Outgoing;

// Another player's weapon. Only to show it, clients don't report what these hit
public readonly record struct AllyShoot(ushort BulletId, EntityId OwnerId, ushort ContainerType, float Angle, short Damage, bool IsInspired)
    : IOutgoingPacket {
    public PacketId ID => PacketId.ALLYSHOOT;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(BulletId);
        wtr.Write(OwnerId.Value);
        wtr.Write(ContainerType);
        wtr.Write(Angle);
        wtr.Write(Damage);
        wtr.Write(IsInspired);
    }
}
