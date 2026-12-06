namespace DSAExperimentation.Algorithms.Search.DynamicProgramming;

// The review's dynamic-programming passage (the architecture review of 2026-12-04, its graph
// evaluation discussion) distinguishes evaluation strategies beside the recurrence: memoization is
// demand-driven, tabulation fills an explicit dependency-respecting order, and the rolling-array,
// sparse and dense forms are the result-storage choices on top. Memoizer and DenseMemoizer are the
// demand-driven pair - both recurse from the state asked for - so Tabulation states the other
// strategy: every state of an integer range, in ascending order, with the recurrence reading what is
// already filled and no recursion anywhere.
//
// The guarantee that buys is the stack: a recurrence whose dependency chain is a thousand states deep
// fills without one call frame, where both memoizers would recurse to that depth. The price is that
// every state in the range is computed whether the answer needs it or not, which is the opposite bet
// to DenseMemoizer's (which fills nothing on its own and pays per state reached).
//
// The dependency law is checked, unlike the memoizers' well-foundedness: the fill order makes a read
// of a state not yet filled observable, so Replay throws rather than returning a default, and a
// recurrence whose dependencies point forward reports that at the read instead of answering wrongly.
// A rolling-array realization - discarding results after their final use - is a space choice the
// caller makes over the returned table, not a fourth engine.
/// <summary>
/// Fills every state of an integer range in ascending order, the explicit evaluation order a
/// tabulated recurrence needs.
/// </summary>
public static class Tabulation
{
    private const string DependencyOrderMessage =
        "A tabulated state read a state that had not been filled yet: dependencies must point to lower states.";

    /// <summary>Fills the result of every state 0 to stateCount - 1, in ascending order.</summary>
    /// <param name="stateCount">How many states to fill, at least 0; the results array's length.</param>
    /// <param name="recurrence">
    /// The recurrence; it reads each sub-state through the recursion it is handed, and every sub-state
    /// must lie below the state being computed.
    /// </param>
    /// <returns>Each state's result, indexed by the state.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="stateCount"/> is below 0.</exception>
    /// <exception cref="InvalidOperationException">
    /// The recurrence read a state that had not been filled yet, or a negative one.
    /// </exception>
    public static TResult[] Fill<TResult>(int stateCount, IRecurrence<int, TResult> recurrence)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stateCount);
        ArgumentNullException.ThrowIfNull(recurrence);

        var results = new TResult[stateCount];
        var run = new TableRun<TResult>(results);

        for (var state = 0; state < stateCount; state++)
        {
            run.Current = state;
            results[state] = recurrence.Replay(state, run);
        }

        return results;
    }

    // The recursion a tabulated recurrence is handed: a read of an already-filled state, never a
    // recursive call. Current is the state being computed, set by the fill loop before each call.
    private sealed class TableRun<TResult>(TResult[] results) : IRecurrence<int, TResult>
    {
        internal int Current { get; set; }

        public TResult Replay(int state, IRecurrence<int, TResult> rest)
        {
            if (state < 0 || state >= Current)
            {
                throw new InvalidOperationException(DependencyOrderMessage);
            }

            return results[state];
        }
    }
}
