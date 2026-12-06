using DSAExperimentation.DataStructures;
using DSAExperimentation.Algorithms.Search.Backtracking;
using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.Algorithms.Sequences.Sorting;

namespace DSAExperimentation.LeetCode.Solutions.ClosestSubsequenceSum;

// LeetCode 1755. Closest Subsequence Sum: over every subsequence of nums (the empty
// one included), the smallest |sum - goal|.
//
// Both strategies enumerate subset sums; they differ in how many they have to touch:
//
// - MinAbsoluteDifferenceByBruteForceSubsets walks all 2^n subset masks of the whole
//   array. This is the "what you would write without this repo" arm, deliberately
//   plain BCL bit twiddling - it was previously only the benchmark's unasserted
//   baseline. Its enumeration is an unsigned 64-bit mask, so it covers every length up
//   to 63 elements and refuses past that; at LC 1755's own bound of 40 the sums stay
//   within 40 * 10^7 = 4*10^8 and their distance from goal within 1.4*10^9, both of
//   which fit an int.
// - MinAbsoluteDifferenceByMeetInTheMiddle splits the array in half and enumerates each
//   half's 2^(n/2) subset sums with Backtrack.Search (the Subsets precedent), sorts
//   one half with MergeSort over an ArrayIndexedSequence, and pairs each sum from the
//   other half with its closest partner via BinarySearch.LowerBound - 2*2^(n/2) work
//   instead of 2^n.
//
// Neither strategy short-circuits on an exact match, so both always scan to
// completion regardless of goal.
[LeetCodeQuestion("closest-subsequence-sum", LeetCodeAnswerOrder.AsWritten)]
internal static class ClosestSubsequenceSumSolution
{
    private const int Taken = 1;

    // The most element positions an unsigned 64-bit mask can address: 1UL << 63 is the
    // last positive bound, and the subset space past it cannot be represented at all.
    private const int LargestMaskableElementCount = 63;

    [LeetCodeReach(typeof(ClosestSubsequenceSumReach))]
    public static int MinAbsoluteDifferenceByBruteForceSubsets(int[] nums, int goal)
    {
        var bound = SubsetMaskBound(nums.Length);
        var best = int.MaxValue;

        for (var mask = 0UL; mask < bound; mask++)
        {
            best = Math.Min(best, Math.Abs(SumOfMask(nums, mask) - goal));
        }

        return best;
    }

    private static int SumOfMask(int[] nums, ulong mask)
    {
        var sum = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if ((mask & (1UL << i)) != 0)
            {
                sum += nums[i];
            }
        }

        return sum;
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
                "The subset enumeration's 64-bit mask reaches 63 elements at most.");
        }

        return 1UL << elementCount;
    }

    [LeetCodeReach(typeof(ClosestSubsequenceSumReach))]
    public static int MinAbsoluteDifferenceByMeetInTheMiddle(int[] nums, int goal)
    {
        var mid = nums.Length / AlgorithmConstants.HalvingFactor;
        var leftSums = SubsetSums(nums[..mid]);
        var rightSums = SubsetSums(nums[mid..]).ToArray();
        MergeSort.Sort(rightSums);

        return FindClosestSumToGoal(leftSums, rightSums, goal);
    }

    // Every subset sum of one half, as a take/skip decision per position: the choice
    // set is SkipOrTake and the state carries the running sum, so Unchoose only has
    // to subtract back the element Choose added.
    private static List<int> SubsetSums(int[] part)
    {
        var sums = new List<int>();
        var state = new SumState();

        Backtrack.Search<SumState, int>(
            state,
            isSolution: s => s.NextIndex == part.Length,
            candidates: s => s.NextIndex < part.Length ? SkipOrTake() : Array.Empty<int>(),
            choose: (s, take) => ChooseSubsetElement(s, take, part),
            unchoose: (s, take) => UnchooseSubsetElement(s, take, part),
            onSolution: s => sums.Add(s.Sum));

        return sums;
    }

    // The two choices open at every position: leave the element out of the subset, or
    // take it in.
    private static int[] SkipOrTake() => [0, Taken];

    private static void ChooseSubsetElement(SumState state, int take, int[] part)
    {
        if (take == Taken)
        {
            state.Sum += part[state.NextIndex];
        }

        state.NextIndex++;
    }

    private static void UnchooseSubsetElement(SumState state, int take, int[] part)
    {
        state.NextIndex--;

        if (take == Taken)
        {
            state.Sum -= part[state.NextIndex];
        }
    }

    // LowerBound lands on the first right-hand sum that is not below the shortfall
    // goal - leftSum; the closest partner is that one or the one just before it, so
    // both are priced.
    private static int FindClosestSumToGoal(
        List<int> leftSums,
        int[] rightSums,
        int goal)
    {
        var best = int.MaxValue;

        foreach (var leftSum in leftSums)
        {
            var index = BinarySearch.LowerBound(rightSums, goal - leftSum);

            if (index < rightSums.Length)
            {
                best = Math.Min(best, Math.Abs(leftSum + rightSums[index] - goal));
            }

            if (index > 0)
            {
                best = Math.Min(best, Math.Abs(leftSum + rightSums[index - 1] - goal));
            }
        }

        return best;
    }

    private sealed class SumState
    {
        public int Sum { get; set; }
        public int NextIndex { get; set; }
    }
}
