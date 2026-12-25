using Common.Game;
using Common.Utilities;
using Common.Utilities.Collections;
using GameServer.Game.Worlds;

namespace GameServer.Game.Entities;

public interface IChangeTracked {
    public bool Changed { get; set; } // Only set by the manager
}

// Only ticks the components that changed since the last tick. Realms have tens of thousands of entities, and most of them
// are doing nothing
public abstract class ChangeTrackingManager<T>(World world, int capacity) : ManagerBase<T>(world, capacity)
    where T : struct, IEntityIdentifiable, IDisposable, IChangeTracked {

    private PooledList<EntityId> _changed = new(capacity);
    private PooledList<EntityId> _ticking = new(capacity);

    public override ref T Add(ref T elem) {
        elem.Changed = true;
        _changed.Add(elem.Id);
        return ref base.Add(ref elem);
    }

    public void MarkChanged(EntityId id) {
        ref var component = ref Get(id);
        if (component.Id == EntityId.Null || component.Changed)
            return;

        component.Changed = true;
        _changed.Add(id);
    }

    public override void Tick(ref RealmTime time) {
        (_ticking, _changed) = (_changed, _ticking); // Anything that changes from here on has to wait for the next tick
        foreach (var id in _ticking) {
            ref var component = ref Get(id);
            if (component.Id == EntityId.Null) // Removed
                continue;

            component.Changed = false;
            TickComponent(ref component, ref time);
        }

        _ticking.Reset();
    }

    protected abstract void TickComponent(ref T component, ref RealmTime time);
}
