using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// A transposition table over general property storage (program S, S6): the remembered entries live in any
// IPropertyMap keyed by position - a hashed map under a chosen identity, a dense map over a numbered state
// space, a stamped map cleared in O(1) between searches - where TranspositionTable fixes a dictionary under
// the position's own equality. It is the table dimension made a substitution of storage, which the depth-
// limited search reads only through ITranspositionTable.
/// <summary>A transposition table whose entries live in a caller-chosen property map.</summary>
/// <typeparam name="TState">The position type.</typeparam>
/// <typeparam name="TScore">The score type.</typeparam>
/// <typeparam name="TMap">The property map holding each position's entry.</typeparam>
/// <param name="map">The map the table writes to and reads from; it should start empty.</param>
public readonly struct PropertyMapTranspositionTable<TState, TScore, TMap>(TMap map) : ITranspositionTable<TState, TScore>
    where TState : notnull
    where TScore : INumber<TScore>, IMinMaxValue<TScore>
    where TMap : struct, IPropertyMap<TState, TableEntry<TScore>>
{
    /// <inheritdoc/>
    public bool TryRecall(TState state, out TableEntry<TScore> entry) => map.TryGetValue(state, out entry);

    /// <inheritdoc/>
    public void Remember(TState state, TableEntry<TScore> entry) => map.Set(state, entry);
}
