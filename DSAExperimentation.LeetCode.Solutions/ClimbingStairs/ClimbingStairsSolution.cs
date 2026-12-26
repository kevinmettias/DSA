using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.LeetCode.Solutions.ClimbingStairs;

// LeetCode 70. Climbing Stairs: ways(n) = ways(n-1) + ways(n-2), the same shape as
// Fibonacci - natural-looking recursion via this repo's Memoizer, no hand-rolled
// cache.
[LeetCodeQuestion("climbing-stairs", LeetCodeAnswerOrder.AsWritten)]
internal static class ClimbingStairsSolution
{
    private const int MostAtOnce = 2;

    // The textbook arm the memoized recurrence is measured against: the identical
    // recurrence rolled forward from two running totals, so it pays neither
    // Memoizer's dictionary probe per state nor a call stack as deep as stepCount.
    [StrategyRoles(StrategyRole.Reference)]
    public static int CountWaysByIterativeRollingTotals(int stepCount)
    {
        var previous = 1; // ways(0)
        var current = 1;  // ways(1)

        for (var step = 2; step <= stepCount; step++)
        {
            (previous, current) = (current, previous + current);
        }

        return current;
    }

    public static int CountWaysByMemoizedRecurrence(int stepCount) =>
        Memoizer.Memoize<int, int>(stepCount, new WaysFromPreviousTwoSteps());

    // The ways up are the walks along a line in steps of one or two, and to count them every step weighs 1.
    public static int CountWaysByLineWalk(int stepCount) =>
        LineWalks.To<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(MostAtOnce), stepCount);

    // The same sum with the longest step fixed: a loop with a variable for each result still needed, which a program worked
    // out from the general one.
    [StrategyRoles(StrategyRole.Specialized)]
    public static int CountWaysByWrittenOutWalk(int stepCount) =>
        ShortStepWalks.ReachingTwo<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(MostAtOnce), stepCount);

    // The recurrence itself, named: the ways up to the two steps below this one,
    // summed. The base case plus that sum is the whole rule.
    private sealed class WaysFromPreviousTwoSteps : IRecurrence<int, int>
    {
        public int Replay(int state, IRecurrence<int, int> rest)
        {
            if (state <= 1)
            {
                return 1;
            }

            return rest.Replay(state - 1, rest) + rest.Replay(state - 2, rest);
        }
    }
}
