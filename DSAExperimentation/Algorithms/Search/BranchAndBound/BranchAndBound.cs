using System.Numerics;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;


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
        => Search<TState, TScore, TFrontier, BranchAndBoundSteps<TState, TScore>>(start, steps, frontier);

    /// <summary>
    /// Finds the complete state with the lowest objective reachable from a start state, under a rules type
    /// the engine compiles in (program S, R5: the statically composed form; the delegate steps are one rules
    /// type), drawing candidates from a caller-chosen priority queue.
    /// </summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <typeparam name="TScore">The objective's type, smaller being better.</typeparam>
    /// <typeparam name="TFrontier">The priority-queue witness the search draws partial states from.</typeparam>
    /// <typeparam name="TRules">The rules, an instance struct carrying the problem's input.</typeparam>
    /// <param name="start">The state the search starts from, partial or complete.</param>
    /// <param name="rules">The search's rules and its optional initial solution.</param>
    /// <param name="frontier">An empty priority queue the search fills with candidate (state, bound) pairs.</param>
    /// <returns>The best complete state reached, or that none was.</returns>
    /// <exception cref="ArgumentException">
    /// The rules name an initial solution that is not complete, or the frontier already holds candidates.
    /// </exception>
    public static BranchAndBoundResult<TState, TScore> Search<TState, TScore, TFrontier, TRules>(
        TState start,
        TRules rules,
        TFrontier frontier)
        where TState : notnull
        where TScore : IComparable<TScore>, IMinMaxValue<TScore>
        where TFrontier : class, IPriorityQueue<(TState State, TScore Bound), ByPriorityOrder<TState, TScore>>
        where TRules : struct, IBranchAndBoundRules<TState, TScore>
    {
        QueueWorkspace.RequireEmptyFrontier(frontier.Count, nameof(frontier));
        var seeded = Seeded<TState, TScore, TRules>(start, rules);
        frontier.Push((start, rules.Bound(start)));

        return Drain<TState, TScore, TFrontier, TRules>(rules, frontier, seeded);
    }

    // Draws partial states lowest bound first, skipping any whose bound cannot beat the incumbent, keeping a
    // complete state that improves on it and expanding the rest.
    private static BranchAndBoundResult<TState, TScore> Drain<TState, TScore, TFrontier, TRules>(
        TRules rules, TFrontier frontier, Incumbent<TState, TScore> best)
        where TState : notnull
        where TScore : IComparable<TScore>, IMinMaxValue<TScore>
        where TFrontier : class, IPriorityQueue<(TState State, TScore Bound), ByPriorityOrder<TState, TScore>>
        where TRules : struct, IBranchAndBoundRules<TState, TScore>
    {
        while (frontier.TryPop(out var next))
        {
            if (next.Bound.CompareTo(best.Objective) >= 0)
            {
                continue;
            }

            if (rules.IsComplete(next.State))
            {
                best = Kept<TState, TScore, TRules>(rules, next.State, best);
                continue;
            }

            foreach (var child in rules.Expand(next.State))
            {
                frontier.Push((child, rules.Bound(child)));
            }
        }

        return new BranchAndBoundResult<TState, TScore>(best.Found, best.Objective, best.Best);
    }

    // The better of the incumbent and a complete state, which replaces it only when its objective is strictly lower.
    private static Incumbent<TState, TScore> Kept<TState, TScore, TRules>(TRules rules, TState complete, Incumbent<TState, TScore> best)
        where TScore : IComparable<TScore>, IMinMaxValue<TScore>
        where TRules : struct, IBranchAndBoundRules<TState, TScore>
    {
        var objective = rules.Evaluate(complete);
        var improves = objective.CompareTo(best.Objective) < 0;

        return improves ? new Incumbent<TState, TScore>(objective, complete, true) : best;
    }

    // The incumbent the search starts from: the rules' initial solution when they name one, which must be
    // complete; otherwise the objective type's maximum, with the start state standing in as the best until a
    // complete one is found - the result's Solution is only meaningful when Found is true, so the placeholder
    // is never read as an answer.
    private static Incumbent<TState, TScore> Seeded<TState, TScore, TRules>(TState start, TRules rules)
        where TState : notnull
        where TScore : IComparable<TScore>, IMinMaxValue<TScore>
        where TRules : struct, IBranchAndBoundRules<TState, TScore>
    {
        if (!rules.TryGetInitialSolution(out var initial))
        {
            return new(TScore.MaxValue, start, false);
        }

        if (!rules.IsComplete(initial))
        {
            throw new ArgumentException(IncompleteInitialSolutionMessage, nameof(rules));
        }

        return new(rules.Evaluate(initial), initial, true);
    }

    // The best complete state found so far and its objective; Best is only an answer when Found is true.
    private readonly record struct Incumbent<TState, TScore>(TScore Objective, TState Best, bool Found);
}
