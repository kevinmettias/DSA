using System.Numerics;

namespace DSAExperimentation.Recursion.BranchAndBound;

// The best complete state found so far, as a search over IBranchAndBoundRules keeps it: where it starts, and when
// another complete state replaces it. BranchAndBound and ExhaustiveSearch both keep it this way, so they agree on
// ties and on what an initial solution means. Found is false until there is one, and the solution is then only a
// placeholder.
internal static class Incumbent
{
    private const string IncompleteInitialSolutionMessage = "The initial solution the steps name is not complete.";

    // Nothing found: the objective that every other one beats.
    internal static BranchAndBoundResult<TState, TScore> None<TState, TScore>(TState placeholder)
        where TScore : IMinMaxValue<TScore>
        => new(false, TScore.MaxValue, placeholder);

    // Where a search starts: the rules' initial solution when they name one, which must be complete.
    internal static BranchAndBoundResult<TState, TScore> At<TState, TScore, TRules>(TState start, TRules rules)
        where TScore : IMinMaxValue<TScore>
        where TRules : struct, IBranchAndBoundRules<TState, TScore>
    {
        if (!rules.TryGetInitialSolution(out var initial))
        {
            return None<TState, TScore>(start);
        }

        if (!rules.IsComplete(initial))
        {
            throw new ArgumentException(IncompleteInitialSolutionMessage, nameof(rules));
        }

        return new(true, rules.Evaluate(initial), initial);
    }

    // The better of the incumbent and a complete state.
    internal static BranchAndBoundResult<TState, TScore> Better<TState, TScore, TRules>(
        TRules rules, TState complete, BranchAndBoundResult<TState, TScore> best)
        where TScore : IComparable<TScore>
        where TRules : struct, IBranchAndBoundRules<TState, TScore>
        => Better(new BranchAndBoundResult<TState, TScore>(true, rules.Evaluate(complete), complete), best);

    // The better of two, which is the incumbent unless the other's objective is strictly lower.
    internal static BranchAndBoundResult<TState, TScore> Better<TState, TScore>(
        BranchAndBoundResult<TState, TScore> other, BranchAndBoundResult<TState, TScore> best)
        where TScore : IComparable<TScore>
        => other.Objective.CompareTo(best.Objective) < 0 ? other : best;
}
