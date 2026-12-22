namespace DSAExperimentation.DataStructures.Associative;

/// <summary>A generation-checked handle into a slot map.</summary>
/// <param name="Index">The dense slot index.</param>
/// <param name="Generation">The slot generation.</param>
public readonly record struct SlotKey(int Index, int Generation);

/// <summary>A slot map with dense values, a sparse index, a free list and generation-checked keys.</summary>
/// <typeparam name="TValue">The stored value type.</typeparam>
public sealed class SlotMap<TValue>
{
    private readonly List<Slot> _slots = [];
    private readonly Stack<int> _free = [];

    /// <summary>The number of live entries.</summary>
    public int Count { get; private set; }

    /// <summary>Inserts a value and returns its generation-checked key.</summary>
    /// <param name="value">The value to store.</param>
    /// <returns>The new key.</returns>
    public SlotKey Insert(TValue value)
    {
        int index;

        if (_free.Count > 0)
        {
            index = _free.Pop();
            _slots[index] = new Slot(value, _slots[index].Generation, true);
        }
        else
        {
            index = _slots.Count;
            _slots.Add(new Slot(value, 1, true));
        }

        Count++;
        return new SlotKey(index, _slots[index].Generation);
    }

    /// <summary>Looks up a value by key, rejecting stale generations.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value when live and current.</param>
    /// <returns>True when the key is live.</returns>
    public bool TryGet(SlotKey key, out TValue value)
    {
        if ((uint)key.Index >= (uint)_slots.Count)
        {
            value = default!;
            return false;
        }

        var slot = _slots[key.Index];

        if (!slot.Alive || slot.Generation != key.Generation)
        {
            value = default!;
            return false;
        }

        value = slot.Value;
        return true;
    }

    /// <summary>Replaces a live value while preserving its key and generation.</summary>
    /// <param name="key">The live key.</param>
    /// <param name="value">The new value.</param>
    /// <returns>True when the key was live.</returns>
    public bool TryUpdate(SlotKey key, TValue value)
    {
        if ((uint)key.Index >= (uint)_slots.Count)
        {
            return false;
        }

        var slot = _slots[key.Index];

        if (!slot.Alive || slot.Generation != key.Generation)
        {
            return false;
        }

        _slots[key.Index] = slot with { Value = value };
        return true;
    }

    /// <summary>Removes a live value and advances its slot generation.</summary>
    /// <param name="key">The key to remove.</param>
    /// <returns>True when the key was live.</returns>
    public bool Remove(SlotKey key)
    {
        if ((uint)key.Index >= (uint)_slots.Count)
        {
            return false;
        }

        var slot = _slots[key.Index];

        if (!slot.Alive || slot.Generation != key.Generation)
        {
            return false;
        }

        _slots[key.Index] = slot with { Alive = false, Generation = slot.Generation + 1 };
        _free.Push(key.Index);
        Count--;
        return true;
    }

    private readonly record struct Slot(TValue Value, int Generation, bool Alive);
}
