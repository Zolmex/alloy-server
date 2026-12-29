using Common;
using Common.Projectiles.ProjectilePaths;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Abilities;

// What the effects of ability items have in common
public static class AbilityHelpers {
    private const int MIN_SCALING_WISDOM = 50;

    // Some effects get better with the wisdom of the player. The client shows the same values in tooltips
    public static float UseWisMod(float value, int wisdom, int decimals = 1) {
        if (wisdom < MIN_SCALING_WISDOM)
            return value;

        var precision = Math.Pow(10, decimals);
        return (float)(Math.Truncate((value + (double)value * wisdom / 150) * precision) / precision);
    }

    public static (ConditionEffectIndex, int)[] ToEffects(ConditionEffectIndex effect, int durationMs) {
        return effect == ConditionEffectIndex.Nothing ? null : [(effect, durationMs)];
    }

    extension(World world) {
        // Nothing can be done to these
        public bool IsUntouchable(EntityId id) {
            ref var conditions = ref world.EntityConditions.Get(id);
            return conditions.Id == EntityId.Null || conditions.Has(ConditionEffectIndex.Invincible) ||
                   conditions.Has(ConditionEffectIndex.Stasis);
        }

        public EntityId GetNearestEnemy(WorldPosData pos, float range) {
            var ret = EntityId.Null;
            var min = float.MaxValue;
            foreach (var en in world.Map.GetEntitiesWithin(pos, range * range)) {
                if (en.Type != EntityType.Enemy)
                    continue;

                var dist = pos.DistSqr(new WorldPosData(en.X, en.Y));
                if (dist >= min || world.IsUntouchable(en.Id))
                    continue;

                min = dist;
                ret = en.Id;
            }

            return ret;
        }

        public void ShowEffectNearby(WorldPosData pos, EntityId ownerId, ShowEffect effect) {
            world.Map.BroadcastNearby(pos, PlayerSightManager.SIGHT_RADIUS_SQR, user => {
                if (user.GameInfo.Options.AllyParticles || user.GameInfo.PlayerId == ownerId)
                    user.SendPacket(effect);
            });
        }

        public void ShowNova(EntityId targetId, EntityId ownerId, int color, float radius) {
            var pos = world.EntityStats.Get(targetId).Pos;
            world.ShowEffectNearby(pos, ownerId,
                new ShowEffect((byte)ShowEffectIndex.Nova, targetId, color, radius, pos, default));
        }

        // Novas are always centered on an entity, this one can be anywhere
        public void ShowBurst(WorldPosData pos, EntityId ownerId, int color, float radius) {
            world.ShowEffectNearby(pos, ownerId, new ShowEffect((byte)ShowEffectIndex.Burst, ownerId, color, 0, pos,
                new WorldPosData(pos.X + radius, pos.Y)));
        }

        public void ShowLine(WorldPosData pos, EntityId ownerId, int color) {
            world.ShowEffectNearby(pos, ownerId,
                new ShowEffect((byte)ShowEffectIndex.Line, ownerId, color, 0, pos, default));
        }

        public void ShowNotification(EntityId targetId, EntityId ownerId, string text, int color) {
            var pos = world.EntityStats.Get(targetId).Pos;
            world.Map.BroadcastNearby(pos, PlayerSightManager.SIGHT_RADIUS_SQR, user => {
                var playerId = user.GameInfo.PlayerId;
                if (user.GameInfo.Options.AllyNotifs || playerId == ownerId || playerId == targetId)
                    user.SendPacket(new Notification(targetId, text, color));
            });
        }

        // For damage that the client doesn't know about
        public void ShowDamage(EntityId targetId, EntityId ownerId, int damage, int color) {
            var pos = world.EntityStats.Get(targetId).Pos;
            world.Map.BroadcastNearby(pos, PlayerSightManager.SIGHT_RADIUS_SQR, user => {
                if (user.GameInfo.Options.AllyDamage || user.GameInfo.PlayerId == ownerId)
                    user.SendPacket(new Notification(targetId, "-" + damage, color));
            });
        }

        // The idle effect of traps, the client decides how big it is
        public void ShowRing(EntityId targetId, EntityId ownerId, int color) {
            var pos = world.EntityStats.Get(targetId).Pos;
            world.ShowEffectNearby(pos, ownerId,
                new ShowEffect((byte)ShowEffectIndex.Ring, targetId, color, 0, pos, default));
        }

        // Fires one of the item's projectiles. The client reports what they hit, like with the ones it shoots by itself
        public void ShootItem(EntityId ownerId, ushort itemType, ProjectileDesc desc, WorldPosData pos, float angleDeg) {
            ref var combat = ref world.EntityCombat.Get(ownerId);
            if (combat.Id == EntityId.Null) // Already left the world
                return;

            var damage = combat.GetProjectileDamage(desc.MinDamage, desc.MaxDamage);
            var path = desc.Root.HasElement("Path") ? desc.Path : ProjectilePathSegment.ParsePath(desc).ToPath();
            var localId = world.SpawnProjectiles(pos, ownerId, angleDeg, 0, damage, 1, path, desc.LifetimeMS,
                desc.MultiHit, desc.PassesCover, desc.ArmorPiercing, desc.Effects.ToEffects(), ref GameLogic.WorldTime, true);

            var shot = new ServerPlayerShoot((byte)(localId - EntityProjectiles.MAX_PROJECTILES), ownerId, itemType, pos,
                angleDeg, (short)damage);
            world.Map.BroadcastNearby(pos, PlayerSightManager.SIGHT_RADIUS_SQR, user => {
                if (user.GameInfo.Options.AllyShots && user.GameInfo.PlayerId != ownerId)
                    user.SendPacket(shot);
            });

            // Even when it starts too far away to see, otherwise it wouldn't hit anything
            if (world.Users.TryGetValue(ownerId, out var owner))
                owner.SendPacket(shot);
        }

        // Shoots in every direction
        public void ShootItemRing(EntityId ownerId, Item item, WorldPosData pos, int numShots) {
            if (item.Projectiles.Length == 0)
                return;

            for (var i = 0; i < numShots; i++)
                world.ShootItem(ownerId, item.ObjectType, item.Projectiles[0], pos, i * 360f / numShots);
        }
    }

    public static void ShootTowards(ref EntityView player, Item item, WorldPosData target) {
        if (item.Projectiles.Length == 0)
            return;

        var pos = player.Stats.Pos;
        var angle = pos.AngleDegrees(target) - item.ArcGap * (item.NumProjectiles - 1) / 2f;
        for (var i = 0; i < item.NumProjectiles; i++)
            player.World.ShootItem(player.Id, item.ObjectType, item.Projectiles[0], pos, angle + i * item.ArcGap);
    }
}
