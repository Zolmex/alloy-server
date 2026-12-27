using System.Numerics;
using Common;
using Common.Game;
using Common.Projectiles.ProjectilePaths;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Worlds;
using GameServer.Utilities;

namespace GameServer.Game.Entities.Projectiles;

public struct Projectile : IEntityIdentifiable, IDisposable {
    public const float HIT_DIST_SQR = 0.5f * 0.5f;

    // Players report their own hits, enemies aren't exactly here on their screens. This is only for clients that don't
    // report them, so it has to be a clear hit
    private const float UNREPORTED_HIT_DIST_SQR = 0.25f * 0.25f;
    
    public EntityId Id { get; set; }

    public readonly WorldPosData StartPos;
    public readonly EntityId OwnerId;
    public readonly int OwnerAccId;
    public readonly long StartTime;
    public readonly PooledList<EntityId> Hit = [];
    
    public ProjectilePath Path;
    public float Angle;
    public int Damage;
    public int LifetimeMs;
    public long EndTime;
    public bool MultiHit;
    public bool ArmorPiercing;
    public bool ServerHits; // Player projectile that has to look for its own targets
    public (ConditionEffectIndex, int)[] Effects;
    
    public ushort LocalId;

    private readonly World _world;
    private Vector2 _lastPos;
    
    public Projectile(World world, WorldPosData startPos, EntityId ownerId, ref RealmTime time) {
        _world = world;
        StartPos = startPos;
        _lastPos = startPos;
        OwnerId = ownerId;
        StartTime = time.TotalElapsedMs;
        var user = _world.Users.TryGetValue(OwnerId, out var userOwner);
        OwnerAccId = user ? userOwner.GameInfo.Account.Id : -1;
    }

    public void SetProps(ProjectilePath path, float angle, int damage, int lifetimeMs, bool multiHit, bool armorPiercing,
        (ConditionEffectIndex, int)[] effects) {
        Angle = angle.Deg2Rad();
        Damage = damage;
        Path = path;
        LifetimeMs = lifetimeMs;
        EndTime = StartTime + lifetimeMs;
        MultiHit = multiHit;
        ArmorPiercing = armorPiercing;
        Effects = effects;
    }

    public void SetLocalId(ushort localId) {
        LocalId = localId;
    }

    public bool Tick(ref RealmTime time) {
        if (time.TotalElapsedMs >= EndTime)
            return true;

        if (!MultiHit && Hit.Count != 0)
            return false;

        var pos = StartPos + Path.PositionAt((int)(time.TotalElapsedMs - StartTime), LocalId, Angle);
        if (ServerHits) {
            HitEnemies(pos.ToWorldPos());
            return false;
        }

        var targets = _world.EntityProjectiles.Get(OwnerId);
        if (targets.Id == EntityId.Null)
            return true;
        
        foreach (var targetId in targets.TargetIds) {
            if (!MultiHit && Hit.Count != 0)
                break;

            ref var targetStats = ref _world.EntityStats.Get(targetId);
            if (DistSqrToPath(targetStats.Pos, _lastPos, pos) <= UNREPORTED_HIT_DIST_SQR)
                TryHitEntity(targetId);
        }

        _lastPos = pos;
        return false;
    }

    // Fast projectiles would skip over players if only their position on each tick was checked
    private static float DistSqrToPath(Vector2 point, Vector2 from, Vector2 to) {
        var path = to - from;
        var lengthSqr = path.LengthSquared();
        var progress = lengthSqr == 0 ? 0 : Math.Clamp(Vector2.Dot(point - from, path) / lengthSqr, 0f, 1f);
        return Vector2.DistanceSquared(point, from + path * progress);
    }

    private void HitEnemies(WorldPosData pos) {
        foreach (var en in _world.Map.GetEntitiesWithin(pos, HIT_DIST_SQR))
            if (en.Type == EntityType.Enemy)
                TryHitEntity(en.Id);

        var tile = _world.Map[(int)pos.X, (int)pos.Y];
        if (tile.Exists && tile.ObjectId != EntityId.Null &&
            _world.EntityCombat.Get(tile.ObjectId).Id != EntityId.Null) // Destructible wall
            TryHitEntity(tile.ObjectId);
    }

    public void TryHitEntity(EntityId enId) {
        if (!MultiHit && Hit.Count != 0) // Projectile stopped at its first target
            return;

        if (Hit.Add(enId, true) == -1)
            return;

        // Clients show the damage of their own hits on enemies, but not the damage they take
        var showText = _world.Users.ContainsKey(enId);
        _world.HitEntity(enId, OwnerId, OwnerAccId, Damage, Effects, showText, ArmorPiercing);
    }

    public void Dispose() {
        Hit.Dispose();
    }
}