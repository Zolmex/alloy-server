using System;
using System.Numerics;
using Common;
using Common.Network;
using Common.Projectiles.ProjectilePaths;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities;
using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network.Messaging.Outgoing;

namespace GameServer.Game.Network.Messaging.Incoming;

[Packet(PacketId.PLAYERSHOOT)]
public record PlayerShoot : IIncomingPacket {
    private const float INSPIRED_SPEED_MULT = 1.25f; // Same as the client

    public float Angle;

    public async Task Handle(User user) {
        if (user.State != ConnectionState.Ready || user.GameInfo.State != GameState.Playing)
            return;

        // The client already did this for the shot, so it has to be done even if it ends up being rejected
        var damageRoll = user.Random.NextInt();

        var player = new EntityView(user.GameInfo.World, user.GameInfo.PlayerId);
        var weapon = player.Inventory[0];
        if (weapon == null || weapon.ObjectType == 0)
            return;

        var projDesc = weapon.Projectiles[0];
        if (projDesc == null)
            return;

        if (player.Conditions.Has(ConditionEffectIndex.Stunned) || player.Conditions.Has(ConditionEffectIndex.Paused) ||
            !player.TryShoot(weapon)) {
            player.World.EntityProjectiles.Get(player.Id).Add(EntityId.Null); // Keeps projectile ids in sync with the client
            return;
        }

        user.GameInfo.Char.CombatStats.Shots++;
        var damage = player.Combat.ApplyAttack(ClientRandom.ToRange(damageRoll, projDesc.MinDamage, projDesc.MaxDamage));
        var pos = player.Stats.Pos;
        var world = player.World;
        var isInspired = player.Conditions.Has(ConditionEffectIndex.Inspired);
        var otherPath = world.PlayerTimelines.Get(player.Id).KnowsInspired(isInspired) ? null : GetPath(projDesc, !isInspired);

        // The client sends one of these for each of the weapon's projectiles, with the arc already added to the angle
        var bulletId = world.SpawnProjectiles(pos, user.GameInfo.PlayerId, Angle.Rad2Deg(), 0, damage, 1,
            GetPath(projDesc, isInspired), projDesc.LifetimeMS, projDesc.MultiHit, projDesc.PassesCover,
            projDesc.ArmorPiercing, projDesc.Effects.ToEffects(), ref GameLogic.WorldTime,
            otherPath: otherPath);
        ShowToOthers(user, new AllyShoot(bulletId, player.Id, weapon.ObjectType, Angle, (short)Math.Min(damage, short.MaxValue), isInspired), pos);
        ItemProcs.ActivateShootProcs(ref player, Angle);
    }

    private static void ShowToOthers(User owner, AllyShoot shot, WorldPosData pos) {
        var world = owner.GameInfo.World;
        if (world.Users.Count < 2 || world.IsHidden(shot.OwnerId))
            return;

        foreach (var id in world.Map.GetPlayersWithin(pos, PlayerSightManager.SIGHT_RADIUS_SQR))
            if (id != shot.OwnerId && world.Users.TryGetValue(id, out var user) && user.GameInfo.Options.AllyShots)
                user.SendPacket(shot);
    }

    private static ProjectilePath GetPath(ProjectileDesc projDesc, bool isInspired) {
        return ProjectilePathSegment.ParsePath(projDesc, isInspired ? INSPIRED_SPEED_MULT : 1f).ToPath();
    }

    public void Read(ref SpanReader rdr) {
        Angle = rdr.ReadSingle();
    }
}