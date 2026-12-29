using Common;
using Common.Game;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Systems;

// What abilities leave behind in the world. Everything except poisons is an ally entity
public class AbilityObjectManager(World world) {
    public const int DEFAULT_LIFETIME_MS = 10_000;

    private const int SCRIPTED_LIFETIME_MS = 60_000; // Only in case that the script doesn't get to do it

    private const ushort TRAP_TYPE = 0x0711; // Invisible, the client only sees its effects
    private const int TRAP_PULSE_MS = 500;
    private const int POISON_FIRST_TICK_MS = 200;
    private const int POISON_TICK_MS = 800;
    private const float DECOY_SPEED = 5f; // Tiles per second for each point of speed in the XMLs
    private const int DECOY_MOVE_MS = 2000;
    private const int DECOY_BURST_MS = 250; // Before it disappears
    private const float PET_SPEED = 8f;
    private const float PET_FOLLOW_RADIUS_SQR = 4f * 4f;
    private const float PET_LOST_RADIUS_SQR = 15f * 15f; // The owner teleported

    private readonly List<Trap> _traps = [];
    private readonly List<Poison> _poisons = [];
    private readonly List<Summon> _summons = [];

    private enum SummonKind {
        Decoy,
        Pet,
        Tossed
    }

    private class Trap {
        public EntityId Id;
        public float Radius;
        public int Damage;
        public (ConditionEffectIndex, int)[] Effects;
        public int Color;
        public long ExpiresAt;
        public long NextPulseAt;
        public bool Armed;
    }

    private class Poison {
        public EntityId TargetId;
        public EntityId OwnerId;
        public int OwnerAccId;
        public int RemainingDamage;
        public int TickDamage;
        public long NextTickAt;
    }

    private class Summon {
        public SummonKind Kind;
        public EntityId Id;
        public ushort ObjectType;
        public long ExpiresAt;

        // Only decoys use these
        public WorldPosData StartPos;
        public WorldPosData Velocity;
        public float MaxDistanceSqr;
        public long MovesUntil;
        public bool Burst;
        public Item Item;
        public int NumShots;
    }

    public void AddTrap(EntityId ownerId, WorldPosData pos, float radius, int damage,
        (ConditionEffectIndex, int)[] effects, int color, int lifetimeMs) {
        if (!CanSpawn(ownerId, pos))
            return;

        var now = GameLogic.WorldTime.TotalElapsedMs;
        _traps.Add(new Trap {
            Id = world.SpawnAlly(TRAP_TYPE, ownerId, pos),
            Radius = radius,
            Damage = damage,
            Effects = effects,
            Color = color,
            ExpiresAt = now + lifetimeMs,
            NextPulseAt = now + 1 // Next tick, the client has to know about the trap first
        });
    }

    // The defense of the target is only subtracted once, from the total damage
    public void AddPoison(EntityId targetId, EntityId ownerId, int ownerAccId, int damage, int durationMs, int wisdom) {
        ref var combat = ref world.EntityCombat.Get(targetId);
        if (combat.Id == EntityId.Null || damage <= 0)
            return;

        damage = (int)AbilityHelpers.UseWisMod(combat.ApplyDefense(damage, false), wisdom);
        _poisons.Add(new Poison {
            TargetId = targetId,
            OwnerId = ownerId,
            OwnerAccId = ownerAccId,
            RemainingDamage = damage,
            TickDamage = Math.Max(1, durationMs > 0 ? (int)(damage * 1000L / durationMs) : damage),
            NextTickAt = GameLogic.WorldTime.TotalElapsedMs + POISON_FIRST_TICK_MS
        });
    }

    // The angle is in radians
    public void AddDecoy(EntityId ownerId, ushort objectType, float angle, float speed, float maxDistance, int durationMs,
        Item item, int numShots) {
        var now = GameLogic.WorldTime.TotalElapsedMs;
        var pos = world.EntityStats.Get(ownerId).Pos;
        var id = world.SpawnAlly(objectType, ownerId, pos, true);
        ref var ownerStats = ref world.EntityStats.Get(ownerId);
        ref var stats = ref world.EntityStats.Get(id);
        stats.Set(StatType.Tex1, ownerStats.GetInt(StatType.Tex1));
        stats.Set(StatType.Tex2, ownerStats.GetInt(StatType.Tex2));

        _summons.Add(new Summon {
            Kind = SummonKind.Decoy,
            Id = id,
            ObjectType = objectType,
            ExpiresAt = now + durationMs,
            StartPos = pos,
            Velocity = new WorldPosData(MathF.Cos(angle) * speed * DECOY_SPEED, MathF.Sin(angle) * speed * DECOY_SPEED),
            MaxDistanceSqr = maxDistance > 0 ? maxDistance * maxDistance : float.MaxValue,
            MovesUntil = now + Math.Min(durationMs, DECOY_MOVE_MS),
            Item = item,
            NumShots = numShots
        });
    }

    // Follows its owner until they leave the world, unless it has a lifetime. Each player can only have one of each type
    public void AddPet(EntityId ownerId, ushort objectType, int lifetimeMs = 0) {
        if (IsScripted(objectType)) {
            AddTossed(ownerId, objectType, world.EntityStats.Get(ownerId).Pos, lifetimeMs);
            return;
        }

        for (var i = _summons.Count - 1; i >= 0; i--) {
            var old = _summons[i];
            if (old.Kind != SummonKind.Pet || old.ObjectType != objectType ||
                world.AllyEntities.Get(old.Id).OwnerId != ownerId)
                continue;

            world.LeaveWorld(old.Id);
            _summons.RemoveAt(i);
        }

        _summons.Add(new Summon {
            Kind = SummonKind.Pet,
            Id = world.SpawnAlly(objectType, ownerId, world.EntityStats.Get(ownerId).Pos),
            ObjectType = objectType,
            ExpiresAt = lifetimeMs > 0 ? GameLogic.WorldTime.TotalElapsedMs + lifetimeMs : long.MaxValue
        });
    }

    public void AddTossed(EntityId ownerId, ushort objectType, WorldPosData pos, int lifetimeMs) {
        if (!CanSpawn(ownerId, pos))
            return;

        if (IsScripted(objectType))
            lifetimeMs = SCRIPTED_LIFETIME_MS;

        _summons.Add(new Summon {
            Kind = SummonKind.Tossed,
            Id = world.SpawnAlly(objectType, ownerId, pos),
            ObjectType = objectType,
            ExpiresAt = GameLogic.WorldTime.TotalElapsedMs + lifetimeMs
        });
    }

    // Some have a behavior, which decides how they move and when they disappear. See BehaviorLib.Allies
    private static bool IsScripted(ushort objectType) {
        return XmlLibrary.ObjectDescs[objectType].HasBehavior;
    }

    // Things that are thrown take some time to land, the player could be gone by then
    private bool CanSpawn(EntityId ownerId, WorldPosData pos) {
        return world.Entities.Get(ownerId).Id != EntityId.Null && world.Map.Contains((int)pos.X, (int)pos.Y);
    }

    public void Tick(ref RealmTime time) {
        for (var i = _traps.Count - 1; i >= 0; i--)
            if (TickTrap(_traps[i], time.TotalElapsedMs)) {
                world.LeaveWorld(_traps[i].Id);
                _traps.RemoveAt(i);
            }

        for (var i = _poisons.Count - 1; i >= 0; i--)
            if (TickPoison(_poisons[i], time.TotalElapsedMs))
                _poisons.RemoveAt(i);

        for (var i = _summons.Count - 1; i >= 0; i--)
            if (TickSummon(_summons[i], ref time)) {
                world.LeaveWorld(_summons[i].Id);
                _summons.RemoveAt(i);
            }
    }

    // All of these return true once they're over
    private bool TickTrap(Trap trap, long now) {
        ref var ally = ref world.AllyEntities.Get(trap.Id);
        if (ally.Id == EntityId.Null || now >= trap.ExpiresAt)
            return true;

        if (!trap.Armed && now < trap.NextPulseAt)
            return false;

        var pos = world.EntityStats.Get(trap.Id).Pos;
        if (IsTriggered(pos, trap.Radius / 2)) {
            world.ShowNova(trap.Id, ally.OwnerId, trap.Color, trap.Radius);
            foreach (var en in world.Map.GetEntitiesWithin(pos, trap.Radius * trap.Radius))
                if (en.Type == EntityType.Enemy)
                    world.HitEntity(en.Id, ally.OwnerId, ally.OwnerAccId, trap.Damage, trap.Effects, true);
            return true;
        }

        if (now >= trap.NextPulseAt) {
            trap.NextPulseAt = now + TRAP_PULSE_MS;
            if (trap.Armed)
                world.ShowRing(trap.Id, ally.OwnerId, trap.Color);
            else
                world.ShowNova(trap.Id, ally.OwnerId, trap.Color, trap.Radius / 2);
            trap.Armed = true;
        }

        return false;
    }

    private bool IsTriggered(WorldPosData pos, float radius) {
        foreach (var en in world.Map.GetEntitiesWithin(pos, radius * radius))
            if (en.Type == EntityType.Enemy && !world.IsUntouchable(en.Id))
                return true;

        return false;
    }

    private bool TickPoison(Poison poison, long now) {
        if (now < poison.NextTickAt)
            return false;

        ref var combat = ref world.EntityCombat.Get(poison.TargetId);
        if (combat.Id == EntityId.Null)
            return true;

        poison.NextTickAt += POISON_TICK_MS;
        var damage = Math.Min(poison.TickDamage, poison.RemainingDamage);
        if (world.EntityConditions.Get(poison.TargetId).CanBeDamaged)
            combat.DamageWithText(poison.OwnerId, combat.ApplyCurse(damage), poison.OwnerAccId);
        poison.RemainingDamage -= damage;
        return poison.RemainingDamage <= 0;
    }

    private bool TickSummon(Summon summon, ref RealmTime time) {
        ref var stats = ref world.EntityStats.Get(summon.Id);
        var ownerId = world.AllyEntities.Get(summon.Id).OwnerId;
        ref var ownerStats = ref world.EntityStats.Get(ownerId);
        if (stats.Id == EntityId.Null || ownerStats.Id == EntityId.Null)
            return true;

        var expired = time.TotalElapsedMs >= summon.ExpiresAt;
        switch (summon.Kind) {
            case SummonKind.Decoy:
                if (expired)
                    world.ShootItemRing(ownerId, summon.Item, stats.Pos, summon.NumShots);
                else
                    TickDecoy(summon, ownerId, ref stats, ref time);
                break;
            case SummonKind.Pet:
                var ownerPos = ownerStats.Pos;
                var distSqr = stats.Pos.DistSqr(ownerPos);
                if (distSqr > PET_LOST_RADIUS_SQR)
                    stats.Move(ownerPos.X, ownerPos.Y);
                else if (distSqr > PET_FOLLOW_RADIUS_SQR)
                    stats.MoveTowards(ref time, ref ownerPos, PET_SPEED, true);
                break;
        }

        return expired;
    }

    private void TickDecoy(Summon decoy, EntityId ownerId, ref EntityStats stats, ref RealmTime time) {
        if (time.TotalElapsedMs < decoy.MovesUntil && stats.Pos.DistSqr(decoy.StartPos) < decoy.MaxDistanceSqr) {
            var seconds = time.ElapsedMsDelta / 1000f;
            var x = stats.Pos.X + decoy.Velocity.X * seconds;
            var y = stats.Pos.Y + decoy.Velocity.Y * seconds;
            if ((x != stats.Pos.X || y != stats.Pos.Y) && world.Map.IsPassable((int)x, (int)y))
                stats.Move(x, y);
        }

        if (decoy.Burst || time.TotalElapsedMs < decoy.ExpiresAt - DECOY_BURST_MS)
            return;

        decoy.Burst = true;
        world.ShowNova(decoy.Id, ownerId, 0xFF0000, 1);
    }
}
