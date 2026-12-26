using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.LeetCode.Solutions.CombinationSumIV;

// LeetCode 377. Combination Sum IV: counting recurrence
// f(remaining) = sum over nums <= remaining of f(remaining - num). Despite the
// problem's own "combination" wording, order matters (LeetCode counts [1,3] and
// [3,1] as two different combinations for target 4) - the recurrence already
// reflects that by trying every num at every remaining target, not just nums
// at-or-after the previous choice the way a true (order-independent) combination
// count would restrict the inner loop.
//
// Two strategies walk the same recurrence from opposite directions: the textbook
// bottom-up array (indexed 0..target) versus this repo's own Memoizer walking the
// recursion top-down (CoinChange precedent, same unbounded-knapsack shape with a
// sum-reduction instead of a min-reduction). The third says why the shape is the same:
// both sum over the walks along a line whose steps are the numbers. Here a walk counts one,
// and in 322 it counts its steps and the least of these sums is wanted.
[LeetCodeQuestion("combination-sum-iv", LeetCodeAnswerOrder.AsWritten, Promise = typeof(CombinationSumIVPromise))]
internal static class CombinationSumIVSolution
{
    // The textbook bottom-up tabulation. Deliberately written without this repo's
    // primitives - it is the arm the memoized strategy below has to justify itself
    // against.
    public static int CountCombinationsByTabulation(int[] nums, int target)
    {
        var dp = new int[target + 1];
        dp[0] = 1;

        for (var t = 1; t <= target; t++)
        {
            var total = 0;
            foreach (var num in nums)
            {
                if (num <= t)
                {
                    total += dp[t - num];
                }
            }

            dp[t] = total;
        }

        return dp[target];
    }

    public static int CountCombinationsByMemoizedRecursion(int[] nums, int target) =>
        Memoizer.Memoize<int, int>(target, new WaysFor(nums));

    public static int CountCombinationsByLineWalk(int[] nums, int target) =>
        LineWalks.ToByList<PlusTimes<int>, int, EquallyWorthSteps<int>>(new([.. nums.Order()], 1), target);

    // The rule, named: the sequences reaching a remaining target are the sum, over
    // every usable num, of the sequences reaching the target that num leaves behind.
    private sealed class WaysFor(int[] nums) : IRecurrence<int, int>
    {
        public int Replay(int remaining, IRecurrence<int, int> rest)
        {
            if (remaining == 0)
            {
                return 1;
            }

            var total = 0;
            foreach (var num in nums)
            {
                if (num <= remaining)
                {
                    total += rest.Replay(remaining - num, rest);
                }
            }

            return total;
        }
    }
}
