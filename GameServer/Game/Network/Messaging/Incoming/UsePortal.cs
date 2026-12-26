using Common.Network;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.USEPORTAL)]
public record UsePortal : IIncomingPacket {
    public EntityId ObjectId;

    public async Task Handle(User user) {
        if (user.GameInfo.State != GameState.Playing)
            return;

        ref var portalData = ref user.GameInfo.World.PortalDatas.Get(ObjectId);
        if (portalData.Id == EntityId.Null)
            return;

        // The client disconnects when it receives a failure, so errors are sent as text
        var world = portalData.GetWorldInstance(user);
        if (world == null)
            user.SendError("This portal leads nowhere.");
        else if (world.Deleted)
            user.SendError("This world is closed.");
        else if (portalData.Disabled)
            user.SendError("This portal is disabled.");
        else if (PortalData.IsFull(world))
            user.SendError("This world is full.");
        else {
            if (world is Realm)
                CountDungeon(user);
            user.ReconnectTo(world);
        }
    }

    // Dungeons are completed by going back to the realm, unless it's through one of the portals at their entrance
    private void CountDungeon(User user) {
        var world = user.GameInfo.World;
        if (world is Nexus or Vault or GuildHall or Realm or TestWorld ||
            world.Entities.Get(ObjectId).Desc.ObjectId.Contains("Cowardice"))
            return;

        var completions = user.GameInfo.Char.DungeonStats.Completions;
        completions[world.Config.Name] = completions.GetValueOrDefault(world.Config.Name) + 1;
    }

    public void Read(ref SpanReader rdr) {
        ObjectId = EntityId.Read(ref rdr);
    }
}