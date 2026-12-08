using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Capabilities.Identity;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Mechanisms.Allocation.Arenas;

// The review's identity track (the architecture review of 2026-12-04, its storage and identity
// discussion) names stable-slot arenas and generational handles: values held in slots, named by a
// handle that stays valid exactly as long as its value does. Insert stores a value in a free slot and
// returns (slot, generation); Remove frees the slot and advances its generation, so every handle to the
// removed value goes stale at once and can never reach the value that later reuses the slot - the
// dangling-index bug an index into a reused array is prone to. Every operation is O(1) beyond the slot
// allocator's own cost.
//
// Which slot a value gets is the allocator's choice, taken as a type argument over IAllocator<int>: the
// arena keeps values and generations, the allocator keeps which slots are free. SmallestFreeAllocator
// keeps the occupied slots packed at the low end; BoundedAllocator makes a fixed-capacity arena whose
// TryInsert refuses once every slot is held. The allocator must hand out slots from 0 upward; the
// arena grows its arrays to fit the largest slot it is given.
//
// A generation advances once per removal and starts at 1, so the default handle never resolves; after
// int.MaxValue removals from one slot it wraps back to 1, the point past which a handle that old could
// in principle be mistaken for a new one.
/// <summary>Values held in reusable slots and named by generational handles that go stale when their value is removed.</summary>
/// <typeparam name="Element">The value type held.</typeparam>
/// <typeparam name="TSlots">The allocator that chooses which free slot a new value takes.</typeparam>
public sealed class GenerationalArena<Element, TSlots>
    where TSlots : class, IAllocator<int>
{
    private const int FirstGeneration = 1;

    private readonly TSlots _slots;

    // This arena's scope id, stamped on every handle it issues and required of every handle it resolves.
    private readonly int _scope = ScopeIssuer.Next();
    private Element[] _values = [];
    private int[] _generations = [];
    private bool[] _occupied = [];

    /// <summary>Creates an empty arena over a slot allocator.</summary>
    /// <param name="slots">An allocator with no slot held, handing out slots from 0 upward.</param>
    public GenerationalArena(TSlots slots) => _slots = slots;

    /// <summary>How many values the arena holds.</summary>
    public int Count { get; private set; }

    /// <summary>Stores a value in a free slot, returning the handle that names it.</summary>
    /// <param name="value">The value to store.</param>
    /// <param name="handle">The handle naming the stored value, or the default handle when none was stored.</param>
    /// <returns>True when the value was stored; false when the allocator has no free slot.</returns>
    public bool TryInsert(Element value, out ArenaHandle handle)
    {
        if (!_slots.TryAllocate(out var index))
        {
            handle = default;
            return false;
        }

        EnsureSlot(index);
        _values[index] = value;
        _occupied[index] = true;
        Count++;

        handle = new ArenaHandle(index, _generations[index], _scope);
        return true;
    }

    /// <summary>Reads the value a handle names.</summary>
    /// <param name="handle">The handle to resolve.</param>
    /// <param name="value">The value, or the default value when the handle is stale or was never issued.</param>
    /// <returns>True when the handle names a value the arena still holds; otherwise false.</returns>
    public bool TryGet(ArenaHandle handle, out Element value)
    {
        if (!Resolves(handle))
        {
            // presumption: allow -- value is only meaningful when this returns true,
            // the standard TryGetValue out-parameter contract this mirrors.
            value = default!;
            return false;
        }

        value = _values[handle.Index];
        return true;
    }

    /// <summary>Replaces the value a handle names, keeping the handle valid.</summary>
    /// <param name="handle">The handle naming the value to replace.</param>
    /// <param name="value">The new value.</param>
    /// <returns>True when the handle named a held value, now replaced; false, changing nothing, otherwise.</returns>
    public bool TrySet(ArenaHandle handle, Element value)
    {
        if (!Resolves(handle))
        {
            return false;
        }

        _values[handle.Index] = value;
        return true;
    }

    /// <summary>Removes the value a handle names, making every handle to it stale and freeing its slot.</summary>
    /// <param name="handle">The handle naming the value to remove.</param>
    /// <returns>True when the handle named a held value, now removed; false, changing nothing, otherwise.</returns>
    public bool Remove(ArenaHandle handle)
    {
        if (!Resolves(handle))
        {
            return false;
        }

        var index = handle.Index;

        // presumption: allow -- the vacated slot is unreachable until reused; clearing it only drops a
        // reference for the GC, not a correctness need.
        _values[index] = default!;
        _occupied[index] = false;
        _generations[index] = _generations[index] == int.MaxValue ? FirstGeneration : _generations[index] + 1;
        Count--;
        _ = _slots.TryRelease(index);
        return true;
    }

    /// <summary>Decides whether a handle still names a value the arena holds.</summary>
    /// <param name="handle">The handle to check.</param>
    /// <returns>True when the handle resolves; false when it is stale or was never issued.</returns>
    public bool Contains(ArenaHandle handle) => Resolves(handle);

    private bool Resolves(ArenaHandle handle)
        => handle.Scope == _scope
           && (uint)handle.Index < (uint)_occupied.Length
           && _occupied[handle.Index]
           && _generations[handle.Index] == handle.Generation;

    // Grows the three arrays to cover the slot, doubling, and starts every new slot at the first generation.
    private void EnsureSlot(int index)
    {
        if (index < _occupied.Length)
        {
            return;
        }

        var length = Math.Max(index + 1, Math.Max(ArrayGrowth.InitialCapacity, _occupied.Length * ArrayGrowth.GrowthFactor));
        var start = _occupied.Length;
        Array.Resize(ref _values, length);
        Array.Resize(ref _occupied, length);
        Array.Resize(ref _generations, length);
        Array.Fill(_generations, FirstGeneration, start, length - start);
    }
}
