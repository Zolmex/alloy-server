using System.Text.RegularExpressions;
using Common;
using Common.Game;
using Common.Projectiles.ProjectilePaths;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Projectiles;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

public static class CombatExtensions {
    private const int EFFECT_TEXT_COLOR = 0xFF0000;

    // With spaces in-between words, like "Armor Broken"
    private static readonly string[] _effectNames = Enumerable.Range(0, (int)ConditionEffectIndex.ConditionCount)
        .Select(i => Regex.Replace(((ConditionEffectIndex)i).ToString(), "(?<=[a-z])(?=[A-Z])", " "))
        .ToArray();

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
            if (combat.Killed)
                return 0;

            damage = combat.ApplyCurse(combat.ApplyDefense(damage, armorPiercing));
            var pierced = armorPiercing || conditions.Has(ConditionEffectIndex.ArmorBroken);
            if (showText)
                combat.DamageWithText(fromId, damage, fromAccId, pierced);
            else
                combat.Damage(fromId, damage, fromAccId);

            if (effects != null)
                foreach (var (effect, durationMs) in effects)
                    world.ApplyWithText(ref conditions, fromId, effect, durationMs);
            world.QueueHitProcs(targetId, fromId, damage);
            return damage;
        }

        // Only shows the ones that weren't active yet, or that the target is immune to
        private void ApplyWithText(ref EntityConditions conditions, EntityId fromId, ConditionEffectIndex effect,
            int durationMs) {
            if (conditions.IsImmune(effect)) {
                world.ShowNotification(conditions.Id, fromId, _effectNames[(int)effect] + " Immune", EFFECT_TEXT_COLOR);
                return;
            }

            var wasActive = conditions.Has(effect);
            conditions.Apply(effect, durationMs);
            if (!wasActive && conditions.Has(effect))
                world.ShowNotification(conditions.Id, fromId, _effectNames[(int)effect], EFFECT_TEXT_COLOR);
        }

        // Projectiles come out of the enemy, the offset is only for the ones that have to start away from it. What they hit
        // depends on where each player sees them, so that's up to the timelines
        public void EnemyShootProjectiles(WorldPosData offset,
            EntityId ownerId, byte propsId, float angleDeg, int damage, byte count, float angleIncDeg,
            ProjectilePath path, int lifetimeMs, bool multiHit, bool passesCover, bool armorPiercing,
            (ConditionEffectIndex, int)[] effects) {
            ref var enProjs = ref world.EntityProjectiles.Get(ownerId);
            if (enProjs.Id == EntityId.Null)
                return;

            ref var ownerStats = ref world.EntityStats.Get(ownerId);
            var volley = new EnemyVolley {
                OwnerId = ownerId,
                OwnerName = world.Entities.Get(ownerId).Desc.DisplayName,
                OwnerHistory = ownerStats.History,
                OwnerPos = ownerStats.PrevPos,
                Offset = offset,
                FirstId = enProjs.Reserve(count),
                Count = count,
                AngleDeg = angleDeg,
                AngleIncDeg = angleIncDeg,
                Path = path,
                LifetimeMs = lifetimeMs,
                Damage = damage,
                MultiHit = multiHit,
                PassesCover = passesCover,
                ArmorPiercing = armorPiercing,
                Effects = effects
            };

            foreach (var plrId in world.Map.GetPlayersWithin(ownerStats.Pos + offset, _shotSightRadiusSqr)) {
                // Clients ignore shots from enemies that they haven't been told about
                if (!world.PlayerSights.Get(plrId).VisibleEntities.TryGetValue(ownerId, out var firstTick))
                    continue;

                world.PlayerTimelines.Get(plrId).AddVolley(volley, firstTick);
                world.Users[plrId].SendPacket(new EnemyShoot(
                    volley.FirstId,
                    ownerId,
                    propsId,
                    offset,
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
            bool passesCover,
            bool armorPiercing,
            (ConditionEffectIndex, int)[] effects,
            ref RealmTime time,
            bool serverShot = false,
            ProjectilePath otherPath = null) {
            ref var ownerProjectiles = ref world.EntityProjectiles.Get(ownerId);
            if (ownerProjectiles.Id == EntityId.Null) // Already left the world
                return 0;

            ushort? firstId = null;
            for (var i = 0; i < numShots; i++) {
                var newProj = new Projectile(world, startPos, ownerId, ref time);
                newProj.SetProps(path, angleDeg + (i * angleIncDeg), damage, lifetimeMs, multiHit, passesCover, armorPiercing, effects);
                newProj.OtherPath = otherPath;
                world.PlayerTimelines.Get(ownerId).AddShot(ref newProj, serverShot);

                ref var proj = ref world.Projectiles.Add(ref newProj);
                var localProjId = serverShot ? ownerProjectiles.AddServerShot(proj.Id) : ownerProjectiles.Add(proj.Id);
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
