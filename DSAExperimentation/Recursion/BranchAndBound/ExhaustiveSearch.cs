using System.Numerics;
using DSAExperimentation.Recursion.Recurrences;

namespace DSAExperimentation.Recursion.BranchAndBound;

// Branch and bound without the bound: the best completion of a partial state is the best over its children's best
// completions, which is a recurrence, so Memoizer works it out and values each state once. It runs over the rules
// BranchAndBound runs over and never asks them for a bound.
//
// That is what makes it the thing to check a bound against. A bound that overestimates makes BranchAndBound prune the
// best answer and say nothing; this one still finds it. It is also the better of the two when many decision sequences
// lead to equal states, since the memo values such a state once and BranchAndBound's frontier holds it once per
// sequence. The recursion goes as deep as the longest sequence of decisions.
/// <summary>Minimizes an objective over a finite state space by valuing every state once and pruning nothing.</summary>
public static class ExhaustiveSearch
{
    /// <summary>Finds the complete state with the lowest objective reachable from a start state.</summary>
    /// <typeparam name="TState">The state type; equal states share one result.</typeparam>
    /// <typeparam name="TScore">The objective's type, smaller being better.</typeparam>
    /// <param name="start">The state the search starts from, partial or complete.</param>
    /// <param name="steps">The search's rules and its optional initial solution; the bound is not used.</param>
    /// <returns>The best complete state reached, or that none was.</returns>
    /// <exception cref="ArgumentException">The steps name an initial solution that is not complete.</exception>
    public static BranchAndBoundResult<TState, TScore> Search<TState, TScore>(
        TState start, BranchAndBoundSteps<TState, TScore> steps)
        where TState : notnull
        where TScore : IComparable<TScore>, IMinMaxValue<TScore>
        => Search<TState, TScore, BranchAndBoundSteps<TState, TScore>>(start, steps);

    /// <summary>Finds the complete state with the lowest objective reachable from a start state, under given rules.</summary>
    /// <typeparam name="TState">The state type; equal states share one result.</typeparam>
    /// <typeparam name="TScore">The objective's type, smaller being better.</typeparam>
    /// <typeparam name="TRules">The rules of the search.</typeparam>
    /// <param name="start">The state the search starts from, partial or complete.</param>
    /// <param name="rules">The search's rules and its optional initial solution; the bound is not used.</param>
    /// <returns>The best complete state reached, or that none was.</returns>
    /// <exception cref="ArgumentException">The rules name an initial solution that is not complete.</exception>
    public static BranchAndBoundResult<TState, TScore> Search<TState, TScore, TRules>(TState start, TRules rules)
        where TState : notnull
        where TScore : IComparable<TScore>, IMinMaxValue<TScore>
        where TRules : struct, IBranchAndBoundRules<TState, TScore>
    {
        var initial = Incumbent.At<TState, TScore, TRules>(start, rules);
        var reached = Memoizer.Memoize(start, new BestCompletion<TState, TScore, TRules>(rules));

        return Incumbent.Better(reached, initial);
    }

    private sealed class BestCompletion<TState, TScore, TRules>(TRules rules)
        : IRecurrence<TState, BranchAndBoundResult<TState, TScore>>
        where TState : notnull
        where TScore : IComparable<TScore>, IMinMaxValue<TScore>
        where TRules : struct, IBranchAndBoundRules<TState, TScore>
    {
        public BranchAndBoundResult<TState, TScore> Replay(
            TState state, IRecurrence<TState, BranchAndBoundResult<TState, TScore>> rest)
        {
            var best = Incumbent.None<TState, TScore>(state);

            if (rules.IsComplete(state))
            {
                return Incumbent.Better(rules, state, best);
            }

            foreach (var child in rules.Expand(state))
            {
                best = Incumbent.Better(rest.Replay(child, rest), best);
            }

            return best;
        }
    }
}
