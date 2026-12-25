namespace DSAExperimentation.Transitions.Allocation.Arenas;

// The relation every generational arena states (program S): a value inserted is named by a handle that resolves exactly
// while the value is held - after its removal every handle to it is stale, and no handle reaches the value that later
// reuses its slot - and a handle resolves only in the arena that issued it. Which slot a value occupies is the arena's
// own choice and no part of the contract: the injected allocator's smallest free slot, a free list's most recent one, or
// the dense arena's packed position behind its indirection.
//
// Both guarantees hold within finite bounds, which the contract states rather than leaves to each arm (the 2026-12-09
// review). Staleness lasts until the slot has been reused int.MaxValue - 1 more times: a slot's generation then wraps
// back to 1 (ArenaGenerations), and a handle that old would match again. Scoping lasts while fewer than 2^32 - 1 arenas
// have been made in the process: the scope ids then wrap (ScopeIssuer), and two arenas that far apart could share one.
// Two strategies remove those bounds where an arm offers them: the general arena's RetiringGenerations retires a spent
// slot instead of wrapping (over a bounded allocator that ends in refusal), and every arena takes a scope from its
// caller in place of the shared counter. A wider generation would need a wider handle and is not built. The owner decided
// on 2026-12-10 (R9) that this contract keeps the two stated bounds, which every arena meets, and that the refinement
// IPermanentHandleArena promises what removes them: handles that never resolve again once removed, and a caller's scope.
/// <summary>Holds values in reusable slots, each named by a handle that resolves exactly while its value is held.</summary>
/// <typeparam name="Element">The values the arena holds.</typeparam>
public interface IGenerationalArena<Element>
{
    /// <summary>How many values the arena holds.</summary>
    int Count { get; }

    /// <summary>Stores a value and names it with a fresh handle.</summary>
    /// <param name="value">The value to hold.</param>
    /// <param name="handle">The value's handle when it was stored; otherwise the default handle.</param>
    /// <returns>true when the value was stored; false, changing nothing, when no slot is free.</returns>
    bool TryInsert(Element value, out ArenaHandle handle);

    /// <summary>Reads the value a live handle names.</summary>
    /// <param name="handle">The handle to resolve.</param>
    /// <param name="value">The value when the handle resolves; otherwise <c>default</c>.</param>
    /// <returns>true when the handle names a value this arena holds.</returns>
    bool TryGet(ArenaHandle handle, out Element value);

    /// <summary>Replaces the value a live handle names, keeping the handle valid.</summary>
    /// <param name="handle">The handle to resolve.</param>
    /// <param name="value">The replacement value.</param>
    /// <returns>true when the handle named a value this arena holds and it was replaced.</returns>
    bool TrySet(ArenaHandle handle, Element value);

    /// <summary>Removes the value a live handle names, making every handle to it stale.</summary>
    /// <param name="handle">The handle to resolve.</param>
    /// <returns>true when the handle named a value this arena held.</returns>
    bool Remove(ArenaHandle handle);

    /// <summary>Whether a handle names a value this arena holds.</summary>
    /// <param name="handle">The handle to resolve.</param>
    /// <returns>true when the handle resolves.</returns>
    bool Contains(ArenaHandle handle);
}
