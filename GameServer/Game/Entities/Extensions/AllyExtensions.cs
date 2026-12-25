using Common;
using Common.Structs;
using Common.Utilities.Collections;
using GameServer.Game.Entities.Components;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities.Extensions;

public static class AllyExtensions {
    extension(World world) {
        // Any type of object can be an ally, no matter what it normally is
        public EntityId SpawnAlly(ushort objectType, EntityId ownerId, WorldPosData pos, bool isDecoy = false) {
            var entity = new Entity(objectType, EntityType.Ally);
            var id = world.EnterWorld(ref entity).Id;
            var ally = new AllyEntity(world, ref entity, ownerId, isDecoy || entity.Desc.Friendly);
            world.AllyEntities.Add(ref ally);

            ref var stats = ref world.EntityStats.Get(id);
            stats.Move(pos.X, pos.Y);
            stats.Flags.Set((int)EntityFlags.Spawned); // No XP if it ever dies
            world.EntityConditions.Get(id).Apply(ConditionEffectIndex.Invincible, EntityConditions.PERMANENT);
            return id;
        }
    }
}
