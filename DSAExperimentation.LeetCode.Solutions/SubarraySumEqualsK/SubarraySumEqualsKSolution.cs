using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Joins.Earlier;
using DSAExperimentation.Relations.Joins.Stretches;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.LeetCode.Solutions.SubarraySumEqualsK;

// LeetCode 560. Subarray Sum Equals K: count subarrays summing to k. A subarray
// nums[i+1..j] sums to k exactly when prefixSum[j] - prefixSum[i] == k, and several
// earlier indices can share the same prefix sum, so the COUNT (not just existence)
// of each earlier prefix sum must be tracked - the same running-prefix-sum move
// ContinuousSubarraySumSolution already makes with this repo's own HashMap<int,int>.
//
// That move has parts, and CountByStretchSum puts them together: how steps add up (any
// group), what a stretch is worth (here one, so that adding counts them), and how the
// earlier places are kept (their sum under each total). 437 is the same sum down a tree,
// 523 asks for a remainder and for the length, and 1124 for the length alone.
[LeetCodeQuestion("subarray-sum-equals-k", LeetCodeAnswerOrder.AsWritten)]
internal static class SubarraySumEqualsKSolution
{
    // Baseline: the textbook O(n^2) double loop over every (start, end) pair. BCL
    // only internally - no repo container beyond the caller-supplied array.
    [StrategyRoles(StrategyRole.Reference)]
    public static int CountByBruteForce(int[] nums, int targetSum)
    {
        var count = 0;

        for (var start = 0; start < nums.Length; start++)
        {
            var sum = 0;
            for (var end = start; end < nums.Length; end++)
            {
                sum += nums[end];
                if (sum == targetSum)
                {
                    count++;
                }
            }
        }

        return count;
    }

    [StrategyRoles(StrategyRole.Interview)]
    public static int CountByPrefixSumHashMap(int[] nums, int targetSum)
    {
        var countByPrefixSum = new HashMap<int, int>();
        countByPrefixSum.Set(0, 1);

        var prefixSum = 0;
        var count = 0;

        foreach (var num in nums)
        {
            prefixSum += num;

            if (countByPrefixSum.TryGetValue(prefixSum - targetSum, out var matches))
            {
                count += matches;
            }

            countByPrefixSum.TryGetValue(prefixSum, out var existingCount);
            countByPrefixSum.Set(prefixSum, existingCount + 1);
        }

        return count;
    }

    [StrategyRoles(StrategyRole.Composed)]
    public static int CountByStretchSum(int[] nums, int targetSum) =>
        new StretchSum<
            int, int, int, PlusTimes<int>,
            TotalInGroup<int, int, Addition<int>, OwnValue<int>>,
            OneEach<int, PlusTimes<int>>,
            SummedPositions<int, int, PlusTimes<int>, HashVertexMap<int, int>>>(
            new(targetSum, default), default, new(new())).Along(nums);
}
