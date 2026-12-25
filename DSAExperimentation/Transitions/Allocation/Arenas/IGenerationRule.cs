namespace DSAExperimentation.Transitions.Allocation.Arenas;

// How long a slot's handles stay stale, as a strategy of its own (the review of 2026-12-09, its identity strategies):
// the generation a slot starts at, and the generation it moves to when its value is removed - or none, when the slot's
// generations are spent and the slot must never be handed out again. WrappingGenerations wraps back to the first
// generation, so a handle stays stale for int.MaxValue - 1 reuses of its slot; RetiringGenerations retires the slot
// instead, so a handle stays stale for good, at the cost of one slot per int.MaxValue - 1 removals from it. Over a
// bounded slot allocator, retiring is also refusal: once every slot is retired or held, no value can be inserted.
//
// Law: First is at least 1, so the default handle, generation 0, never resolves; TryAdvance hands out a generation
// different from the one it was given, and never 0.
/// <summary>The generations a slot passes through, and whether a slot whose generations are spent is retired.</summary>
public interface IGenerationRule
{
    /// <summary>The generation every slot starts at, at least 1.</summary>
    static abstract int First { get; }

    /// <summary>The generation a slot moves to when its value is removed.</summary>
    /// <param name="generation">The slot's current generation.</param>
    /// <param name="next">The slot's next generation when it has one; otherwise <paramref name="generation"/>.</param>
    /// <returns>true when the slot may be handed out again; false when it must be retired.</returns>
    static abstract bool TryAdvance(int generation, out int next);
}
