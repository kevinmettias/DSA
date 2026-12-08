using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// Alpha-beta's cutoff: once the mover is sure of as much as the opponent will allow, the opponent
// would never let the position arise, so its remaining moves need no search.
/// <summary>Alpha-beta pruning: stop once the best found reaches beta.</summary>
/// <typeparam name="TScore">The score type.</typeparam>
public readonly struct AlphaBetaCutoff<TScore> : ICutoffRule<TScore>
    where TScore : INumber<TScore>
{
    /// <inheritdoc/>
    public static bool IsCutoff(TScore alpha, TScore beta) => alpha >= beta;
}
