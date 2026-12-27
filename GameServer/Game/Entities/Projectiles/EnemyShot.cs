using System.Numerics;

namespace GameServer.Game.Entities.Projectiles;

// Enemy projectile, as shown by the client of a single player
public struct EnemyShot {
    // Same as the client, both have to check the exact same positions
    public const int STEP_MS = 16;

    public readonly EnemyVolley Volley;
    public readonly ushort Id;
    public readonly int StartTime; // From the client's clock

    public int Steps; // Checked so far
    public Vector2 Pos; // On the last step
    public Vector2 PlayerPos;
    public bool IsOver;
    public bool HasHit; // Only once per player, even if it goes through
    public bool IsReported; // By the client
    public bool IsBlocked; // By an ally, so it only hits if the client says so

    private readonly Vector2 _startPos;
    private readonly int _index; // In the volley

    public EnemyShot(EnemyVolley volley, int index, int startTime, Vector2 startPos, Vector2 playerPos) {
        Volley = volley;
        Id = (ushort)(volley.FirstId + index);
        StartTime = startTime;
        PlayerPos = playerPos;
        _startPos = startPos;
        _index = index;
        Pos = GetPos(0); // Some paths don't start at the center
    }

    public readonly Vector2 GetPos(int step) {
        return _startPos + Volley.GetOffset(_index, step);
    }
}
