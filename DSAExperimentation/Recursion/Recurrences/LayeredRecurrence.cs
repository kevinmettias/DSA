namespace DSAExperimentation.Recursion.Recurrences;

// A recurrence does not say how the states below it are worked out, it asks the recursion it is handed. So the choice is
// free at every level, and this makes it: the state asked for goes by one recurrence, and everything below by another. The
// second may be a layered one again, which gives each level its own, or a MemoizedRecurrence, or results that are kept.
//
// Handing a recurrence to itself, recurrence.Replay(state, recurrence), is the ordinary recursion, with one for all levels.
//
// As long as each of them gives a state the same result, given the same results below, the choice changes the work and
// never the answer. That is what lets a version written for one case stand at one level only, above or below the general one.
/// <summary>One recurrence for the state asked for, and another recursion for everything below it.</summary>
/// <typeparam name="TState">The state type.</typeparam>
/// <typeparam name="TResult">The result type.</typeparam>
/// <param name="top">Works out the state asked for.</param>
/// <param name="below">Works out the states that <paramref name="top"/> asks for.</param>
public sealed class LayeredRecurrence<TState, TResult>(IRecurrence<TState, TResult> top, IRecurrence<TState, TResult> below)
    : IRecurrence<TState, TResult>
{
    /// <inheritdoc/>
    public TResult Replay(TState state, IRecurrence<TState, TResult> rest) => top.Replay(state, below);
}
