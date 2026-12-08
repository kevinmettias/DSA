using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// A transposition table over a dictionary keyed by position: one entry a position, the latest
// search's. A struct around the dictionary, so a search's copy of it shares the one table.
/// <summary>A transposition table in a dictionary keyed by the position's own equality.</summary>
/// <typeparam name="TState">The position type.</typeparam>
/// <typeparam name="TScore">The score type.</typeparam>
public readonly struct TranspositionTable<TState, TScore>() : ITranspositionTable<TState, TScore>
    where TState : notnull
    where TScore : INumber<TScore>, IMinMaxValue<TScore>
{
    private readonly Dictionary<TState, TableEntry<TScore>> _entries = [];

    /// <inheritdoc/>
    public bool TryRecall(TState state, out TableEntry<TScore> entry) =>
        _entries.TryGetValue(state, out entry);

    /// <inheritdoc/>
    public void Remember(TState state, TableEntry<TScore> entry) => _entries[state] = entry;
}
