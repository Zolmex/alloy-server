using Common;
using Common.Resources.Xml.Descriptors;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Abilities;

public enum ProcTrigger {
    Hit, // The player took damage
    Shoot,
    Ability
}

// Effects of equipped items that activate by themselves
public static class ItemProcs {
    extension(World world) {
        // This is called while going through entities or using their components. Procs can add more, so they have to wait
        public void QueueHitProcs(EntityId playerId, EntityId attackerId, int damage) {
            if (!HasProcs(ref world.EntityInventories.Get(playerId), ProcTrigger.Hit))
                return;

            world.AddTimedAction(0, w => {
                var player = new EntityView(w, playerId);
                if (player.Entity.Id == EntityId.Null || player.Stats.GetInt(StatType.HP) <= 0)
                    return;

                ref var attacker = ref w.EntityStats.Get(attackerId);
                var target = attacker.Id != EntityId.Null ? attacker.Pos : player.Stats.Pos;
                ActivateProcs(ref player, ProcTrigger.Hit, target, damage);
            });
        }
    }

    // The angle is in radians
    public static void ActivateShootProcs(ref EntityView player, float angle) {
        if (!HasProcs(ref player.Inventory, ProcTrigger.Shoot))
            return;

        var pos = player.Stats.Pos;
        ActivateProcs(ref player, ProcTrigger.Shoot, new WorldPosData(pos.X + MathF.Cos(angle), pos.Y + MathF.Sin(angle)));
    }

    public static void ActivateAbilityProcs(ref EntityView player, WorldPosData usePos) {
        ActivateProcs(ref player, ProcTrigger.Ability, usePos);
    }

    private static ActivateEffectDesc[] GetProcs(Item item, ProcTrigger trigger) {
        return trigger switch {
            ProcTrigger.Hit => item.OnPlayerHitActivateEffects,
            ProcTrigger.Shoot => item.OnPlayerShootActivateEffects,
            _ => item.OnPlayerAbilityActivateEffects
        } ?? [];
    }

    private static bool HasProcs(ref EntityInventory inv, ProcTrigger trigger) {
        if (inv.Id == EntityId.Null)
            return false;

        for (var slot = 0; slot < EntityInventory.FIRST_BAG_SLOT; slot++)
            if (inv[slot] is { } item && GetProcs(item, trigger).Length != 0)
                return true;

        return false;
    }

    // The target is the attacker, or where the player is aiming at
    private static void ActivateProcs(ref EntityView player, ProcTrigger trigger, WorldPosData target, int damage = 0) {
        for (var slot = 0; slot < EntityInventory.FIRST_BAG_SLOT; slot++) {
            if (player.Inventory[slot] is not { } item)
                continue;

            var procs = GetProcs(item, trigger);
            for (var i = 0; i < procs.Length; i++) {
                var ae = procs[i];
                if (!AbilityActivator.IsSupported(ae) || !CanProc(ref player, ae, damage) ||
                    !TryStartCooldown(ref player, item, trigger, i))
                    continue;

                if (ae.ManaCost > 0)
                    player.Stats.Set(StatType.MP, player.Stats.GetInt(StatType.MP) - ae.ManaCost);
                AbilityActivator.Activate(ref player, item, ae, GetPosition(ref player, ae, trigger, target));
            }
        }
    }

    // Most of them happen around the player, unless they have to be aimed
    private static WorldPosData GetPosition(ref EntityView player, ActivateEffectDesc ae, ProcTrigger trigger,
        WorldPosData target) {
        var pos = player.Stats.Pos;
        if (ae.TargetMouseRange > 0) {
            var angle = pos.AngleRadians(target);
            return new WorldPosData(pos.X + MathF.Cos(angle) * ae.TargetMouseRange,
                pos.Y + MathF.Sin(angle) * ae.TargetMouseRange);
        }

        var aimed = ae.TargetMouse || ae.AEIndex == ActivateEffectIndex.BulletCreate || ae.Center is "mouse" or "enemy" ||
                    trigger == ProcTrigger.Hit && ae.AEIndex == ActivateEffectIndex.PoisonGrenade;
        return aimed ? target : pos;
    }

    private static bool CanProc(ref EntityView player, ActivateEffectDesc ae, int damage) {
        if (damage < ae.DamageThreshold || Random.Shared.NextSingle() >= ae.Proc)
            return false;

        ref var stats = ref player.Stats;
        var mp = stats.GetInt(StatType.MP);
        if (mp < ae.ManaRequired || mp < ae.ManaCost)
            return false;

        var hp = stats.GetInt(StatType.HP);
        var relativeHp = hp / (float)Math.Max(1, stats.GetInt(StatType.MaxHP));
        if (ae.HealthThreshold > 0 && hp >= ae.HealthThreshold ||
            ae.HealthThresholdRelative > 0 && relativeHp >= ae.HealthThresholdRelative ||
            hp < ae.HealthRequired || relativeHp < ae.HealthRequiredRelative)
            return false;

        if (ae.RequiredConditions != null)
            foreach (var name in ae.RequiredConditions.Split(',', StringSplitOptions.TrimEntries))
                if (Enum.TryParse<ConditionEffectIndex>(name.Replace(" ", ""), out var effect) && !player.Conditions.Has(effect))
                    return false;

        return ae.MustWear == 0 || IsWearing(ref player.Inventory, ae.MustWear);
    }

    private static bool IsWearing(ref EntityInventory inv, ushort itemType) {
        for (var slot = 0; slot < EntityInventory.FIRST_BAG_SLOT; slot++)
            if (inv[slot]?.ObjectType == itemType)
                return true;

        return false;
    }

    // They belong to the player instead of the item, unequipping it or going somewhere else doesn't reset them
    private static bool TryStartCooldown(ref EntityView player, Item item, ProcTrigger trigger, int index) {
        var cooldown = GetProcs(item, trigger)[index].CooldownS;
        if (cooldown <= 0)
            return true;

        return player.World.Users.TryGetValue(player.Id, out var user) &&
               user.GameInfo.TryStartCooldown((item.ObjectType, (byte)trigger, index), cooldown);
    }
}
