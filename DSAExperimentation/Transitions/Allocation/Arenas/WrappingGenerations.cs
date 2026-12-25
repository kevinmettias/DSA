namespace DSAExperimentation.Transitions.Allocation.Arenas;

// The generation rule every arena had before the rule was a strategy: from generation 1 upward, wrapping from int.MaxValue
// back to 1, so a slot is always reused and a handle stays stale for int.MaxValue - 1 reuses of its slot.
/// <summary>Generations that wrap from int.MaxValue back to the first, so every slot is reused.</summary>
public readonly struct WrappingGenerations : IGenerationRule
{
    /// <inheritdoc/>
    public static int First => ArenaGenerations.First;

    /// <inheritdoc/>
    public static bool TryAdvance(int generation, out int next)
    {
        next = ArenaGenerations.After(generation);
        return true;
    }
}
