using Common.Game;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

public struct PlayerTrade : IEntityIdentifiable, IDisposable {
    public const int SLOT_COUNT = 12;

    public EntityId Id { get; set; }

    public readonly bool IsTrading => PartnerId != EntityId.Null;

    public EntityId PartnerId;
    public bool[] Offer; // Slots included in the trade
    public bool Accepted;
    public long NextAccept;

    public EntityId RequestFrom; // Last player that wanted to trade with this one
    public long RequestExpires;

    private readonly World _world;

    public PlayerTrade(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
    }

    public void Start(EntityId partnerId) {
        PartnerId = partnerId;
        Offer = new bool[SLOT_COUNT];
        Accepted = false;
        NextAccept = 0;
        RequestFrom = EntityId.Null;
    }

    public void Reset() {
        PartnerId = EntityId.Null;
        Offer = null;
        Accepted = false;
    }

    public void Tick(ref RealmTime time) {
        if (RequestFrom == EntityId.Null || time.TotalElapsedMs < RequestExpires)
            return;

        if (_world.Users.TryGetValue(RequestFrom, out var requester) && _world.Users.TryGetValue(Id, out var user))
            requester.SendInfo($"Trade to {user.GameInfo.Account?.Name} has timed out");
        RequestFrom = EntityId.Null;
    }

    public void Dispose() {
    }
}
