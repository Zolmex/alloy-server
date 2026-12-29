using System;

namespace Common.Utilities.Collections;

// Realms make these grow to hundreds of thousands of elements. The arrays aren't pooled, because the pool would hold on to
// every size they went through
public sealed class SparseSet<T> where T : struct, IEntityIdentifiable {
    private const int MAX_GENERATION = 0x7FF; // Keeps EntityId values positive

    public int Count;

    private int[] _sparse;
    private int[] _generations; // parallel to _sparse, stores expected generation
    private T[] _dense;

    public SparseSet(int sparseCapacity = 10, int denseCapacity = 10) {
        _sparse = new int[sparseCapacity];
        _generations = new int[sparseCapacity];
        _dense = new T[denseCapacity];
        Count = 1;
    }

    public ref T Add(ref T elem) {
        var index = elem.Id.Index;

        if (index >= _sparse.Length)
            ResizeSparse(index + 1);

        if (Count >= _dense.Length)
            ResizeDense(Count * 2);

        _sparse[index] = Count;
        _generations[index] = elem.Id.Generation;
        _dense[Count] = elem;
        return ref _dense[Count++];
    }

    public bool Remove(EntityId id, out T elem) {
        elem = default;
        if (id.Index < 0 || id.Index >= _sparse.Length)
            return false;

        var indexInDense = _sparse[id.Index];
        if (indexInDense == 0 || _generations[id.Index] != id.Generation)
            return false;

        elem = _dense[indexInDense];
        _sparse[id.Index] = 0; // The generation is kept, so ids of removed entities never match the next one in this index
        Count--;

        if (indexInDense == Count)
            return true;

        ref var slot = ref _dense[indexInDense];
        slot = _dense[Count];
        _sparse[slot.Id.Index] = indexInDense;
        _generations[slot.Id.Index] = slot.Id.Generation;
        _dense[Count] = default;
        return true;
    }

    public void Clear() {
        for (var i = 1; i < Count; i++)
            _sparse[_dense[i].Id.Index] = 0;
        Count = 1;
    }

    public ref T Get(EntityId id) {
        if (id.Index < 0 || id.Index >= _sparse.Length)
            return ref _dense[0];

        var idx = _sparse[id.Index];
        if (_generations[id.Index] != id.Generation)
            return ref _dense[0]; // Stale reference, return invalid slot
        
        return ref _dense[idx];
    }

    public ref T GetAt(int denseIndex) {
        if (denseIndex < 0 || denseIndex >= _dense.Length)
            return ref _dense[0];
        return ref _dense[denseIndex];
    }

    public int MoveNextGeneration(int index) {
        if (index < 0)
            return 0;
        
        if (index >= _sparse.Length)
            ResizeSparse(index + 1);
        
        // Wraps around to 1, generation 0 is only used by the null id
        return _generations[index] = _generations[index] % MAX_GENERATION + 1;
    }

    private void ResizeSparse(int capacity) {
        capacity = Math.Max(capacity, _sparse.Length * 2);
        Array.Resize(ref _sparse, capacity);
        Array.Resize(ref _generations, capacity);
    }

    private void ResizeDense(int capacity) {
        if (capacity < _dense.Length)
            throw new ArgumentException($"New capacity cannot be lower than the current: {capacity} < {_dense.Length}");

        Array.Resize(ref _dense, capacity);
    }

    public SparseEnumerator<T> GetEnumerator() => new(this);
}