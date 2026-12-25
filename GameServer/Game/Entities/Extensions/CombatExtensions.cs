using Common;
using Common.Game;
using Common.Projectiles.ProjectilePaths;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Projectiles;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

public static class CombatExtensions {
    private static readonly float _shotSightRadiusSqr = PlayerSightManager.SIGHT_RADIUS_SQR;

    extension(World world) {
        // Damages an entity and applies condition effects to it. Returns the damage dealt after defense,
        // which is 0 if it can't be damaged right now
        public int HitEntity(EntityId targetId, EntityId fromId, int fromAccId, int damage,
            (ConditionEffectIndex, int)[] effects = null, bool showText = false,
            bool armorPiercing = false) {
            ref var conditions = ref world.EntityConditions.Get(targetId);
            if (conditions.Id == EntityId.Null || !conditions.CanBeDamaged)
                return 0;

            ref var combat = ref world.EntityCombat.Get(targetId);
            damage = combat.ApplyCurse(combat.ApplyDefense(damage, armorPiercing));
            if (showText)
                combat.DamageWithText(fromId, damage, fromAccId);
            else
                combat.Damage(fromId, damage, fromAccId);

            if (effects != null)
                conditions.Apply(effects);
            return damage;
        }

        public void EnemyShootProjectiles(WorldPosData startPos,
            EntityId ownerId, byte propsId, float angleDeg, int damage, byte count, float angleIncDeg,
            ProjectilePath path, int lifetimeMs, bool multiHit, bool armorPiercing,
            (ConditionEffectIndex, int)[] effects, ref RealmTime time) {
            var firstProjId = world.SpawnProjectiles(startPos, ownerId, angleDeg, angleIncDeg, damage, count, path,
                lifetimeMs, multiHit, armorPiercing, effects, ref time);
            
            ref var enProjs = ref world.EntityProjectiles.Get(ownerId);
            if (enProjs.Id == EntityId.Null)
                return;

            enProjs.PrepareTargets(time.TotalElapsedMs, lifetimeMs);
            foreach (var plrId in world.Map.GetPlayersWithin(startPos, _shotSightRadiusSqr)) {
                enProjs.AddTarget(plrId); // Cache for hit validation

                var user = world.Users[plrId];
                user.SendPacket(new EnemyShoot(
                    firstProjId,
                    ownerId,
                    propsId,
                    startPos,
                    angleDeg,
                    damage,
                    count,
                    angleIncDeg,
                    path));
            }
        }

        public ushort SpawnProjectiles(WorldPosData startPos,
            EntityId ownerId,
            float angleDeg,
            float angleIncDeg,
            int damage,
            byte numShots,
            ProjectilePath path,
            int lifetimeMs,
            bool multiHit,
            bool armorPiercing,
            (ConditionEffectIndex, int)[] effects,
            ref RealmTime time,
            bool serverHits = false) {
            ref var ownerProjectiles = ref world.EntityProjectiles.Get(ownerId);
            if (ownerProjectiles.Id == EntityId.Null) // Already left the world
                return 0;

            ushort? firstId = null;
            for (var i = 0; i < numShots; i++) {
                var newProj = new Projectile(world, startPos, ownerId, ref time);
                newProj.SetProps(path, angleDeg + (i * angleIncDeg), damage, lifetimeMs, multiHit, armorPiercing, effects);
                newProj.ServerHits = serverHits;

                ref var proj = ref world.Projectiles.Add(ref newProj);
                var localProjId = serverHits ? ownerProjectiles.AddServerShot(proj.Id) : ownerProjectiles.Add(proj.Id);
                proj.SetLocalId(localProjId);
                firstId ??= localProjId;
            }

            return firstId ?? 0;
        }
    }

    public static (ConditionEffectIndex, int)[] ToEffects(this ConditionEffectDesc[] effects) {
        return effects?.Select(i => (i.Effect, i.DurationMS)).ToArray();
    }
}
