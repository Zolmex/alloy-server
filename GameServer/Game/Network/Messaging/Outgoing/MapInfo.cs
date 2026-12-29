using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct MapInfo(
    int MapWidth,
    int MapHeight,
    string Name,
    string DisplayName,
    int Difficulty,
    uint Seed,
    int Background,
    bool AllowPlayerTeleport,
    bool ShowDisplays,
    string Music) : IOutgoingPacket {
    public PacketId ID => PacketId.MAPINFO;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(MapWidth);
        wtr.Write(MapHeight);
        wtr.WriteUTF(Name);
        wtr.WriteUTF(DisplayName);
        wtr.Write(Difficulty);
        wtr.Write(Seed);
        wtr.Write(Background);
        wtr.Write(AllowPlayerTeleport);
        wtr.Write(ShowDisplays);
        wtr.WriteUTF(Music);
    }
}