using System.Collections.Concurrent;

namespace GameServer.Game.Entities.Behaviors;

public class StateResourceController {
    private readonly ConcurrentDictionary<object, object> _stateResources =
        new(ReferenceEqualityComparer.Instance); // Scripts are records, equal ones in different states can't share resources

    public T ResolveResource<T>(IStateChild child) {
        var resource = GetResource(child);
        if (resource != null) return (T)resource;

        resource = Activator.CreateInstance<T>();
        InsertResource(child, resource);
        return (T)resource;
    }

    public void InsertResource(object instance, object resource) {
        _stateResources.TryAdd(instance, resource);
    }

    public object GetResource(object instance) {
        if (!_stateResources.TryGetValue(instance, out var resource))
            return null;
        return resource;
    }

    public void RemoveResource(object instance) {
        _stateResources.Remove(instance, out _);
    }

    public void ClearResources() {
        _stateResources.Clear();
    }
}