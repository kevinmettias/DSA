using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.LeetCode.Solutions.NthTribonacciNumber;

// LeetCode 1137. N-th Tribonacci Number: T0 = 0, T1 = T2 = 1 and
// Tn = Tn-1 + Tn-2 + Tn-3 thereafter.
//
// TribonacciByNaiveRecursion is the textbook exponential triple recursion the
// composed solution has to justify itself against; TribonacciByMemoizedTopDown
// expresses the same recurrence directly through this repo's Memoizer as O(n)
// top-down DP - the FibonacciNumberSolution shape with three prior terms summed
// instead of two.
[LeetCodeQuestion("n-th-tribonacci-number", LeetCodeAnswerOrder.AsWritten)]
internal static class NthTribonacciNumberSolution
{
    private const int SecondPriorTermOffset = 2;

    private const int ThirdPriorTermOffset = 3;

    // Deliberately written without this repo's primitives: every call re-derives
    // all three predecessors, so the call tree branches three ways at every level.
    [LeetCodeReach(typeof(NthTribonacciNumberReach))]
    public static int TribonacciByNaiveRecursion(int termIndex)
        => termIndex switch
        {
            0 => 0,
            1 or SecondPriorTermOffset => 1,
            _ => TribonacciByNaiveRecursion(termIndex - 1)
                + TribonacciByNaiveRecursion(termIndex - SecondPriorTermOffset)
                + TribonacciByNaiveRecursion(termIndex - ThirdPriorTermOffset)
        };

    public static int TribonacciByMemoizedTopDown(int termIndex)
        => Memoizer.Memoize<int, int>(termIndex, new TribonacciFromPriorTerms());

    // The recurrence, as a named type: each term past the seeds is the sum of the three
    // terms below it, and the seeds are the whole base case.
    // A term is the number of ways to write the index before it as ones, twos and threes in order, so it counts the walks
    // along a line in such steps. The term 0 has no index before it.
    public static int TribonacciByLineWalk(int termIndex) =>
        termIndex == 0 ? 0 : LineWalks.To<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(ThirdPriorTermOffset), termIndex - 1);

    // The same sum with the longest step fixed: a loop with a variable for each result still needed, which a program worked
    // out from the general one.
    [StrategyRoles(StrategyRole.Specialized)]
    public static int TribonacciByWrittenOutWalk(int termIndex) =>
        termIndex == 0 ? 0 : ShortStepWalks.ReachingThree<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(ThirdPriorTermOffset), termIndex - 1);

    private sealed class TribonacciFromPriorTerms : IRecurrence<int, int>
    {
        public int Replay(int term, IRecurrence<int, int> rest) => term switch
        {
            0 => 0,
            1 or SecondPriorTermOffset => 1,
            _ => rest.Replay(term - 1, rest)
                + rest.Replay(term - SecondPriorTermOffset, rest)
                + rest.Replay(term - ThirdPriorTermOffset, rest)
        };
    }
}
