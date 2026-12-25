using System;

namespace Common.Utilities.Collections;

// Goes through the elements of a set that belong to the given entities. Doesn't own the ids
public ref struct RefEnumerator<T> where T : struct, IEntityIdentifiable {
    private readonly SparseSet<T> _set;
    private readonly ReadOnlySpan<EntityId> _ids;
    private int _index;

    public RefEnumerator(SparseSet<T> set, ReadOnlySpan<EntityId> ids) {
        _set = set;
        _ids = ids;
        _index = -1;
    }

    public bool MoveNext() => ++_index < _ids.Length;
    public ref T Current => ref _set.Get(_ids[_index]);
    public RefEnumerator<T> GetEnumerator() => this;
}
