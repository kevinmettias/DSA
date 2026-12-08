using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// No table: every visit to a position searches it again, as plain negamax and textbook alpha-beta
// do. Its members are constants, so the search's lookups fold away.
/// <summary>No transposition table: nothing is remembered.</summary>
/// <typeparam name="TState">The position type.</typeparam>
/// <typeparam name="TScore">The score type.</typeparam>
public readonly struct NoTranspositions<TState, TScore> : ITranspositionTable<TState, TScore>
    where TScore : INumber<TScore>, IMinMaxValue<TScore>
{
    /// <inheritdoc/>
    public bool TryRecall(TState state, out TableEntry<TScore> entry)
    {
        entry = default;

        return false;
    }

    /// <inheritdoc/>
    public void Remember(TState state, TableEntry<TScore> entry)
    {
    }
}
