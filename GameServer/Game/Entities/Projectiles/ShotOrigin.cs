using GameServer.Game.Entities.Components.Data;

namespace GameServer.Game.Entities.Projectiles;

// Where a player could have been when it shot. The client doesn't say when that was, only that it's between two Moves.
// Shared by every projectile that was shot between the same ones
public class ShotOrigin {
    public required int LastFrameAt { get; init; } // Before the first position of the path
    public TimedPos[] Path { get; set; } // Null until the next Move
}
