using Common.Network;

namespace GameServer.Game.Network.Messaging.Outgoing;

public readonly record struct AccountList(int AccountListId, int[] AccountIDs) : IOutgoingPacket {
    public const int Locked = 0;
    public const int Ignored = 1;
    public PacketId ID => PacketId.ACCOUNTLIST;

    public void Write(ref SpanWriter wtr) {
        wtr.Write(AccountListId);
        wtr.Write((short)AccountIDs.Length);
        foreach (var id in AccountIDs)
            wtr.WriteUTF(id.ToString()); // The client reads ids as text
    }
}