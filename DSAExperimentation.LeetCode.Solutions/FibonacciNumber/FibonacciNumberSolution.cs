using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.LeetCode.Solutions.FibonacciNumber;

// LeetCode 509. Fibonacci Number: fib(n) = fib(n-1) + fib(n-2).
//
// FibByNaiveRecursion is the textbook exponential double recursion the composed
// solution has to justify itself against; FibByMemoizedTopDown expresses the same
// recurrence directly through this repo's Memoizer as O(n) top-down DP - the same
// ClimbingStairsSolution precedent, minus the "+1 shift" Climbing Stairs applies on top
// of the same shape. FibByIterativeRollingPair is the O(n)-time, O(1)-space loop a
// memo table does not need to exist to beat.
[LeetCodeQuestion("fibonacci-number", LeetCodeAnswerOrder.AsWritten)]
internal static class FibonacciNumberSolution
{
    // Offset back to the second predecessor in the recurrence fib(n-1) + fib(n-2).
    private const int SecondPredecessorOffset = 2;

    // The textbook O(2^n) double recursion, deliberately written without this
    // repo's primitives - the arm FibByMemoizedTopDown is measured against.
    public static int FibByNaiveRecursion(int sequenceIndex)
        => sequenceIndex <= 1
            ? sequenceIndex
            : SumOfPredecessors(
                FibByNaiveRecursion(sequenceIndex - 1),
                FibByNaiveRecursion(sequenceIndex - SecondPredecessorOffset));

    // The recurrence's own sum, reached only once both predecessors have been computed.
    private static int SumOfPredecessors(int first, int second) => first + second;

    public static int FibByMemoizedTopDown(int sequenceIndex) =>
        Memoizer.Memoize<int, int>(sequenceIndex, new SumOfTwoPredecessors());

    // The same recurrence rolled forward bottom-up, keeping only the two predecessors
    // the next value needs.
    public static int FibByIterativeRollingPair(int sequenceIndex)
    {
        if (sequenceIndex <= 1)
        {
            return sequenceIndex;
        }

        var (previous, current) = (0, 1);

        for (var index = SecondPredecessorOffset; index <= sequenceIndex; index++)
        {
            (previous, current) = (current, SumOfPredecessors(previous, current));
        }

        return current;
    }

    // The recurrence, as a named type: 0 and 1 are themselves, and every later value is
    // the sum of its two predecessors.
    // A term is the number of ways to write the index before it as ones and twos in order, so it counts the walks along a
    // line in such steps. The term 0 has no index before it.
    public static int FibByLineWalk(int sequenceIndex) =>
        sequenceIndex == 0 ? 0 : LineWalks.To<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(SecondPredecessorOffset), sequenceIndex - 1);

    // The same sum with the longest step fixed: a loop with a variable for each result still needed, which a program worked
    // out from the general one.
    [StrategyRoles(StrategyRole.Specialized)]
    public static int FibByWrittenOutWalk(int sequenceIndex) =>
        sequenceIndex == 0 ? 0 : ShortStepWalks.ReachingTwo<PlusTimes<int>, int, FreeSteps<int, PlusTimes<int>>>(new(SecondPredecessorOffset), sequenceIndex - 1);

    private sealed class SumOfTwoPredecessors : IRecurrence<int, int>
    {
        public int Replay(int value, IRecurrence<int, int> rest)
        {
            if (value <= 1)
            {
                return value;
            }

            var firstPredecessor = rest.Replay(value - 1, rest);
            var secondPredecessor = rest.Replay(value - SecondPredecessorOffset, rest);

            return SumOfPredecessors(firstPredecessor, secondPredecessor);
        }
    }
}
