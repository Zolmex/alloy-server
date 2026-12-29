using Common;
using Common.Resources.Config;
using Common.Resources.World;
using Common.Resources.Xml;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Entities.Systems;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;
using GameServer.Game.Worlds.Logic;

namespace GameServer.Game.Entities.Abilities;

// Activate effects that only last for a while. The ones that are saved with the player are in ItemUseExtensions
public static class AbilityActivator {
    private const float MAX_ABILITY_DIST = 14f;
    private const float LIGHTNING_CHAIN_DIST = 10f;
    private const int DEFAULT_LIGHTNING_TARGETS = 3;
    private const int DEFAULT_NOVA_SHOTS = 20;
    private const float DEFAULT_STASIS_RADIUS = 3f;
    private const int STASIS_IMMUNE_MS = 3200;
    private const int STASIS_IMMUNE_EARLY_MS = 200; // Applied before the stasis ends, so there's no gap in-between
    private const int VAMPIRE_FLOW_COUNT = 5;
    private const float MIN_BULLET_CREATE_DIST = 1f;
    private const float MAX_BULLET_CREATE_DIST = 6.3f;
    private const int PORTAL_LIFETIME_SECONDS = 30;
    private const float TRANSFORM_RADIUS = 8f;
    private const int DAZE_BLAST_MS = 3000;
    private const byte USE_COOLDOWN = byte.MaxValue; // The rest of them are from ItemProcs
    private const ushort DECOY_TYPE = 0x0715;

    private const int WHITE = 0xFFFFFF;
    private const int RED = 0xFF0000;
    private const int GREEN = 0x00FF00;
    private const int NOVA_COLOR = 0xFF00AA;
    private const int LIGHTNING_COLOR = 0xFF0088;
    private const int TRAP_COLOR = 0x9000FF;
    private const int INSPIRED_COLOR = 0x6A0DAD;
    private const uint NO_COLOR = uint.MaxValue; // -1 in the XMLs, nothing should be shown

    private static readonly ConditionEffectIndex[] _negativeEffects = [
        ConditionEffectIndex.Quiet, ConditionEffectIndex.Weak, ConditionEffectIndex.Slowed, ConditionEffectIndex.Sick,
        ConditionEffectIndex.Dazed, ConditionEffectIndex.Stunned, ConditionEffectIndex.Blind,
        ConditionEffectIndex.Hallucinating, ConditionEffectIndex.Drunk, ConditionEffectIndex.Confused,
        ConditionEffectIndex.Paralyzed, ConditionEffectIndex.Bleeding, ConditionEffectIndex.ArmorBroken,
        ConditionEffectIndex.Hexed, ConditionEffectIndex.Unstable, ConditionEffectIndex.Darkness,
        ConditionEffectIndex.Petrify, ConditionEffectIndex.Curse, ConditionEffectIndex.Silenced,
        ConditionEffectIndex.Exposed
    ];

    public static bool IsSupported(ActivateEffectDesc ae) {
        switch (ae.AEIndex) {
            case ActivateEffectIndex.Heal:
            case ActivateEffectIndex.HealNova:
            case ActivateEffectIndex.Magic:
            case ActivateEffectIndex.MagicNova:
            case ActivateEffectIndex.ConditionEffectSelf:
            case ActivateEffectIndex.ConditionEffectAura:
            case ActivateEffectIndex.ClearConditionEffectSelf:
            case ActivateEffectIndex.ClearConditionEffectAura:
            case ActivateEffectIndex.RemoveNegativeConditionsSelf:
            case ActivateEffectIndex.RemoveNegativeConditions:
            case ActivateEffectIndex.GenericActivate:
            case ActivateEffectIndex.Shoot:
            case ActivateEffectIndex.BulletNova:
            case ActivateEffectIndex.BulletCreate:
            case ActivateEffectIndex.SheatheAttack:
            case ActivateEffectIndex.Teleport:
            case ActivateEffectIndex.PoisonGrenade:
            case ActivateEffectIndex.VampireBlast:
            case ActivateEffectIndex.Trap:
            case ActivateEffectIndex.StasisBlast:
            case ActivateEffectIndex.Lightning:
            case ActivateEffectIndex.DazeBlast:
            case ActivateEffectIndex.BoostRange:
            case ActivateEffectIndex.MarkAndTeleport:
                return true;
            case ActivateEffectIndex.SelfTransform:
            case ActivateEffectIndex.GroupTransform:
                return ae.Skin != 0;
            case ActivateEffectIndex.TeleportToObject:
                return ae.CreatedObjectId != null && XmlLibrary.Id2Object(ae.CreatedObjectId) != null;
            case ActivateEffectIndex.ChangeObject:
                return ae.TargetId != null && XmlLibrary.Id2Object(ae.TargetId) != null && LeadsSomewhere(ae.NewId);
            case ActivateEffectIndex.MysteryPortal:
                return !MysteryItemsConfig.Config.Portals.IsEmpty;
            case ActivateEffectIndex.StatBoostSelf:
            case ActivateEffectIndex.StatBoostAura:
                return StatExtensions.TryGetStat(ae.Stat, out _);
            case ActivateEffectIndex.Decoy:
                return ae.ObjectId == null ? XmlLibrary.ObjectDescs.ContainsKey(DECOY_TYPE) : IsSummonable(ae);
            case ActivateEffectIndex.Pet:
            case ActivateEffectIndex.ObjectToss:
                return IsSummonable(ae);
            case ActivateEffectIndex.Create:
            case ActivateEffectIndex.CreatePortal:
                return GetCreatedType(ae) == EntityType.Portal && LeadsSomewhere(ae.CreatedObjectId);
            default:
                return false;
        }
    }

    public static bool IsSummonable(ActivateEffectDesc ae) {
        return GetCreatedType(ae) is EntityType.Character or EntityType.Enemy or EntityType.GameObject;
    }

    private static EntityType? GetCreatedType(ActivateEffectDesc ae) {
        var desc = string.IsNullOrWhiteSpace(ae.CreatedObjectId) ? null : XmlLibrary.Id2Object(ae.CreatedObjectId);
        return desc == null ? null : Entity.ResolveType(desc.ObjectType);
    }

    // Portals to dungeons that don't exist can't be opened, the item would be wasted
    private static bool LeadsSomewhere(string objectId) {
        var desc = objectId == null ? null : XmlLibrary.Id2Object(objectId);
        return desc != null && (desc.DungeonName == null || WorldLibrary.WorldConfigs.ContainsKey(desc.DungeonName));
    }

    // Has to be checked before paying for the item, the client doesn't let players do any of these
    public static bool CanUseAt(ref EntityView player, Item item, WorldPosData usePos, out string error) {
        error = null;
        var pos = player.Stats.Pos;
        foreach (var ae in item.ActivateEffects)
            switch (ae.AEIndex) {
                case ActivateEffectIndex.Teleport:
                    if (!MovementExtensions.CanEnterTile(player.World, pos, ClampDistance(pos, usePos, ae.MaxDistance)))
                        error = "You can't teleport there.";
                    break;
                case ActivateEffectIndex.PoisonGrenade:
                    if (pos.DistSqr(usePos) > MAX_ABILITY_DIST * MAX_ABILITY_DIST)
                        error = "That's too far away.";
                    break;
                case ActivateEffectIndex.Pet:
                case ActivateEffectIndex.ObjectToss:
                case ActivateEffectIndex.StatBoostAura:
                    if (!IsAllowedIn(player.World, ae.OnlyIn))
                        error = "This can't be used here.";
                    break;
                case ActivateEffectIndex.GroupTransform:
                    if (!IsAllowedIn(player.World, ae.OnlyIn))
                        error = "This can't be used here.";
                    else if (player.World.Users[player.Id].GameInfo.GetCooldown((item.ObjectType, USE_COOLDOWN, 0)) is > 0 and var wait)
                        error = $"You can use this again in {wait / 1000 + 1} seconds.";
                    break;
                case ActivateEffectIndex.ChangeObject:
                    if (FindObjectToChange(ref player, ae) == EntityId.Null)
                        error = "There's nothing here to use this on.";
                    break;
                case ActivateEffectIndex.TeleportToObject:
                    if (FindObject(ref player, ae.CreatedObjectId, float.MaxValue) == EntityId.Null)
                        error = "There's nowhere to teleport to.";
                    break;
            }

        return error == null;
    }

    private static bool IsAllowedIn(World world, string worlds) {
        if (string.IsNullOrWhiteSpace(worlds))
            return true;

        foreach (var name in worlds.Split(',', StringSplitOptions.TrimEntries))
            if (name switch {
                    "realm" => world is Realm,
                    "vault" => world is Vault,
                    "guild_hall" => world is GuildHall,
                    _ => false
                })
                return true;

        return false;
    }

    public static void Activate(ref EntityView player, Item item, ActivateEffectDesc ae, WorldPosData usePos) {
        var world = player.World;
        var playerId = player.Id;
        var accId = world.Users[playerId].GameInfo.Account.Id;
        var pos = player.Stats.Pos;
        var effect = ae.EffectDesc.Effect;

        // These are the same as in the XML when the item doesn't scale with wisdom
        var wisdom = ae.UseWisMod ? player.Stats.GetInt(StatType.Wisdom) : 0;
        var range = AbilityHelpers.UseWisMod(ae.Range, wisdom);
        var amount = (int)AbilityHelpers.UseWisMod(ae.Amount, wisdom, 0);
        var totalDamage = (int)AbilityHelpers.UseWisMod(ae.TotalDamage, wisdom);
        var durationMs = ae.UseWisMod
            ? (int)(AbilityHelpers.UseWisMod(ae.DurationMS / 1000f, wisdom) * 1000)
            : ae.DurationMS;

        switch (ae.AEIndex) {
            case ActivateEffectIndex.Heal:
                world.Heal(playerId, amount);
                break;
            case ActivateEffectIndex.Magic:
                world.RestoreMana(playerId, amount);
                break;
            case ActivateEffectIndex.HealNova:
                if (amount > 0)
                    foreach (var id in world.Map.GetPlayersWithin(pos, range * range))
                        world.Heal(id, amount);
                if (ae.Damage > 0)
                    foreach (var en in world.Map.GetEntitiesWithin(pos, range * range))
                        if (en.Type == EntityType.Enemy)
                            world.HitEntity(en.Id, playerId, accId, ae.Damage, showText: true);
                world.ShowNova(playerId, playerId, GetColor(ae, WHITE), range);
                break;
            case ActivateEffectIndex.MagicNova:
                foreach (var id in world.Map.GetPlayersWithin(pos, range * range))
                    world.RestoreMana(id, amount);
                world.ShowNova(playerId, playerId, 0x335FFF, range);
                break;
            case ActivateEffectIndex.ConditionEffectSelf:
                player.Conditions.Apply(effect, durationMs);
                if (ae.Color != NO_COLOR)
                    world.ShowNova(playerId, playerId, GetEffectColor(ae), 1);
                break;
            case ActivateEffectIndex.ConditionEffectAura:
                foreach (var id in world.Map.GetPlayersWithin(pos, range * range))
                    world.EntityConditions.Get(id).Apply(effect, durationMs);
                world.ShowNova(playerId, playerId, GetEffectColor(ae), range);
                break;
            case ActivateEffectIndex.ClearConditionEffectSelf:
                ClearEffect(ref player.Conditions, ae);
                break;
            case ActivateEffectIndex.ClearConditionEffectAura:
                foreach (var id in world.Map.GetPlayersWithin(pos, range * range))
                    ClearEffect(ref world.EntityConditions.Get(id), ae);
                break;
            case ActivateEffectIndex.RemoveNegativeConditionsSelf:
                ClearNegativeEffects(ref player.Conditions);
                world.ShowNova(playerId, playerId, WHITE, 1);
                break;
            case ActivateEffectIndex.RemoveNegativeConditions:
                foreach (var id in world.Map.GetPlayersWithin(pos, range * range))
                    ClearNegativeEffects(ref world.EntityConditions.Get(id));
                world.ShowNova(playerId, playerId, WHITE, range);
                break;
            case ActivateEffectIndex.StatBoostSelf:
                world.BoostStat(playerId, ae.Stat, amount, durationMs, ae.NoStack);
                break;
            case ActivateEffectIndex.StatBoostAura:
                foreach (var id in world.Map.GetPlayersWithin(pos, range * range))
                    world.BoostStat(id, ae.Stat, amount, durationMs, ae.NoStack);
                world.ShowNova(playerId, playerId, GetEffectColor(ae), range);
                break;
            case ActivateEffectIndex.GenericActivate:
                GenericActivate(ref player, ae, usePos, range, durationMs);
                break;
            case ActivateEffectIndex.Shoot:
                AbilityHelpers.ShootTowards(ref player, item, usePos);
                break;
            case ActivateEffectIndex.BulletNova:
                var novaShots = ae.NumShots != 0 ? ae.NumShots : DEFAULT_NOVA_SHOTS;
                world.ShowLine(usePos, playerId, GetColor(ae, NOVA_COLOR));
                world.ShootItemRing(playerId, item, usePos, novaShots);
                break;
            case ActivateEffectIndex.BulletCreate:
                CreateBullets(ref player, item, ae, usePos);
                break;
            case ActivateEffectIndex.SheatheAttack:
                if (item.MultiPhase)
                    player.PlayerProgress.StartChannel(item, GetChannelEffect(ae));
                else // The client never tells when the key is released
                    AbilityHelpers.ShootTowards(ref player, item, usePos);
                break;
            case ActivateEffectIndex.Teleport:
                world.Users[playerId].TeleportTo(ClampDistance(pos, usePos, ae.MaxDistance), true);
                break;
            case ActivateEffectIndex.PoisonGrenade:
                ShowThrow(ref player, usePos);
                world.AddTimedAction(ae.ThrowTimeMS, w => PoisonArea(w, playerId, accId, ae, usePos, wisdom));
                break;
            case ActivateEffectIndex.VampireBlast:
                VampireBlast(ref player, accId, ae, usePos, totalDamage);
                break;
            case ActivateEffectIndex.Trap:
                if (ae.ThrowTimeMS > 0)
                    ShowThrow(ref player, usePos);
                var trapEffects = AbilityHelpers.ToEffects(
                    effect == ConditionEffectIndex.Nothing ? ConditionEffectIndex.Slowed : effect, ae.EffectDesc.DurationMS);
                var trapLifetime = ae.DurationMS > 0 ? ae.DurationMS : AbilityObjectManager.DEFAULT_LIFETIME_MS;
                world.AddTimedAction(ae.ThrowTimeMS, w => w.AbilityObjects.AddTrap(playerId, usePos, ae.Radius,
                    totalDamage, trapEffects, GetColor(ae, TRAP_COLOR), trapLifetime));
                break;
            case ActivateEffectIndex.StasisBlast:
                StasisBlast(ref player, ae, ae.Center == "player" ? pos : usePos, durationMs);
                break;
            case ActivateEffectIndex.Lightning:
                Lightning(ref player, accId, ae, usePos, totalDamage);
                break;
            case ActivateEffectIndex.Decoy:
                var decoyType = ae.ObjectId == null ? DECOY_TYPE : XmlLibrary.Id2Object(ae.ObjectId).ObjectType;
                var decoyAngle = player.PlayerProgress.MoveAngle + ae.AngleOffset * MathF.PI / 180f;
                world.AbilityObjects.AddDecoy(playerId, decoyType, decoyAngle, ae.Speed, ae.Distance, durationMs, item,
                    ae.NumShots);
                break;
            case ActivateEffectIndex.Pet:
                world.AbilityObjects.AddPet(playerId, XmlLibrary.Id2Object(ae.CreatedObjectId).ObjectType,
                    GetPetLifetime(item, ae));
                break;
            case ActivateEffectIndex.ObjectToss:
                TossObject(ref player, ae, ClampDistance(pos, usePos, ae.MaxDistance));
                break;
            case ActivateEffectIndex.Create:
            case ActivateEffectIndex.CreatePortal:
                CreatePortal(world, ae.CreatedObjectId, pos);
                break;
            case ActivateEffectIndex.MysteryPortal:
                CreatePortal(world, MysteryItemsConfig.Config.Portals.Pick(), pos);
                break;
            case ActivateEffectIndex.DazeBlast:
                world.ShowBurst(usePos, playerId, GetColor(ae, WHITE), ae.Radius);
                foreach (var en in world.Map.GetEntitiesWithin(usePos, ae.Radius * ae.Radius))
                    if (en.Type == EntityType.Enemy)
                        world.HitEntity(en.Id, playerId, accId, totalDamage,
                            AbilityHelpers.ToEffects(ConditionEffectIndex.Dazed, DAZE_BLAST_MS), true);
                break;
            case ActivateEffectIndex.BoostRange: // How much further the shots go is the same for all of them, see PlayerShoot
                foreach (var id in world.Map.GetPlayersWithin(pos, ae.Radius * ae.Radius))
                    world.EntityConditions.Get(id).Apply(ConditionEffectIndex.Inspired, durationMs);
                world.ShowEffectNearby(pos, playerId, new ShowEffect((byte)ShowEffectIndex.Inspired, playerId,
                    GetColor(ae, INSPIRED_COLOR), ae.Radius, pos, default));
                break;
            case ActivateEffectIndex.SelfTransform:
                Transform(world, playerId, ae.Skin, durationMs);
                break;
            case ActivateEffectIndex.GroupTransform:
                if (ae.CooldownS > 0)
                    world.Users[playerId].GameInfo.TryStartCooldown((item.ObjectType, USE_COOLDOWN, 0), ae.CooldownS);
                foreach (var id in world.Map.GetPlayersWithin(pos, TRANSFORM_RADIUS * TRANSFORM_RADIUS))
                    Transform(world, id, ae.Skin, durationMs);
                break;
            case ActivateEffectIndex.MarkAndTeleport:
                MarkAndTeleport(ref player, ae);
                break;
            case ActivateEffectIndex.TeleportToObject:
                var destination = FindObject(ref player, ae.CreatedObjectId, float.MaxValue);
                if (destination != EntityId.Null)
                    world.Users[playerId].TeleportTo(world.EntityStats.Get(destination).Pos, true);
                break;
            case ActivateEffectIndex.ChangeObject:
                ChangeObject(ref player, ae);
                break;
        }
    }

    // The ones from consumables stay for as long as the player is in the world
    private static int GetPetLifetime(Item item, ActivateEffectDesc ae) {
        if (item.TypeOfConsumable)
            return 0;
        return ae.DurationMS > 0 ? ae.DurationMS : AbilityObjectManager.DEFAULT_LIFETIME_MS;
    }

    // Changes how a player looks for a while. It isn't saved with the character
    private static void Transform(World world, EntityId playerId, ushort skin, int durationMs) {
        ref var progress = ref world.PlayerProgress.Get(playerId);
        if (progress.Id == EntityId.Null)
            return;

        var transform = ++progress.Transforms;
        world.EntityStats.Get(playerId).Set(StatType.Skin, skin);
        world.AddTimedAction(durationMs, w => {
            // Another one could have started in the meantime
            if (w.Users.TryGetValue(playerId, out var user) && w.PlayerProgress.Get(playerId).Transforms == transform)
                w.EntityStats.Get(playerId).Set(StatType.Skin, user.GameInfo.Char.SkinType);
        });
    }

    // The first use leaves a mark, and the second one goes back to it
    private static void MarkAndTeleport(ref EntityView player, ActivateEffectDesc ae) {
        ref var progress = ref player.PlayerProgress;
        var now = GameLogic.WorldTime.TotalElapsedMs;
        if (now < progress.MarkExpiresAt) {
            progress.MarkExpiresAt = 0;
            player.World.Users[player.Id].TeleportTo(progress.Mark, true);
            return;
        }

        progress.Mark = player.Stats.Pos;
        progress.MarkExpiresAt = now + ae.MaxWaitMS;
        player.World.ShowNova(player.Id, player.Id, GetColor(ae, WHITE), 1);
    }

    private static EntityId FindObject(ref EntityView player, string objectId, float radiusSqr) {
        return player.World.Map.GetNearestEntityByName(objectId, player.Stats.Pos, radiusSqr);
    }

    private static EntityId FindObjectToChange(ref EntityView player, ActivateEffectDesc ae) {
        var world = player.World;
        if (!string.IsNullOrWhiteSpace(ae.OnlyInArea) &&
            !ae.OnlyInArea.Split(',', StringSplitOptions.TrimEntries).Any(i => i == world.DisplayName || i == world.Config.Name))
            return EntityId.Null;

        return FindObject(ref player, ae.TargetId, ae.Radius * ae.Radius);
    }

    // Replaces an object with another one, like a locked portal with its open version
    private static void ChangeObject(ref EntityView player, ActivateEffectDesc ae) {
        var world = player.World;
        var oldId = FindObjectToChange(ref player, ae);
        if (oldId == EntityId.Null)
            return;

        var pos = world.EntityStats.Get(oldId).Pos;
        world.LeaveWorld(oldId);

        var entity = new Entity(XmlLibrary.Id2Object(ae.NewId).ObjectType);
        world.EnterWorld(ref entity).Move(world, pos.X, pos.Y);
        if (ae.CustomString == null)
            return;

        // These end where the name of the player should be
        var text = ae.CustomString.EndsWith(" by")
            ? $"{ae.CustomString} {world.Users[player.Id].GameInfo.Account.Name}!"
            : ae.CustomString;
        foreach (var user in world.Users.Values)
            user.SendInfo(text);
    }

    public static ConditionEffectIndex GetChannelEffect(ActivateEffectDesc ae) {
        return ae.EffectDesc.Effect == ConditionEffectIndex.Nothing
            ? ConditionEffectIndex.NinjaSpeedy
            : ae.EffectDesc.Effect;
    }

    private static int GetColor(ActivateEffectDesc ae, int defaultColor) {
        return ae.Color != 0 ? (int)ae.Color : defaultColor;
    }

    private static int GetEffectColor(ActivateEffectDesc ae) {
        return GetColor(ae, ae.EffectDesc.Effect == ConditionEffectIndex.Damaging ? RED : WHITE);
    }

    // There's no limit when the distance is 0
    private static WorldPosData ClampDistance(WorldPosData from, WorldPosData to, float maxDistance) {
        var distSqr = from.DistSqr(to);
        if (maxDistance <= 0 || distSqr <= maxDistance * maxDistance)
            return to;

        var scale = maxDistance / MathF.Sqrt(distSqr);
        return new WorldPosData(from.X + (to.X - from.X) * scale, from.Y + (to.Y - from.Y) * scale);
    }

    private static void ShowThrow(ref EntityView player, WorldPosData target) {
        var pos = player.Stats.Pos;
        player.World.ShowEffectNearby(pos, player.Id,
            new ShowEffect((byte)ShowEffectIndex.ThrowProjectile, player.Id, 0, 0, target, pos));
    }

    private static void ClearEffect(ref EntityConditions conditions, ActivateEffectDesc ae) {
        if (ae.ExistingEffect == ConditionEffectIndex.Nothing || conditions.Has(ae.ExistingEffect))
            conditions.Remove(ae.EffectDesc.Effect);
    }

    private static void ClearNegativeEffects(ref EntityConditions conditions) {
        foreach (var effect in _negativeEffects)
            conditions.Remove(effect);
    }

    // Applies an effect to either players or enemies, around the player or the cursor
    private static void GenericActivate(ref EntityView player, ActivateEffectDesc ae, WorldPosData usePos, float range,
        int durationMs) {
        var world = player.World;
        var atMouse = ae.Center is "mouse" or "enemy"; // Procs give the position of the enemy
        var center = atMouse ? usePos : player.Stats.Pos;
        var effect = ae.EffectDesc.Effect;
        if (effect != ConditionEffectIndex.Nothing) {
            if (ae.Target == "enemy") {
                foreach (var en in world.Map.GetEntitiesWithin(center, range * range))
                    if (en.Type == EntityType.Enemy && !world.IsUntouchable(en.Id))
                        world.EntityConditions.Get(en.Id).Apply(effect, durationMs);
            }
            else {
                foreach (var id in world.Map.GetPlayersWithin(center, range * range))
                    if (!world.IsUntouchable(id))
                        world.EntityConditions.Get(id).Apply(effect, durationMs);
            }
        }

        // Items use other values when they don't show anything
        var visual = ae.VisualEffect;
        if (visual is < (int)ShowEffectIndex.Heal or > (int)ShowEffectIndex.Inspired)
            return;

        var color = GetEffectColor(ae);
        if (atMouse && visual == (int)ShowEffectIndex.Nova)
            world.ShowBurst(center, player.Id, color, range);
        else
            world.ShowEffectNearby(center, player.Id, new ShowEffect((byte)visual, player.Id, color, range, center,
                new WorldPosData(center.X - range, center.Y)));
    }

    private static void CreateBullets(ref EntityView player, Item item, ActivateEffectDesc ae, WorldPosData usePos) {
        var source = ae.Type != 0 && XmlLibrary.ItemDescs.TryGetValue(ae.Type, out var other) ? other : item;
        if (source.Projectiles.Length == 0)
            return;

        var desc = source.Projectiles[0];
        if (desc.LifetimeMS <= 0)
            return;

        var pos = player.Stats.Pos;
        var aim = pos.AngleRadians(usePos);
        var maxDist = ae.MaxDistance > 0 ? ae.MaxDistance : MAX_BULLET_CREATE_DIST;
        var minDist = Math.Min(ae.MinDistance > 0 ? ae.MinDistance : MIN_BULLET_CREATE_DIST, maxDist);
        var dist = Math.Clamp(MathF.Sqrt(pos.DistSqr(usePos)), minDist, maxDist);
        var angle = aim + ae.OffsetAngle * MathF.PI / 180f;

        // They're halfway when they get to where the player is aiming at. Only counts how far they go forward, some also swing to
        // the sides
        var halfway = desc.Speed / 1000f * desc.LifetimeMS / 2f;
        var start = new WorldPosData(pos.X + dist * MathF.Cos(aim) - halfway * MathF.Cos(angle),
            pos.Y + dist * MathF.Sin(aim) - halfway * MathF.Sin(angle));

        var numShots = Math.Max(1, (int)ae.NumShots);
        var gapAngle = -ae.GapAngle * MathF.PI / 180f;
        var angleDeg = angle * 180f / MathF.PI - ae.ArcGap * (numShots - 1) / 2f;
        if (numShots == 1) // Even ids swing to one side and odd ones to the other, it has to be the same side every time
            player.World.EntityProjectiles.Get(player.Id).SkipOddServerShot();

        for (var i = 0; i < numShots; i++) {
            var gap = ae.GapTiles * i;
            var shotPos = new WorldPosData(start.X + gap * MathF.Sin(gapAngle), start.Y + gap * MathF.Cos(gapAngle));
            player.World.ShootItem(player.Id, source.ObjectType, desc, shotPos, angleDeg + i * ae.ArcGap);
        }
    }

    private static void PoisonArea(World world, EntityId playerId, int accId, ActivateEffectDesc ae, WorldPosData pos,
        int wisdom) {
        var impactDamage = (int)AbilityHelpers.UseWisMod(ae.ImpactDamage, wisdom);
        var effects = AbilityHelpers.ToEffects(ae.EffectDesc.Effect, ae.EffectDesc.DurationMS);
        world.ShowBurst(pos, playerId, GetColor(ae, WHITE), ae.Radius);
        foreach (var en in world.Map.GetEntitiesWithin(pos, ae.Radius * ae.Radius)) {
            if (en.Type != EntityType.Enemy)
                continue;

            world.AbilityObjects.AddPoison(en.Id, playerId, accId, ae.TotalDamage, ae.DurationMS, wisdom);
            world.HitEntity(en.Id, playerId, accId, impactDamage, effects, true, true);
        }
    }

    // Damages enemies around the cursor, and heals allies around the player by all of the damage that was dealt. The XMLs
    // also have an amount to heal, but it isn't used
    private static void VampireBlast(ref EntityView player, int accId, ActivateEffectDesc ae, WorldPosData usePos,
        int damage) {
        var world = player.World;
        var color = GetColor(ae, RED);
        world.ShowLine(usePos, player.Id, color);
        world.ShowBurst(usePos, player.Id, color, ae.Radius);

        var radiusSqr = ae.Radius * ae.Radius;
        var totalDealt = 0;
        var enemies = new List<WorldPosData>();
        foreach (var en in world.Map.GetEntitiesWithin(usePos, radiusSqr)) {
            if (en.Type != EntityType.Enemy)
                continue;

            var hp = world.EntityStats.Get(en.Id).GetInt(StatType.HP);
            var dealt = Math.Min(hp, world.HitEntity(en.Id, player.Id, accId, damage, showText: true));
            if (dealt <= 0)
                continue;

            totalDealt += dealt;
            enemies.Add(new WorldPosData(en.X, en.Y));
        }

        if (enemies.Count == 0)
            return;

        var allies = new List<EntityId>();
        foreach (var id in world.Map.GetPlayersWithin(player.Stats.Pos, radiusSqr))
            if (!world.EntityConditions.Get(id).Has(ConditionEffectIndex.Sick)) {
                allies.Add(id);
                world.Heal(id, totalDealt);
            }

        if (allies.Count == 0)
            return;

        for (var i = 0; i < VAMPIRE_FLOW_COUNT; i++) {
            var from = enemies[Random.Shared.Next(enemies.Count)];
            var to = allies[Random.Shared.Next(allies.Count)];
            world.ShowEffectNearby(usePos, player.Id,
                new ShowEffect((byte)ShowEffectIndex.Flow, to, WHITE, 0, from, default));
        }
    }

    private static void StasisBlast(ref EntityView player, ActivateEffectDesc ae, WorldPosData center, int durationMs) {
        var world = player.World;
        var radius = ae.Radius > 0 ? ae.Radius : DEFAULT_STASIS_RADIUS;
        world.ShowEffectNearby(center, player.Id, new ShowEffect((byte)ShowEffectIndex.Collapse, player.Id, WHITE, 0, center,
            new WorldPosData(center.X + radius, center.Y)));

        foreach (var en in world.Map.GetEntitiesWithin(center, radius * radius)) {
            if (en.Type != EntityType.Enemy)
                continue;

            ref var conditions = ref world.EntityConditions.Get(en.Id);
            if (conditions.Has(ConditionEffectIndex.StasisImmune)) {
                world.ShowNotification(en.Id, player.Id, "Immune", GREEN);
                continue;
            }

            if (conditions.Has(ConditionEffectIndex.Stasis))
                continue;

            conditions.Apply(ConditionEffectIndex.Stasis, durationMs);
            world.ShowNotification(en.Id, player.Id, "Stasis", RED);

            var enemyId = en.Id;
            world.AddTimedAction(Math.Max(0, durationMs - STASIS_IMMUNE_EARLY_MS),
                w => w.EntityConditions.Get(enemyId).Apply(ConditionEffectIndex.StasisImmune, STASIS_IMMUNE_MS));
        }
    }

    // Jumps from one enemy to the next one, starting with the closest to the player. All of them take the same damage, even
    // though the XMLs have how much less each one should take
    private static void Lightning(ref EntityView player, int accId, ActivateEffectDesc ae, WorldPosData usePos, int damage) {
        var world = player.World;
        var pos = player.Stats.Pos;
        var aim = pos.AngleRadians(usePos);
        var arc = ae.ArcDegrees * MathF.PI / 180f;
        var target = FindLightningTarget(world, pos, MAX_ABILITY_DIST, [], aim, arc);
        var effects = AbilityHelpers.ToEffects(ae.EffectDesc.Effect, ae.EffectDesc.DurationMS);
        var maxTargets = ae.MaxTargets > 0 ? ae.MaxTargets : DEFAULT_LIGHTNING_TARGETS;
        var hit = new List<EntityId>(maxTargets);
        var previous = player.Id;
        while (target != EntityId.Null) {
            hit.Add(target);
            world.HitEntity(target, player.Id, accId, damage, effects, true);

            var targetPos = world.EntityStats.Get(target).Pos;
            world.ShowEffectNearby(targetPos, player.Id, new ShowEffect((byte)ShowEffectIndex.Lightning, previous,
                GetColor(ae, LIGHTNING_COLOR), 0, targetPos, default));

            previous = target;
            target = hit.Count < maxTargets
                ? FindLightningTarget(world, targetPos, LIGHTNING_CHAIN_DIST, hit)
                : EntityId.Null;
        }
    }

    // The closest enemy that wasn't hit yet. The arc goes to both sides of the angle that's being aimed at
    private static EntityId FindLightningTarget(World world, WorldPosData pos, float radius, List<EntityId> hit, float aim = 0,
        float arc = MathF.PI) {
        var ret = EntityId.Null;
        var min = float.MaxValue;
        foreach (var en in world.Map.GetEntitiesWithin(pos, radius * radius)) {
            if (en.Type != EntityType.Enemy)
                continue;

            var enPos = new WorldPosData(en.X, en.Y);
            var dist = pos.DistSqr(enPos);
            if (dist >= min || hit.Contains(en.Id) || world.IsUntouchable(en.Id))
                continue;

            if (arc < MathF.PI && MathF.Abs(MathF.IEEERemainder(pos.AngleRadians(enPos) - aim, MathF.Tau)) > arc)
                continue;

            min = dist;
            ret = en.Id;
        }

        return ret;
    }

    private static void TossObject(ref EntityView player, ActivateEffectDesc ae, WorldPosData target) {
        if (!player.World.Map.Contains((int)target.X, (int)target.Y))
            return;

        if (ae.ThrowTimeMS > 0)
            ShowThrow(ref player, target);

        var ownerId = player.Id;
        var objectType = XmlLibrary.Id2Object(ae.CreatedObjectId).ObjectType;
        player.World.AddTimedAction(ae.ThrowTimeMS, w => {
            if (ae.Color != NO_COLOR)
                w.ShowBurst(target, ownerId, GetColor(ae, WHITE), Math.Max(1, ae.Radius));
            w.AbilityObjects.AddTossed(ownerId, objectType, target, AbilityObjectManager.DEFAULT_LIFETIME_MS);
        });
    }

    private static void CreatePortal(World world, string objectId, WorldPosData pos) {
        var desc = XmlLibrary.Id2Object(objectId);
        var entity = new Entity(desc.ObjectType);
        ref var portal = ref world.EnterWorld(ref entity);
        var portalId = portal.Id;
        portal.Move(world, pos.X, pos.Y);

        var lifetime = desc.XML.GetValue("Timeout", PORTAL_LIFETIME_SECONDS);
        world.AddTimedAction(lifetime * 1000, w => w.LeaveWorld(portalId));
    }
}
