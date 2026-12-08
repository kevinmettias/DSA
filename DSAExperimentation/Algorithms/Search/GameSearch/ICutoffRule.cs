using System.Numerics;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// Whether a depth-limited search may stop trying a position's moves: once what the mover is sure
// of (alpha) reaches what the opponent will allow (beta), no later move can change the value the
// position's parent sees. Alpha-beta stops there; plain negamax tries every move anyway. A static
// member of a struct, so each search compiles its own rule, and the rule that never stops folds
// the test away.
/// <summary>Whether a depth-limited search stops trying moves once the window closes.</summary>
/// <typeparam name="TScore">The score type.</typeparam>
public interface ICutoffRule<TScore>
    where TScore : INumber<TScore>
{
    // Whether to stop trying moves, given the window as it now stands.
    /// <summary>Whether to stop trying moves, given the window as it now stands.</summary>
    /// <param name="alpha">The window's lower end.</param>
    /// <param name="beta">The window's upper end.</param>
    /// <returns>True to stop.</returns>
    static abstract bool IsCutoff(TScore alpha, TScore beta);
}
