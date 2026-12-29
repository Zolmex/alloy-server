using System;
using System.Collections.Immutable;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Abilities;
using GameServer.Game.Entities.Components.Data;
using GameServer.Game.Entities.Events;
using GameServer.Game.Entities.Extensions;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

public struct EntityCombat : IEntityIdentifiable, IChangeTracked, IDisposable {
    private const float MIN_ATTACK_MULT = 0.5f;
    private const float MAX_ATTACK_MULT = 2f;
    private const float MIN_DAMAGE_MULT = 0.15f; // Defense can't block more than the rest
    private const float CURSE_DAMAGE_MULT = 1.25f;
    private const int EXPOSED_DEFENSE = 20;

    public EntityId Id { get; set; }
    public bool Changed { get; set; } // Damaged, or its HP changed

    public int TotalDamageReceived;
    public EntityId LastHitterId; // Only players
    public bool Killed; // False when the entity was removed in any other way, those don't give out any rewards. Nothing can damage it anymore
    public readonly PooledList<DamageRecord> DamageRecords; // One for each player or enemy that attacked it, there are never many
    
    private readonly World _world;
    
    public EntityCombat(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
        DamageRecords = new PooledList<DamageRecord>();
    }

    public int GetProjectileDamage(int minDamage, int maxDamage) {
        return ApplyAttack(Random.Shared.Next(minDamage, Math.Max(minDamage, maxDamage) + 1));
    }

    public int ApplyAttack(int dmg) {
        ref var conditions = ref _world.EntityConditions.Get(Id);
        if (conditions.Has(ConditionEffectIndex.Weak)) // Same as having no attack for players, half of the damage for enemies
            return (int)(dmg * MIN_ATTACK_MULT);

        if (!_world.Users.ContainsKey(Id)) // Only players scale with their stats
            return dmg;

        var attack = _world.EntityStats.Get(Id).GetInt(StatType.Attack);
        var mult = MIN_ATTACK_MULT + attack / 75f * (MAX_ATTACK_MULT - MIN_ATTACK_MULT);
        if (conditions.Has(ConditionEffectIndex.Damaging))
            mult *= 1.5f;
        return (int)(dmg * mult);
    }
    
    // Damage left after subtracting the entity's defense
    public int ApplyDefense(int damage, bool armorPiercing) {
        if (damage <= 0) // Only meant to apply effects
            return 0;

        ref var conditions = ref _world.EntityConditions.Get(Id);
        var exposed = conditions.Has(ConditionEffectIndex.Exposed) ? EXPOSED_DEFENSE : 0;
        if (armorPiercing || conditions.Has(ConditionEffectIndex.ArmorBroken))
            return damage + exposed;

        var defense = _world.EntityStats.Get(Id).GetInt(StatType.Defense);
        if (conditions.Has(ConditionEffectIndex.Armored))
            defense *= 2;
        defense -= exposed; // Can be negative, which does more damage

        return Math.Max((int)(damage * MIN_DAMAGE_MULT), damage - defense);
    }

    // Has to be the last thing that changes the damage
    public int ApplyCurse(int damage) {
        return _world.EntityConditions.Get(Id).Has(ConditionEffectIndex.Curse) ? (int)(damage * CURSE_DAMAGE_MULT) : damage;
    }

    public void Damage(EntityId fromId, int damage, int fromAccId) { // Applies damage directly, perform any modifications to the amount before calling this
        if (Id == EntityId.Null || Killed) // The entity doesn't exist anymore, or is about to be removed
            return;

        TotalDamageReceived += damage;
        MarkDamaged();
        AddRecord(fromId, damage, fromAccId);

        if (_world.Entities.Get(Id).Type != EntityType.Enemy || !_world.Users.TryGetValue(fromId, out var user))
            return;

        LastHitterId = fromId;
        if (user.GameInfo.Char is { } chr)
            chr.CombatStats.ShotsHit++;
    }

    // Dies in the next tick, no matter how much HP is left
    public void Kill() {
        if (Id == EntityId.Null || Killed)
            return;

        TotalDamageReceived += _world.EntityStats.Get(Id).GetInt(StatType.HP);
        MarkDamaged();
    }

    // To be called every time that TotalDamageReceived goes up
    private readonly void MarkDamaged() {
        _world.EntityCombat.MarkChanged(Id);
        _world.EntityEvents.MarkChanged(Id);
    }

    // Counts for loot and XP, without taking any HP. Players can only have one record, or they'd get the loot more than once.
    // They have another id after coming back to the world
    public void AddRecord(EntityId fromId, int damage, int fromAccId) {
        foreach (ref var record in DamageRecords.AsSpan())
            if (record.Id == fromId || (fromAccId > 0 && record.FromAccId == fromAccId)) {
                record.DamageDealt += damage;
                if (record.Id != fromId && _world.Users.ContainsKey(fromId)) // Damage over time can still have the old one
                    record.Id = fromId;
                return;
            }

        DamageRecords.Add(new DamageRecord(fromId, damage, fromAccId));
    }

    // Projectiles can outlive whoever shot them. To be called after the damage, it's only used by the death screen
    public void NameAttacker(EntityId fromId, string name) {
        foreach (ref var record in DamageRecords.AsSpan())
            if (record.Id == fromId)
                record.FromName = name;
    }

    // Damage that ignores defense has another color
    public void DamageWithText(EntityId fromId, int damage, int fromAccId, bool pierced = false) {
        if (Id == EntityId.Null || Killed)
            return;

        Damage(fromId, damage, fromAccId);
        if (damage <= 0) // Nothing to show
            return;

        var color = pierced ? 0x9000FF : 0xFF0000;
        if (_world.Users.TryGetValue(Id, out var user)) // Only players have an user
            user.SendPacket(new Notification(Id, "-" + damage, color));
        else
            _world.ShowDamage(Id, fromId, damage, color);
    }

    public void Tick(ref RealmTime time) {
        ref var stats = ref _world.EntityStats.Get(Id);
        if (stats.Id == EntityId.Null || Killed) // Only dies once
            return;
        
        var hp = stats.GetInt(StatType.HP);
        var newHp = Math.Max(0, hp - TotalDamageReceived);
        stats.Set(StatType.HP, newHp);

        if (newHp <= 0)
            Death(ref stats);
        
        TotalDamageReceived = 0;

        // Loot is given out from these records once the entity is removed, so they have to outlive the tick. Players
        // don't drop loot, and would otherwise keep a record of every enemy that ever hit them
        if (DamageRecords.Count > 0 && _world.Entities.Get(Id).Type == EntityType.Player)
            DamageRecords.Reset();
    }

    private void Death(ref EntityStats stats) {
        ref var en = ref _world.Entities.Get(Id);
        if (en.Type == EntityType.Player) {
            var world = _world;
            var playerId = Id;
            var killer = GetKillerName();
            GameLogic.Enqueue(() => world.KillPlayer(playerId, killer)); // Adds and removes entities, can't be done here
            _world.EntityCombat.MarkChanged(Id); // Try again if it couldn't be killed yet
            return;
        }

        Killed = true;
        if (en.Type != EntityType.StaticObject) { // Walls don't count as kills
            _world.RewardKill(Id);
            _world.OnEnemyKilled(Id);
        }

        _world.LeaveWorld(Id);
    }

    // Whoever did the most damage in the last tick
    private string GetKillerName() {
        var name = "Unknown";
        var maxDamage = 0;
        foreach (ref var record in DamageRecords.AsSpan()) {
            if (record.DamageDealt <= maxDamage)
                continue;

            ref var killer = ref _world.Entities.Get(record.Id);
            var killerName = killer.Id == EntityId.Null ? record.FromName : killer.Desc.DisplayName;
            if (killerName == null)
                continue;

            maxDamage = record.DamageDealt;
            name = killerName;
        }

        return name;
    }

    public void Dispose() {
        DamageRecords.Dispose();
    }
}