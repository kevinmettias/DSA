namespace DSAExperimentation.Algorithms.Search.Backtracking;

// The rules a backtracking search runs over one shared, mutable state, as a contract (program S, R5): the
// search's surface, which S1 found open only to delegates, so every configuration was composed at run time
// and none could be compiled into the engine. A rules type is an instance struct, as an alternating game's
// rules are, so it carries the problem's own input (a board, a target) and the engine, generic over it,
// compiles each problem's rules into its own code. BacktrackingSteps, the five delegates, is one such rules
// type - the run-time-composed configuration every existing caller uses - and a rules struct written for one
// problem is another, with no delegate in the loop.
//
// The laws are BacktrackingSteps': Candidates must run out along every path, and Unchoose must undo Choose
// exactly, restoring everything IsSolution and Candidates read; ShouldStopAt - the steps' OnSolution -
// returning true stops the search.
/// <summary>The steps a backtracking search runs over one shared, mutable state.</summary>
/// <typeparam name="TState">The mutable state the steps change and restore.</typeparam>
/// <typeparam name="TChoice">One choice the search can make from a state.</typeparam>
public interface IBacktrackingRules<TState, TChoice>
{
    /// <summary>Whether a state is a solution to report.</summary>
    /// <param name="state">The state.</param>
    /// <returns>true when it is a solution.</returns>
    bool IsSolution(TState state);

    /// <summary>The legal choices from a state, where all pruning happens; they must run out along every path.</summary>
    /// <param name="state">The state.</param>
    /// <returns>The choices to try, in order.</returns>
    IEnumerable<TChoice> Candidates(TState state);

    /// <summary>Applies a choice to the state.</summary>
    /// <param name="state">The state to change.</param>
    /// <param name="choice">The choice.</param>
    void Choose(TState state, TChoice choice);

    /// <summary>Undoes a choice exactly, restoring everything IsSolution and Candidates read.</summary>
    /// <param name="state">The state to restore.</param>
    /// <param name="choice">The choice to undo.</param>
    void Unchoose(TState state, TChoice choice);

    /// <summary>Receives a solution state and says whether the search stops there.</summary>
    /// <param name="state">The solution.</param>
    /// <returns>true to stop the whole search; false to go on.</returns>
    bool ShouldStopAt(TState state);
}
