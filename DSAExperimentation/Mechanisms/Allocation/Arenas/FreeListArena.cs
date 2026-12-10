using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Capabilities.Identity;

namespace DSAExperimentation.Mechanisms.Allocation.Arenas;

// The arena with its free slots threaded through itself (program S; the dedicated arm of generational arenas): no slot
// allocator and no occupancy flags - one array holds, for a free slot, the next free slot, and for a held one a marker,
// so the free slots form a stack whose head an insertion pops and a removal pushes. Which slot a value lands in is the
// most recently freed one, not the smallest; a handle's meaning does not depend on it, so the laws hold unchanged.
// GenerationalArena is the same arena with the slot choice injected as an IAllocator and the occupancy kept apart;
// over FreeListAllocator it hands out exactly these slots, so the pair isolates the cost of the composition boundary.
// Its generations wrap (ArenaGenerations); its handles' scope is the process-wide issuer's or one the caller supplies.
/// <summary>Holds values in reusable slots named by generational handles, its free slots kept as a stack in one array.</summary>
/// <typeparam name="Element">The values the arena holds.</typeparam>
public sealed class FreeListArena<Element> : IGenerationalArena<Element>
{
    private const int NoSlot = -1;
    private const int Held = -2;

    private readonly int _scope;
    private Element[] _values = [];
    private int[] _generations = [];
    private int[] _nextFreeBySlot = [];
    private int _freeHead = NoSlot;
    private int _issued;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Creates an empty arena, its handles scoped by the process-wide issuer.</summary>
    public FreeListArena()
        : this(ScopeIssuer.Next())
    {
    }

    /// <summary>Creates an empty arena, its handles stamped with a scope the caller supplies.</summary>
    /// <param name="scope">The scope every handle carries, not 0; no other live arena should share it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="scope"/> is 0, the default handle's scope.</exception>
    public FreeListArena(int scope)
    {
        ArgumentOutOfRangeException.ThrowIfZero(scope);
        _scope = scope;
    }

    /// <inheritdoc/>
    public bool TryInsert(Element value, out ArenaHandle handle)
    {
        var index = _freeHead;

        if (index == NoSlot)
        {
            index = _issued++;
            EnsureSlot(index);
        }
        else
        {
            _freeHead = _nextFreeBySlot[index];
        }

        _values[index] = value;
        _nextFreeBySlot[index] = Held;
        Count++;
        handle = new ArenaHandle(index, _generations[index], _scope);
        return true;
    }

    // Grows the arrays when the slot lies past their end.
    private void EnsureSlot(int index)
    {
        if (index >= _generations.Length)
        {
            Grow(index);
        }
    }

    /// <inheritdoc/>
    public bool TryGet(ArenaHandle handle, out Element value)
    {
        if (!IsLive(handle))
        {
            value = default!;
            return false;
        }

        value = _values[handle.Index];
        return true;
    }

    /// <inheritdoc/>
    public bool TrySet(ArenaHandle handle, Element value)
    {
        if (!IsLive(handle))
        {
            return false;
        }

        _values[handle.Index] = value;
        return true;
    }

    /// <inheritdoc/>
    public bool Remove(ArenaHandle handle)
    {
        if (!IsLive(handle))
        {
            return false;
        }

        var index = handle.Index;
        _values[index] = default!;
        _generations[index] = ArenaGenerations.After(_generations[index]);
        _nextFreeBySlot[index] = _freeHead;
        _freeHead = index;
        Count--;
        return true;
    }

    /// <inheritdoc/>
    public bool Contains(ArenaHandle handle) => IsLive(handle);

    // Grows the three arrays to cover the slot, doubling, and starts every new slot at the first generation.
    private void Grow(int index)
    {
        var length = GrownLength(index, _generations.Length);
        Array.Resize(ref _values, length);
        Array.Resize(ref _nextFreeBySlot, length);
        ArenaGenerations.Grow(ref _generations, length, ArenaGenerations.First);
    }

    // Doubles the arrays' length, from the initial capacity, or reaches the slot if doubling falls short.
    private static int GrownLength(int index, int length)
    {
        var doubled = Math.Max(ArrayGrowth.InitialCapacity, length * ArrayGrowth.GrowthFactor);

        return Math.Max(index + 1, doubled);
    }

    // Issued by this arena, for a slot it has handed out, held now, at the generation the handle names.
    private bool IsLive(ArenaHandle handle)
        => handle.Scope == _scope
           && (uint)handle.Index < (uint)_issued
           && _nextFreeBySlot[handle.Index] == Held
           && _generations[handle.Index] == handle.Generation;
}
