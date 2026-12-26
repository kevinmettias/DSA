using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Joins.Earlier;
using DSAExperimentation.Relations.Joins.Stretches;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.LeetCode.Solutions.ContinuousSubarraySum;

// LeetCode 523. Continuous Subarray Sum: does nums contain a subarray of length >= 2
// whose elements sum to a multiple of divisor?
//
// There is one of at least two elements exactly when the longest has at least two. So the
// composed strategy asks 560's sum over stretches for their length instead of their
// number, and for a remainder instead of a total.
[LeetCodeQuestion("continuous-subarray-sum", LeetCodeAnswerOrder.AsWritten)]
internal static class ContinuousSubarraySumSolution
{
    // LeetCode requires the subarray's start and end indices to differ, i.e. at least
    // two elements.
    private const int MinimumSubarrayLength = 2;

    // The textbook answer: every start/end pair, summing as it extends - O(n^2),
    // deliberately without this repo's primitives. The arm the hashmap-prefix-
    // remainder strategy below has to justify itself against.
    [StrategyRoles(StrategyRole.Reference)]
    public static bool HasSubarraySumMultipleOfKByBruteForce(int[] nums, int divisor)
    {
        for (var start = 0; start < nums.Length; start++)
        {
            var sum = 0;
            for (var end = start; end < nums.Length; end++)
            {
                sum += nums[end];
                if (end - start >= MinimumSubarrayLength - 1 && sum % divisor == 0)
                {
                    return true;
                }
            }
        }

        return false;
    }

    // This repo's own HashMap<int,int> (remainder -> earliest index it was first seen
    // at) - the exact "first occurrence index" shape ContainsDuplicateII already uses,
    // just keyed by running-sum remainder instead of by value. Two indices sharing a
    // remainder means the subarray between them sums to a multiple of divisor; seeding the
    // map with {0: -1} lets a subarray starting at index 0 register the same way as
    // any other.
    [StrategyRoles(StrategyRole.Interview)]
    public static bool HasSubarraySumMultipleOfKByHashMapPrefixRemainder(int[] nums, int divisor)
    {
        var firstIndexByRemainder = new HashMap<int, int>();
        firstIndexByRemainder.Set(0, -1);

        return HasRepeatedRemainder(nums, divisor, firstIndexByRemainder);
    }

    // The longest stretch whose total leaves no remainder. It goes on to the end where the
    // two above stop at the first find.
    [StrategyRoles(StrategyRole.Composed)]
    public static bool HasSubarraySumMultipleOfKByStretchSum(int[] nums, int divisor) =>
        new StretchSum<
            int, int, int, MaxPlus<int>,
            RemainderOfTotal<int, OwnValue<int>>,
            LengthInSteps,
            SummedPositions<int, int, MaxPlus<int>, HashVertexMap<int, int>>>(
            new(divisor, 0, default), default, new(new())).Along(nums) >= MinimumSubarrayLength;

    // Walks the running-sum remainders against their first-occurrence index: a remainder
    // seen before at `firstIndex` closes a subarray of at least MinimumSubarrayLength.
    private static bool HasRepeatedRemainder(int[] nums, int divisor, HashMap<int, int> firstIndexByRemainder)
    {
        var prefixSum = 0;
        for (var i = 0; i < nums.Length; i++)
        {
            prefixSum += nums[i];
            var remainder = prefixSum % divisor;

            if (firstIndexByRemainder.TryGetValue(remainder, out var firstIndex))
            {
                if (i - firstIndex >= MinimumSubarrayLength)
                {
                    return true;
                }
            }
            else
            {
                firstIndexByRemainder.Set(remainder, i);
            }
        }

        return false;
    }
}
