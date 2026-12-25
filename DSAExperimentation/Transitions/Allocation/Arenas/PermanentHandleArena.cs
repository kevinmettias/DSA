namespace DSAExperimentation.Transitions.Allocation.Arenas;

// The general arena configured for permanent handles (program S, R9): GenerationalArena over a retiring generation rule
// and a scope the caller supplies, stated as IPermanentHandleArena. It holds the general arena rather than re-implementing
// it - one engine, a second entry point, as ComposedOrderStatisticTree holds ComposedSearchTree - because C# cannot make
// the general arena state the refinement only for some of its type arguments. The constraint does the configuring: only
// an IRetiringGenerationRule is accepted, so a wrapping rule cannot be given, and the only constructor takes the scope.
/// <summary>A generational arena with permanent handles: a retiring generation rule and the caller's scope.</summary>
/// <typeparam name="Element">The values the arena holds.</typeparam>
/// <typeparam name="TSlots">The allocator that chooses which free slot a new value takes.</typeparam>
/// <typeparam name="TGenerations">The retiring rule a slot's generations follow.</typeparam>
public sealed class PermanentHandleArena<Element, TSlots, TGenerations> : IPermanentHandleArena<Element>
    where TSlots : class, IAllocator<int>
    where TGenerations : struct, IRetiringGenerationRule
{
    private readonly GenerationalArena<Element, TSlots, TGenerations> _arena;

    /// <inheritdoc/>
    public int Count => _arena.Count;

    /// <inheritdoc/>
    public int Scope { get; }

    /// <summary>Creates an empty arena over a slot allocator, its handles stamped with a scope the caller supplies.</summary>
    /// <param name="slots">An allocator with no slot held, handing out slots from 0 upward.</param>
    /// <param name="scope">The scope every handle carries, not 0; no other live arena should share it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="scope"/> is 0, the default handle's scope.</exception>
    public PermanentHandleArena(TSlots slots, int scope)
    {
        _arena = new(slots, scope);
        Scope = scope;
    }

    /// <inheritdoc/>
    public bool TryInsert(Element value, out ArenaHandle handle) => _arena.TryInsert(value, out handle);

    /// <inheritdoc/>
    public bool TryGet(ArenaHandle handle, out Element value) => _arena.TryGet(handle, out value);

    /// <inheritdoc/>
    public bool TrySet(ArenaHandle handle, Element value) => _arena.TrySet(handle, value);

    /// <inheritdoc/>
    public bool Remove(ArenaHandle handle) => _arena.Remove(handle);

    /// <inheritdoc/>
    public bool Contains(ArenaHandle handle) => _arena.Contains(handle);
}
