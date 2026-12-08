using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.Algorithms.Search.BranchAndBound;

// The rules a branch-and-bound search reads, as a contract (program S, R5): the search's surface, which S1
// found open only to delegates. A rules type is an instance struct carrying the problem's input, and the
// engine, generic over it, compiles each problem's rules in; BranchAndBoundSteps, the four delegates and an
// optional seed, is the run-time-composed rules type every existing caller uses.
//
// The law the engine rests on is Bound's: an admissible lower bound, never above the objective of any
// completion of the state it is asked about. An initial solution, when there is one, must be complete.
/// <summary>The rules a best-first branch-and-bound search reads.</summary>
/// <typeparam name="TState">The state type, partial or complete.</typeparam>
/// <typeparam name="TScore">The objective's type, smaller being better.</typeparam>
public interface IBranchAndBoundRules<TState, TScore>
{
    /// <summary>Whether a state is complete, so its objective can be evaluated.</summary>
    /// <param name="state">The state.</param>
    /// <returns>true when it is complete.</returns>
    bool IsComplete(TState state);

    /// <summary>The objective of a complete state.</summary>
    /// <param name="state">A complete state.</param>
    /// <returns>Its objective.</returns>
    TScore Evaluate(TState state);

    /// <summary>An admissible lower bound on every completion of a state, never above its objective.</summary>
    /// <param name="state">The state.</param>
    /// <returns>The bound.</returns>
    TScore Bound(TState state);

    /// <summary>The states reachable in one decision from a state; the search space must be finite.</summary>
    /// <param name="state">A partial state.</param>
    /// <returns>Its children.</returns>
    IEnumerable<TState> Expand(TState state);

    /// <summary>Reads a complete state whose objective seeds the incumbent before the search runs, if there is one.</summary>
    /// <param name="solution">The seed, or the default when there is none.</param>
    /// <returns>true when there is a seed.</returns>
    bool TryGetInitialSolution([MaybeNullWhen(false)] out TState solution);
}
