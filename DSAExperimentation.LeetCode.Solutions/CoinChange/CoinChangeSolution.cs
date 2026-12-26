using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Lines;

namespace DSAExperimentation.LeetCode.Solutions.CoinChange;

// LeetCode 322. Coin Change: unbounded-knapsack recurrence
// f(remaining) = 1 + min over coins <= remaining of f(remaining - coin).
//
// The two strategies walk the same recurrence from opposite directions: the
// textbook bottom-up array (indexed 0..amount) versus this repo's own Memoizer
// walking the recursion top-down (HouseRobber/DecodeWays/ClimbingStairs
// precedent) - each remaining amount solved once and reused across every coin
// choice that lands back on it.
//
// FewestCoinsByLineWalk says what the recurrence is: an amount is a place on a line, a coin
// is a step along it, and in minimum and plus the sum over all walks is the fewest steps.
// 377 counts the same walks, and 139 asks whether there is one.
[LeetCodeQuestion("coin-change", LeetCodeAnswerOrder.AsWritten)]
internal static class CoinChangeSolution
{
    // Larger than any reachable dp value (LC bounds amount well below int range)
    // but small enough that Unreachable + 1 cannot overflow.
    private const int Unreachable = int.MaxValue / 2;

    // The textbook bottom-up tabulation. Deliberately written without this repo's
    // primitives - it is the arm the memoized strategy has to justify itself
    // against.
    [StrategyRoles(StrategyRole.Reference)]
    public static int FewestCoinsByTabulation(int[] coins, int amount)
    {
        var dp = new int[amount + 1];

        for (var a = 1; a <= amount; a++)
        {
            var best = Unreachable;
            foreach (var coin in coins)
            {
                if (coin <= a && dp[a - coin] < Unreachable)
                {
                    best = Math.Min(best, dp[a - coin] + 1);
                }
            }

            dp[a] = best;
        }

        var amountIsUnreachable = dp[amount] >= Unreachable;

        return amountIsUnreachable ? LeetCodeAnswer.None : FewestCoinsFor(dp, amount);
    }

    // dp[a] is the fewest coins that make amount a, with Unreachable marking the
    // amounts no coin combination lands on - the entry a finished answer is read
    // from.
    private static int FewestCoinsFor(int[] dp, int amount) => dp[amount];

    [LeetCodeReach(typeof(CoinChangeReach))]
    public static int FewestCoinsByMemoization(int[] coins, int amount)
    {
        var result = Memoizer.Memoize<int, int>(amount, new MinCoinsFor(coins));
        return result >= Unreachable ? LeetCodeAnswer.None : result;
    }

    public static int FewestCoinsByLineWalk(int[] coins, int amount)
    {
        var fewest = LineWalks.ToByList<CheckedMinPlus<int>, int, EquallyWorthSteps<int>>(new([.. coins.Order()], 1), amount);
        return fewest == CheckedMinPlus<int>.Zero ? LeetCodeAnswer.None : fewest;
    }

    // The rule, named: the fewest coins that make an amount are one more than the
    // fewest coins that make it minus any coin small enough to be used.
    private sealed class MinCoinsFor(int[] coins) : IRecurrence<int, int>
    {
        public int Replay(int remaining, IRecurrence<int, int> rest)
        {
            if (remaining == 0)
            {
                return 0;
            }

            if (remaining < 0)
            {
                return Unreachable;
            }

            var best = Unreachable;
            foreach (var coin in coins)
            {
                var sub = rest.Replay(remaining - coin, rest);
                if (sub < Unreachable)
                {
                    best = Math.Min(best, sub + 1);
                }
            }

            return best;
        }
    }
}
