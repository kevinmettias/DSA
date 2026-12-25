namespace DSAExperimentation.Transitions.Allocation.Arenas;

// Generations that never wrap (the review of 2026-12-09, its retired-slots strategy): a slot whose generation reaches
// int.MaxValue is retired when its value is removed, so no later value takes it and every handle to it stays stale for
// good. The cost is one slot per int.MaxValue - 1 removals from it, and one compare per removal. It states
// IRetiringGenerationRule, the rule PermanentHandleArena requires (R9).
/// <summary>Generations that retire a slot instead of wrapping, so a removed handle never resolves again.</summary>
public readonly struct RetiringGenerations : IRetiringGenerationRule
{
    /// <inheritdoc/>
    public static int First => ArenaGenerations.First;

    /// <inheritdoc/>
    public static bool TryAdvance(int generation, out int next)
    {
        if (generation == int.MaxValue)
        {
            next = generation;
            return false;
        }

        next = generation + 1;
        return true;
    }
}
