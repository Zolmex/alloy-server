using System;
using System.Collections.Immutable;
using Common;
using Common.Game;
using Common.Resources.World;
using Common.Structs;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components.Data;
using GameServer.Game.Entities.Events;
using GameServer.Game.Network;
using GameServer.Game.Network.Messaging.Outgoing;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Components;

public struct EntityCombat : IEntityIdentifiable, IDisposable {
    public EntityId Id { get; set; }

    public int TotalDamageReceived;
    public readonly SparseSet<DamageRecord> DamageRecords;
    
    private readonly World _world;
    
    public EntityCombat(World world, ref Entity en) {
        Id = en.Id;
        _world = world;
        DamageRecords = new SparseSet<DamageRecord>(world.Entities.Count);
    }

    public int GetProjectileDamage(int minDamage, int maxDamage) {
        // TODO: Condition effects
        var dmg = Random.Shared.Next(minDamage, maxDamage);
        return dmg;
    }
    
    public void Damage(EntityId fromId, int damage, int fromAccId) { // Applies damage directly, perform any modifications to the amount before calling this
        if (Id == EntityId.Null) // The entity doesn't exist anymore
            return;

        TotalDamageReceived += damage;

        ref var record = ref DamageRecords.GetOrAdd(fromId, out var added);
        if (added) {
            record = new DamageRecord(fromId, damage, fromAccId);
        } else {
            record.DamageDealt += damage;
        }
    }

    public void DamageWithText(EntityId fromId, int damage, int fromAccId) {
        if (Id == EntityId.Null)
            return;

        Damage(fromId, damage, fromAccId);
        if (_world.Users.TryGetValue(Id, out var user)) // Only players have an user
            user.SendPacket(new Notification(Id, "-" + damage, 0xFF0000, 24));
    }

    public void Tick(ref RealmTime time) {
        ref var stats = ref _world.EntityStats.Get(Id);
        if (stats.Id == EntityId.Null)
            return;
        
        var hp = stats.GetInt(StatType.HP);
        var newHp = hp - TotalDamageReceived;
        stats.Set(StatType.HP, newHp);

        if (newHp <= 0)
            Death(ref stats);
        
        TotalDamageReceived = 0;

        // Loot is given out from these records once the entity is removed, so they have to outlive the tick. Players
        // don't drop loot, and would otherwise keep a record of every enemy that ever hit them
        if (DamageRecords.Count > 1 && _world.Entities.Get(Id).Type == EntityType.Player)
            DamageRecords.Clear();
    }

    private void Death(ref EntityStats stats) {
        ref var en = ref _world.Entities.Get(Id);
        if (en.Type == EntityType.Player) {
            // TODO: Spawn gravestone, announce death, register death in database
            if (_world.Users.TryGetValue(Id, out var user))
                user.Disconnect(reason: DisconnectReason.Death);
            return;
        }
        _world.LeaveWorld(Id);
    }

    public void Dispose() {
        DamageRecords.Dispose();
    }
}