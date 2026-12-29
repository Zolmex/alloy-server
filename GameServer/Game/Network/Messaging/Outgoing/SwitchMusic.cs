using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

// While already in the world, MapInfo has the one that it starts with
public readonly record struct SwitchMusic(string Music) : IOutgoingPacket {
    public PacketId ID => PacketId.SWITCHMUSIC;

    public void Write(ref SpanWriter wtr) {
        wtr.WriteUTF(Music);
    }
}
