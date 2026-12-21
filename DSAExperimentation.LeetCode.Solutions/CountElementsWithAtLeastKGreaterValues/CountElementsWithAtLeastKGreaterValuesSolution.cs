using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.Algorithms.Sequences.Sorting;

namespace DSAExperimentation.LeetCode.Solutions.CountElementsWithAtLeastKGreaterValues;

// LeetCode 3759. Count Elements With at Least K Greater Values: an element
// qualifies when at least requiredGreaterCount other elements in nums are
// strictly greater than it. Return how many elements qualify.
//
// Sorting turns "how many elements are strictly greater than v" into one
// bisection: once nums is sorted, every index at or past v's own run
// (BinarySearch.UpperBound) holds a strictly greater value, so the count is
// just n minus that insertion point.
[LeetCodeQuestion("count-elements-with-at-least-k-greater-values", LeetCodeAnswerOrder.AsWritten)]
internal static class CountElementsWithAtLeastKGreaterValuesSolution
{
    // The textbook answer: compare every element against every other one.
    // Deliberately written without this repo's primitives - it is the arm the
    // composed solution below has to justify itself against.
    public static int CountQualifiedByBruteForce(int[] nums, int requiredGreaterCount)
    {
        var qualified = 0;

        foreach (var value in nums)
        {
            var greaterCount = 0;

            foreach (var other in nums)
            {
                if (other > value)
                {
                    greaterCount++;
                }
            }

            if (greaterCount >= requiredGreaterCount)
            {
                qualified++;
            }
        }

        return qualified;
    }

    // MergeSort.Sort puts nums in ascending order, then BinarySearch.UpperBound
    // locates the first index past each value's own run - everything from
    // there to the end is strictly greater, so its distance from the end is
    // exactly the "greater than me" count LC 3759 asks for.
    [StrategyRoles(StrategyRole.Composed)]
    public static int CountQualifiedBySortedUpperBound(int[] nums, int requiredGreaterCount)
    {
        var sorted = MergeSort.SortedCopy(nums);

        return CountQualifiedBySortedUpperBound(new ArraySequence<int>(sorted), requiredGreaterCount);
    }

    [StrategyRoles(StrategyRole.Composed)]
    public static int CountQualifiedBySortedUpperBound(
        ArraySequence<int> sortedNums, int requiredGreaterCount)
    {
        var n = sortedNums.Length;
        var qualified = 0;

        for (var i = 0; i < n; i++)
        {
            var greaterCount = n - BinarySearch.UpperBound(sortedNums, sortedNums.Get(i));

            if (greaterCount >= requiredGreaterCount)
            {
                qualified++;
            }
        }

        return qualified;
    }
}
