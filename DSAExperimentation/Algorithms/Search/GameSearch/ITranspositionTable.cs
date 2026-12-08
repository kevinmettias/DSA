using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// Where a depth-limited search remembers the positions it has searched. Positions recur along
// different move orders (in Connect Four, any two moves in different columns can be made in either
// order), so a search that remembers a position's result answers its next visit at the same depth
// without searching it again, and tries the best move it found first at another depth. A struct
// witness, so a search with no table compiles every lookup away.
/// <summary>What a depth-limited search remembers of the positions it has searched.</summary>
/// <typeparam name="TState">The position type.</typeparam>
/// <typeparam name="TScore">The score type.</typeparam>
public interface ITranspositionTable<TState, TScore>
    where TScore : INumber<TScore>, IMinMaxValue<TScore>
{
    // Finds what an earlier search of the position left, when one did.
    /// <summary>Finds what an earlier search of a position left.</summary>
    /// <param name="state">The position.</param>
    /// <param name="entry">What was remembered, when anything was.</param>
    /// <returns>True when the position was remembered.</returns>
    bool TryRecall(TState state, out TableEntry<TScore> entry);

    // Keeps what a search of the position found, in place of anything older.
    /// <summary>Keeps what a search of a position found, in place of anything older.</summary>
    /// <param name="state">The position.</param>
    /// <param name="entry">What the search found.</param>
    void Remember(TState state, TableEntry<TScore> entry);
}
