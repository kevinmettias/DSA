using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.Algorithms.Search.BranchAndBound;

// The rules a branch-and-bound search reads, grouped the way BacktrackingSteps groups a backtracking
// search's (ARCHITECTURE §11.3): open runtime delegates, not a closed-set topology witness, because
// the space of valid expand/bound/evaluate logic is arbitrary caller code with no enumerable kinds.
//
// The one law the engine rests on is Bound's: an admissible lower bound, never above the objective of
// any completion of the state it is asked about. A caller that supplies an optimistic-enough bound
// prunes more; a caller that supplies an overestimate can prune the optimum away, silently - the same
// unchecked-precondition shape as BinarySearch's sortedness and ShortestPath's non-negative weights.
//
// InitialSolution is optional and seeds the incumbent: a complete state the search starts believing
// in, typically a greedy answer, so pruning has a real threshold from the first pop instead of the
// type's maximum.
/// <summary>The rules a branch-and-bound search runs: expand, bound, evaluate, and how it completes.</summary>
/// <typeparam name="TState">The partial-or-complete state type, compared by its own identity.</typeparam>
/// <typeparam name="TScore">The objective's type, smaller being better.</typeparam>
/// <param name="IsComplete">Whether a state is a complete solution, evaluable and never expanded.</param>
/// <param name="Evaluate">A complete state's objective; lower is better.</param>
/// <param name="Bound">An admissible lower bound on every completion of a state, never above its objective.</param>
/// <param name="Expand">The states reachable in one decision from a state; the search space must be finite.</param>
public readonly record struct BranchAndBoundSteps<TState, TScore>(
    Func<TState, bool> IsComplete,
    Func<TState, TScore> Evaluate,
    Func<TState, TScore> Bound,
    Func<TState, IEnumerable<TState>> Expand) : IBranchAndBoundRules<TState, TScore>
{
    /// <summary>
    /// A complete state whose objective seeds the incumbent before the search runs; null to start
    /// from the objective type's maximum.
    /// </summary>
    public Func<TState>? InitialSolution { get; init; }

    // The steps as rules (program S, R5): the run-time-composed configuration of the rules-generic engine.
    // The members are explicit because the delegates carry the names.
    bool IBranchAndBoundRules<TState, TScore>.TryGetInitialSolution([MaybeNullWhen(false)] out TState solution)
    {
        if (InitialSolution is { } seed)
        {
            solution = seed();
            return true;
        }

        solution = default;
        return false;
    }

    bool IBranchAndBoundRules<TState, TScore>.IsComplete(TState state) => IsComplete(state);

    TScore IBranchAndBoundRules<TState, TScore>.Evaluate(TState state) => Evaluate(state);

    TScore IBranchAndBoundRules<TState, TScore>.Bound(TState state) => Bound(state);

    IEnumerable<TState> IBranchAndBoundRules<TState, TScore>.Expand(TState state) => Expand(state);

}
