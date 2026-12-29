using Common;
using Common.Network;
using Common.Resources.Xml;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.RESKIN)]
public record Reskin : IIncomingPacket {
    public int SkinId;

    public void Read(ref SpanReader rdr) {
        SkinId = rdr.ReadInt32();
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        var info = user.GameInfo;
        if (SkinId != 0) { // The default skin is always available
            if (!info.Account.OwnedSkins.Contains(SkinId)) {
                user.SendError("You don't own this skin.");
                return;
            }

            if (!XmlLibrary.SkinDescs.TryGetValue((ushort)SkinId, out var desc) ||
                desc.PlayerClassType != info.Char.ObjectType) {
                user.SendError("This skin is for another class.");
                return;
            }
        }

        info.Char.SkinType = (ushort)SkinId;
        info.World.UpdateSkin(info.PlayerId);
    }
}
