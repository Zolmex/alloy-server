using Common;
using Common.Network;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.TELEPORT)]
public record Teleport : IIncomingPacket {
    public EntityId ObjectId;

    public void Read(ref SpanReader rdr) {
        ObjectId = EntityId.Read(ref rdr);
    }

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        var world = user.GameInfo.World;
        if (!world.Config.AllowTeleport) {
            user.SendError("You can't teleport in this world.");
            return;
        }

        if (ObjectId == user.GameInfo.PlayerId || !world.Users.ContainsKey(ObjectId))
            return;

        if (world.EntityConditions.Get(ObjectId).Has(ConditionEffectIndex.Invisible)) {
            user.SendError("You can't teleport to an invisible player.");
            return;
        }

        if (!user.TeleportTo(world.EntityStats.Get(ObjectId).Pos))
            user.SendError($"You can teleport again in {user.GetTeleportCooldown() / 1000 + 1} seconds.");
    }
}
