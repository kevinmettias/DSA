using DSAExperimentation.Domain.Mathematics.Geometry;
using DSAExperimentation.Algorithms.Sequences.Sorting;

namespace DSAExperimentation.LeetCode.Solutions.FindPolygonWithTheLargestPerimeter;

// LeetCode 2971. Find Polygon With the Largest Perimeter: choose >= 3 side
// lengths from nums (any subset, not necessarily contiguous) whose longest
// side is smaller than the sum of the rest, maximizing total perimeter, or
// report -1 if no such choice exists.
//
// When sides close into a polygon is the flat plane's (Domain/Mathematics/Geometry): both arms ask
// EuclideanPolygons, the running-sum arm of each side from the top and the subset baseline of each
// subset's longest side (ARCHITECTURE §17.5).
[LeetCodeQuestion("find-polygon-with-the-largest-perimeter", LeetCodeAnswerOrder.AsWritten)]
internal static class FindPolygonWithTheLargestPerimeterSolution
{
    // The most element positions an unsigned 64-bit mask can address: 1UL << 63 is the
    // last positive bound, and the subset space past it cannot be represented at all.
    internal const int LargestMaskableElementCount = 63;

    // Textbook baseline: try every subset of size >= 3 directly against the
    // problem's own definition (longest side < sum of the rest), tracking
    // the largest valid perimeter seen. Correct without any sorting insight
    // at all - O(2^n * n) - the same shape as
    // CountTheNumberOfGoodPartitionsSolution's brute-force arm, and the one
    // the composed strategy below has to justify itself against. Its enumeration is an
    // unsigned 64-bit mask, so it covers every length up to 63 and refuses past that;
    // the question allows 10^5 sides. Within that domain 63 sides of at most 10^9 keep
    // every perimeter under 6.3*10^10, which fits a long.
    [LeetCodeDomain(typeof(FindPolygonWithTheLargestPerimeterDomain))]
    [StrategyRoles(StrategyRole.Restricted)]
    [LeetCodeReach(typeof(FindPolygonWithTheLargestPerimeterReach))]
    public static long LargestPerimeterByBruteForceSubsets(int[] nums)
    {
        var bound = SubsetMaskBound(nums.Length);
        long best = LeetCodeAnswer.None;

        for (var mask = 1UL; mask < bound; mask++)
        {
            if (TryPerimeter(nums, mask, out var perimeter) && perimeter > best)
            {
                best = perimeter;
            }
        }

        return best;
    }

    private static bool TryPerimeter(int[] nums, ulong mask, out long perimeter)
    {
        perimeter = 0;
        var count = 0;
        var longest = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if ((mask & (1UL << i)) == 0)
            {
                continue;
            }

            perimeter += nums[i];
            longest = Math.Max(longest, nums[i]);
            count++;
        }

        return count >= EuclideanPolygons.FewestSides
            && EuclideanPolygons.CanClose(longest, perimeter - longest);
    }

    // The subset space's bound, and the strategy's declared domain: an unsigned 64-bit
    // mask reaches element positions 0..62, so 1UL << 63 is the last bound that counts
    // every subset rather than wrapping back to 1 (1L << 63 is negative and not a bound).
    // Past 63 elements the subsets cannot be represented, and the strategy refuses.
    internal static ulong SubsetMaskBound(int elementCount)
    {
        if (elementCount > LargestMaskableElementCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(elementCount),
                elementCount,
                FindPolygonWithTheLargestPerimeterDomain.Reason);
        }

        return 1UL << elementCount;
    }

    // Sort with this repo's own MergeSort over an ArrayIndexedSequence<int> -
    // the same composition SortAnArraySolutionTests already proves out for LC 912 -
    // then a single greedy scan from the largest side down: dropping
    // sorted[i] only happens when it is at least half of what's left, so
    // every drop at least halves the remaining total and the scan itself is
    // O(log(sum nums)) steps regardless of n. O(n log n) sorting is what's
    // left to dominate either arm's running time.
    public static long LargestPerimeterBySortedRunningSum(int[] nums)
    {
        var sorted = MergeSort.SortedCopy(nums);
        var total = TotalPerimeter(sorted);

        for (var i = sorted.Length - 1; i >= EuclideanPolygons.FewestSides - 1; i--)
        {
            var sumOfSmaller = total - sorted[i];

            if (EuclideanPolygons.CanClose(sorted[i], sumOfSmaller))
            {
                return total;
            }

            total = sumOfSmaller;
        }

        return LeetCodeAnswer.None;
    }

    private static long TotalPerimeter(int[] sorted)
    {
        var total = 0L;

        foreach (var side in sorted)
        {
            total += side;
        }

        return total;
    }
}
