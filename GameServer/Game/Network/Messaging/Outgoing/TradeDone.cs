using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct TradeDone(int Code, string Description) : IOutgoingPacket {
    public const int SUCCESSFUL = 0;
    public const int CANCELED = 1;
    public const int ERROR = 2;
    public PacketId ID => PacketId.TRADEDONE;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(Code);
        wtr.WriteUTF(Description);
    }
}
