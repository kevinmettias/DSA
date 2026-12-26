namespace DSAExperimentation.Products.Sequences.SlidingWindow;

// The review's boundary-maintenance family (the architecture review of 2026-12-04, its boundary
// maintenance table) names binary search, two pointers and sliding windows together; the library
// stated the monotone search and not the window. These are the standard sweeps over one sequence,
// each removing a left edge only when the condition forces it, and each resting on the monotonicity
// law its own doc comment states - unchecked, as such laws always are here:
//
// - Longest: grow right always, shrink left while the window is infeasible; the window that remains is
//   the longest feasible one ending there, and the best over the sweep wins. Needs shrinking to
//   preserve feasibility, so an infeasible window's superwindows are infeasible too.
// - Shortest: grow right always, shrink left while the window is feasible, recording each feasible
//   window; the last one recorded for a right is its shortest, and the best over the sweep wins.
//   Needs growing to preserve feasibility - the opposite law - so a window skipped as infeasible can
//   never become feasible at a later right.
// - Count: Longest's shrink-while-infeasible loop, adding the run of feasible lefts at each right,
//   which sums every feasible window once. Needs shrinking to preserve feasibility, the same law as
//   Longest.
//
// Each sweep reads and mutates the caller's state only through the steps' AddRight and RemoveLeft, so
// the state's contents are the caller's business (a count map, a sum, a set) and the sweep's cost is
// the caller's per-item work plus the O(1) loop overhead. Every item enters once and leaves once, so a
// sweep is O(n) steps.
/// <summary>Sliding-window sweeps over one sequence with a caller's feasibility condition.</summary>
public static class SlidingWindowSearch
{
    /// <summary>
    /// Finds the longest feasible window, shrinking the left edge while the window is infeasible.
    /// </summary>
    /// <typeparam name="TItem">The sequence's element type.</typeparam>
    /// <typeparam name="TState">The window state's type, a reference the steps mutate.</typeparam>
    /// <param name="items">The sequence, swept from left to right.</param>
    /// <param name="steps">
    /// The window state and its operations; shrinking must preserve feasibility, so an infeasible
    /// window's superwindows are infeasible too.
    /// </param>
    /// <returns>The longest feasible window found, or none when no window was feasible.</returns>
    public static SlidingWindowResult Longest<TItem, TState>(ReadOnlySpan<TItem> items, SlidingWindowSteps<TItem, TState> steps)
    {
        var state = steps.State;
        var left = 0;
        var best = new SlidingWindowResult(false, 0, -1);

        for (var right = 0; right < items.Length; right++)
        {
            steps.AddRight(state, items[right]);

            left = ShrunkToFeasible(items, steps, left, right);

            if (left > right)
            {
                continue;
            }

            if (right - left + 1 > best.Length)
            {
                best = new SlidingWindowResult(true, left, right);
            }
        }

        return best;
    }

    /// <summary>
    /// Finds the shortest feasible window, shrinking the left edge while the window is feasible.
    /// </summary>
    /// <typeparam name="TItem">The sequence's element type.</typeparam>
    /// <typeparam name="TState">The window state's type, a reference the steps mutate.</typeparam>
    /// <param name="items">The sequence, swept from left to right.</param>
    /// <param name="steps">
    /// The window state and its operations; growing must preserve feasibility, so a window skipped as
    /// infeasible never becomes feasible at a later right.
    /// </param>
    /// <returns>The shortest feasible window found, or none when no window was feasible.</returns>
    public static SlidingWindowResult Shortest<TItem, TState>(ReadOnlySpan<TItem> items, SlidingWindowSteps<TItem, TState> steps)
    {
        var state = steps.State;
        var left = 0;
        var best = new SlidingWindowResult(false, 0, -1);

        for (var right = 0; right < items.Length; right++)
        {
            steps.AddRight(state, items[right]);

            while (left <= right && steps.IsFeasible(state))
            {
                if (!best.Found || right - left + 1 < best.Length)
                {
                    best = new SlidingWindowResult(true, left, right);
                }

                steps.RemoveLeft(state, items[left]);
                left++;
            }
        }

        return best;
    }

    /// <summary>
    /// Counts the feasible windows, shrinking the left edge while the window is feasible.
    /// </summary>
    /// <typeparam name="TItem">The sequence's element type.</typeparam>
    /// <typeparam name="TState">The window state's type, a reference the steps mutate.</typeparam>
    /// <param name="items">The sequence, swept from left to right.</param>
    /// <param name="steps">
    /// The window state and its operations; shrinking must preserve feasibility, the same law as
    /// <see cref="Longest{TItem, TState}"/>'s.
    /// </param>
    /// <returns>The number of feasible windows, overlapping ones included.</returns>
    public static long Count<TItem, TState>(ReadOnlySpan<TItem> items, SlidingWindowSteps<TItem, TState> steps)
    {
        var state = steps.State;
        var left = 0;
        var count = 0L;

        for (var right = 0; right < items.Length; right++)
        {
            steps.AddRight(state, items[right]);

            left = ShrunkToFeasible(items, steps, left, right);

            if (left <= right)
            {
                // Every left in [left, right] ends a feasible window: the shrink stopped at the first
                // feasible one, and shrinking preserves feasibility.
                count += right - left + 1;
            }
        }

        return count;
    }

    // Drops items from the left until the window is feasible, which is at the latest when it holds none.
    private static int ShrunkToFeasible<TItem, TState>(ReadOnlySpan<TItem> items, SlidingWindowSteps<TItem, TState> steps, int left, int right)
    {
        while (left <= right && !steps.IsFeasible(steps.State))
        {
            steps.RemoveLeft(steps.State, items[left]);
            left++;
        }

        return left;
    }
}
