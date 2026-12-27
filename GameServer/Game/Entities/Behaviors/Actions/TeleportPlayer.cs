using Common.Game;
using Common.Structs;
using GameServer.Game.Entities.Extensions;

namespace GameServer.Game.Entities.Behaviors.Actions;

// Moves every player in range. The position is relative to the host unless it's a map position
public record TeleportPlayer : BehaviorScript {
    private readonly bool _isMapPosition;
    private readonly float _rangeSqr;
    private readonly float _x;
    private readonly float _y;

    public TeleportPlayer(float range, float x, float y, bool isMapPosition = false) {
        _rangeSqr = range * range;
        _x = x;
        _y = y;
        _isMapPosition = isMapPosition;
    }

    public override BehaviorTickState Tick(ref EntityView host, ref RealmTime time) {
        var pos = host.Stats.Pos;
        var target = _isMapPosition ? new WorldPosData(_x, _y) : new WorldPosData(pos.X + _x, pos.Y + _y);
        var teleported = false;
        foreach (var user in host.World.Map.GetUsersWithin(pos, _rangeSqr).ToList()) { // They get moved while going through them
            if (host.World.PlayerTimelines.Get(user.GameInfo.PlayerId).IsTeleporting) // Its client hasn't moved yet
                continue;

            teleported |= user.TeleportTo(target, true);
        }

        return teleported ? BehaviorTickState.BehaviorActive : BehaviorTickState.BehaviorFailed;
    }
}
