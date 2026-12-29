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

// Shot by a player or its abilities. The ones from enemies are EnemyShots
public struct Projectile : IEntityIdentifiable, IDisposable {
    // Clients see their shots later than the server, so the hits can also arrive after the shot is over here
    private const int LATE_HITS_MS = 2000;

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
    public (ConditionEffectIndex, int)[] Effects;
    
    public ushort LocalId;

    private readonly World _world;
    
    public Projectile(World world, WorldPosData startPos, EntityId ownerId, ref RealmTime time) {
        _world = world;
        StartPos = startPos;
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
        return time.TotalElapsedMs >= EndTime + LATE_HITS_MS;
    }

    public void TryHitEntity(EntityId enId) {
        if (!MultiHit && Hit.Count != 0) // Projectile stopped at its first target
            return;

        if (Hit.Add(enId, true) == -1)
            return;

        // Clients show the damage of their own hits by themselves
        _world.HitEntity(enId, OwnerId, OwnerAccId, Damage, Effects, false, ArmorPiercing);
    }

    public void Dispose() {
        Hit.Dispose();
    }
}