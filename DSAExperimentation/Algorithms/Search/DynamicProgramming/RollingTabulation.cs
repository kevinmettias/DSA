namespace DSAExperimentation.Algorithms.Search.DynamicProgramming;

// The review's rolling-array evaluation strategy (the architecture review of 2026-12-04, its graph
// evaluation discussion) beside tabulation and the memoizers: fill the states in ascending order like
// Tabulation, but keep only the last `window` results, because a state's dependencies never reach
// further back than that. The array is the state count's window rather than the state count's length,
// so a recurrence over a million states reads its last answer from an array of a few slots.
//
// It runs the same IRecurrence<int, TResult> the other engines run, so the recurrence is written once
// and a windowed evaluation is a choice of engine. The dependency law is checked as Tabulation's is,
// and more sharply: a read must lie in the still-kept window below the current state, because a state
// older than the window has already had its slot overwritten and a forward read has not been filled.
// Either way the value is not there, so the run throws instead of returning a stale or default value.
//
// `window` is the most states back a read may reach, so a recurrence that reads state - 2 at its
// furthest needs a window of 2. The fit is the caller's knowledge of the recurrence; the check
// catches a read that reaches outside the window, not one that fits it and is semantically wrong.
/// <summary>
/// Fills every state of an integer range in ascending order, keeping only the last window of results.
/// </summary>
public static class RollingTabulation
{
    private const string WindowMessage = "A rolling tabulation's window must be at least 1.";
    private const string StateCountMessage = "A rolling tabulation must fill at least one state.";
    private const string ReadOutsideWindowMessage =
        "A rolling state read a state outside the window kept below it, or one not yet filled.";

    /// <summary>Fills the results in ascending order, keeping only the last window of them.</summary>
    /// <param name="stateCount">How many states to fill, at least 1.</param>
    /// <param name="window">The most states back a read may reach, at least 1.</param>
    /// <param name="recurrence">
    /// The recurrence; it reads each sub-state through the recursion it is handed, and every sub-state
    /// must lie in the window below the state being computed.
    /// </param>
    /// <returns>The last state's result.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="stateCount"/> is below 1 or <paramref name="window"/> is below 1.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// The recurrence read a state outside the kept window or one not yet filled.
    /// </exception>
    public static TResult Fill<TResult>(int stateCount, int window, IRecurrence<int, TResult> recurrence)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(stateCount, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(window, 1);
        ArgumentNullException.ThrowIfNull(recurrence);

        var ring = new TResult[window];
        var run = new RingRun<TResult>(ring, window);

        for (var state = 0; state < stateCount; state++)
        {
            run.Current = state;
            ring[state % window] = recurrence.Replay(state, run);
        }

        return ring[(stateCount - 1) % window];
    }

    // The recursion a rolling recurrence is handed: a read of a state whose slot still holds it, never
    // a recursive call. Current is the state being computed, set by the fill loop before each call.
    private sealed class RingRun<TResult>(TResult[] ring, int window) : IRecurrence<int, TResult>
    {
        internal int Current { get; set; }

        public TResult Replay(int state, IRecurrence<int, TResult> rest)
        {
            var stillHeld = state >= 0 && state < Current && Current - state <= window;

            if (!stillHeld)
            {
                throw new InvalidOperationException(ReadOutsideWindowMessage);
            }

            return ring[state % window];
        }
    }
}
