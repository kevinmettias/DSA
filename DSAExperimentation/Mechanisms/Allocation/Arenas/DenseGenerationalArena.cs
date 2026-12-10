using System.Runtime.InteropServices;

using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Mechanisms.Allocation.Arenas;

// The dense form of the generational arena: the values are kept packed in one contiguous array, so a
// pass over every value is a span walk with no holes, while each value is still named by a stable
// generational handle. It is composed, not reimplemented: a GenerationalArena maps each handle to its
// value's position in the packed array, and a parallel array records which handle owns each position.
// Removing a value moves the last packed value into the hole and repoints that value's handle, so the
// array stays dense - O(1), at the price that removal reorders the values.
//
// The trade against GenerationalArena: iteration touches only live values, and lookups pay one extra
// indirection (handle to position, position to value). Its handles are its inner arena's, so they wrap
// as that arena's generations do, and their scope is the process-wide issuer's or one the caller supplies.
/// <summary>Values packed contiguously for iteration, each named by a generational handle that survives the packing.</summary>
/// <typeparam name="Element">The value type held.</typeparam>
/// <typeparam name="TSlots">The allocator that chooses each handle's slot.</typeparam>
public sealed class DenseGenerationalArena<Element, TSlots> : IGenerationalArena<Element>
    where TSlots : class, IAllocator<int>
{
    private readonly GenerationalArena<int, TSlots, WrappingGenerations> _positions;
    private readonly List<Element> _values = [];
    private readonly List<ArenaHandle> _owners = [];

    /// <summary>Creates an empty arena over a slot allocator, its handles scoped by the process-wide issuer.</summary>
    /// <param name="slots">An allocator with no slot held, handing out slots from 0 upward.</param>
    public DenseGenerationalArena(TSlots slots) => _positions = new GenerationalArena<int, TSlots, WrappingGenerations>(slots);

    /// <summary>Creates an empty arena over a slot allocator, its handles stamped with a scope the caller supplies.</summary>
    /// <param name="slots">An allocator with no slot held, handing out slots from 0 upward.</param>
    /// <param name="scope">The scope every handle carries, not 0; no other live arena should share it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="scope"/> is 0, the default handle's scope.</exception>
    public DenseGenerationalArena(TSlots slots, int scope) =>
        _positions = new GenerationalArena<int, TSlots, WrappingGenerations>(slots, scope);

    /// <summary>How many values the arena holds.</summary>
    public int Count => _values.Count;

    /// <summary>Every held value, packed with no holes; its order changes when a value is removed.</summary>
    public ReadOnlySpan<Element> Values => CollectionsMarshal.AsSpan(_values);

    /// <summary>The handle naming each value in <see cref="Values"/>, position for position.</summary>
    public ReadOnlySpan<ArenaHandle> Handles => CollectionsMarshal.AsSpan(_owners);

    /// <summary>Stores a value at the end of the packed array, returning the handle that names it.</summary>
    /// <param name="value">The value to store.</param>
    /// <param name="handle">The handle naming the stored value, or the default handle when none was stored.</param>
    /// <returns>True when the value was stored; false when the allocator has no free slot.</returns>
    public bool TryInsert(Element value, out ArenaHandle handle)
    {
        if (!_positions.TryInsert(_values.Count, out handle))
        {
            return false;
        }

        _values.Add(value);
        _owners.Add(handle);
        return true;
    }

    /// <summary>Reads the value a handle names.</summary>
    /// <param name="handle">The handle to resolve.</param>
    /// <param name="value">The value, or the default value when the handle is stale or was never issued.</param>
    /// <returns>True when the handle names a value the arena still holds; otherwise false.</returns>
    public bool TryGet(ArenaHandle handle, out Element value)
    {
        if (!_positions.TryGet(handle, out var position))
        {
            // presumption: allow -- value is only meaningful when this returns true,
            // the standard TryGetValue out-parameter contract this mirrors.
            value = default!;
            return false;
        }

        value = _values[position];
        return true;
    }

    /// <summary>Replaces the value a handle names, keeping the handle valid.</summary>
    /// <param name="handle">The handle naming the value to replace.</param>
    /// <param name="value">The new value.</param>
    /// <returns>True when the handle named a held value, now replaced; false, changing nothing, otherwise.</returns>
    public bool TrySet(ArenaHandle handle, Element value)
    {
        if (!_positions.TryGet(handle, out var position))
        {
            return false;
        }

        _values[position] = value;
        return true;
    }

    /// <summary>
    /// Removes the value a handle names, moving the last packed value into its place and making every handle to
    /// the removed value stale.
    /// </summary>
    /// <param name="handle">The handle naming the value to remove.</param>
    /// <returns>True when the handle named a held value, now removed; false, changing nothing, otherwise.</returns>
    public bool Remove(ArenaHandle handle)
    {
        if (!_positions.TryGet(handle, out var position))
        {
            return false;
        }

        var last = _values.Count - 1;
        var moved = _owners[last];
        _values[position] = _values[last];
        _owners[position] = moved;
        _ = _positions.TrySet(moved, position);

        _values.RemoveAt(last);
        _owners.RemoveAt(last);
        return _positions.Remove(handle);
    }

    /// <summary>Decides whether a handle still names a value the arena holds.</summary>
    /// <param name="handle">The handle to check.</param>
    /// <returns>True when the handle resolves; false when it is stale or was never issued.</returns>
    public bool Contains(ArenaHandle handle) => _positions.Contains(handle);
}
