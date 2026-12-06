using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;


namespace DSAExperimentation.Algorithms.Search.BranchAndBound;

// The review's exploration table (the architecture review of 2026-12-04, its graph exploration
// passage) lists branch-and-bound beside BFS, DFS, Dijkstra and A*: a configurable frontier and a
// distinguishing policy of "pruning using objective bounds", with an admission of feasible candidates
// and a termination of exhaustive or bound reached. This engine states the minimizing configuration:
// a best-bound-first frontier, each partial state carrying an admissible lower bound, and an
// incumbent - the best complete objective found so far - that a state whose bound cannot beat is
// discarded with its whole subtree.
//
// The search space must be finite, and the engine keeps no visited set: like backtracking's decision
// tree, a branch-and-bound node is a partial solution reached by one decision sequence, so a space
// that revisits a state is infinite here and needs a different formulation. Bound's admissibility is
// the caller's unchecked law; an overestimate prunes wrongly with no error.
//
// A complete state is evaluated when it is popped and its bound admits it; that is safe because an
// admissible bound never exceeds the state's own objective. A state popped with a bound at or above
// the incumbent is discarded, since it cannot improve on an equal objective either. The frontier is
// any priority queue over ByPriorityOrder - the binary heap unless the caller chooses another - so a
// state popped with the least bound is the next one a best-bound-first search takes.
/// <summary>
/// Minimizes an objective over a finite state space, pruning every state whose admissible bound
/// cannot beat the best complete solution found.
/// </summary>
public static class BranchAndBound
{
    private const string IncompleteInitialSolutionMessage = "The initial solution the steps name is not complete.";
    private const string FrontierNotEmptyMessage = "The frontier must start empty.";

    /// <summary>Finds the complete state with the lowest objective reachable from a start state.</summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <typeparam name="TScore">The objective's type, smaller being better.</typeparam>
    /// <param name="start">The state the search starts from, partial or complete.</param>
    /// <param name="steps">The search's rules and its optional initial solution.</param>
    /// <returns>The best complete state reached, or that none was.</returns>
    /// <exception cref="ArgumentException">The steps name an initial solution that is not complete.</exception>
    public static BranchAndBoundResult<TState, TScore> Search<TState, TScore>(
        TState start,
        BranchAndBoundSteps<TState, TScore> steps)
        where TState : notnull
        where TScore : IComparable<TScore>, IMinMaxValue<TScore> =>
        Search<TState, TScore, Heap<(TState State, TScore Bound), ByPriorityOrder<TState, TScore>>>(
            start, steps, new Heap<(TState State, TScore Bound), ByPriorityOrder<TState, TScore>>());

    /// <summary>
    /// Finds the complete state with the lowest objective reachable from a start state, drawing
    /// candidates from a caller-chosen priority queue.
    /// </summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <typeparam name="TScore">The objective's type, smaller being better.</typeparam>
    /// <typeparam name="TFrontier">The priority-queue witness the search draws partial states from.</typeparam>
    /// <param name="start">The state the search starts from, partial or complete.</param>
    /// <param name="steps">The search's rules and its optional initial solution.</param>
    /// <param name="frontier">
    /// An empty priority queue the search fills with candidate (state, bound) pairs and drains lowest
    /// bound first; any witness of the contract gives the same result.
    /// </param>
    /// <returns>The best complete state reached, or that none was.</returns>
    /// <exception cref="ArgumentException">
    /// The steps name an initial solution that is not complete, or the frontier already holds candidates.
    /// </exception>
    public static BranchAndBoundResult<TState, TScore> Search<TState, TScore, TFrontier>(
        TState start,
        BranchAndBoundSteps<TState, TScore> steps,
        TFrontier frontier)
        where TState : notnull
        where TScore : IComparable<TScore>, IMinMaxValue<TScore>
        where TFrontier : class, IPriorityQueue<(TState State, TScore Bound), ByPriorityOrder<TState, TScore>>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        var incumbent = TScore.MaxValue;
        // The start state stands in until a complete one is found; the result's Solution is only
        // meaningful when Found is true, so the placeholder is never read as an answer.
        var best = start;
        var found = false;

        if (steps.InitialSolution is { } seed)
        {
            var initial = seed();

            if (!steps.IsComplete(initial))
            {
                throw new ArgumentException(IncompleteInitialSolutionMessage, nameof(steps));
            }

            incumbent = steps.Evaluate(initial);
            best = initial;
            found = true;
        }

        frontier.Push((start, steps.Bound(start)));

        while (frontier.TryPop(out var next))
        {
            if (next.Bound.CompareTo(incumbent) >= 0)
            {
                continue;
            }

            if (steps.IsComplete(next.State))
            {
                var objective = steps.Evaluate(next.State);

                if (objective.CompareTo(incumbent) < 0)
                {
                    incumbent = objective;
                    best = next.State;
                    found = true;
                }

                continue;
            }

            foreach (var child in steps.Expand(next.State))
            {
                frontier.Push((child, steps.Bound(child)));
            }
        }

        return new BranchAndBoundResult<TState, TScore>(found, incumbent, best);
    }
}
