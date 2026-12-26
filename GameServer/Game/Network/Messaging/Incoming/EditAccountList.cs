using Common.Network;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.EDITACCOUNTLIST)]
public record EditAccountList : IIncomingPacket {
    public int AccountListId;
    public bool Add;
    public EntityId ObjectId;

    public void Read(ref SpanReader rdr) {
        AccountListId = rdr.ReadInt32();
        Add = rdr.ReadBoolean();
        ObjectId = EntityId.Read(ref rdr);
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing ||
            !user.GameInfo.World.Users.TryGetValue(ObjectId, out var target))
            return;

        var error = user.EditAccountList(AccountListId, target.GameInfo.Account, Add);
        if (error != null)
            user.SendError(error);
    }
}
