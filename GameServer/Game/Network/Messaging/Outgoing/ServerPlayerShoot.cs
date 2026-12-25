using Common.Network;
using Common.Structs;
using Common.Utilities.Collections;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct ServerPlayerShoot(byte BulletId, EntityId OwnerId, int ContainerType, WorldPosData StartingPos, float Angle,
    short Damage) : IOutgoingPacket {
    public PacketId ID => PacketId.SERVERPLAYERSHOOT;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(BulletId);
        wtr.Write(OwnerId.Value);
        wtr.Write(ContainerType);
        wtr.Write(StartingPos);
        wtr.Write(Angle);
        wtr.Write(Damage);
    }
}
