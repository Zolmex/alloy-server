using Common.Network;
using Common.Structs;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.USEITEM)]
public record UseItem : IIncomingPacket {
    public int Time;
    public SlotObjectData Slot;
    public WorldPosData UsePos;
    public byte UseType;

    public void Read(ref SpanReader rdr) {
        Time = rdr.ReadInt32();
        Slot = SlotObjectData.Read(ref rdr);
        UsePos = WorldPosData.Read(ref rdr);
        UseType = rdr.ReadByte();
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        user.SendPacket(new InvResult(user.UseItem(Slot, UsePos, UseType) ? 0 : 1));
    }
}
