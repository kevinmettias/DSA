namespace DSAExperimentation.LeetCode.Solutions.CoinChangeII;

// LC 518's promise about its input: the constraints hold and the final answer fits a signed 32-bit
// integer. LeetCode's judge never poses another. A generated case can count more combinations than
// that - the reference's unbounded Python integers answer what the int strategies wrap - so a
// harness that runs them asks this first.
internal static class CoinChangeIIPromise
{
    private const int LargestAmount = 5000;
    private const int MostCoins = 300;
    private const int LargestCoin = 5000;

    // One past the largest count a signed int holds, so a saturated count stays exact under
    // addition.
    private const long PastInt = int.MaxValue + 1L;

    public static bool IsKeptBy(int amount, int[] coins)
    {
        if (!IsWithinStatedBounds(amount, coins))
        {
            return false;
        }

        var counts = new long[amount + 1];
        counts[0] = 1;

        foreach (var coin in coins)
        {
            for (var reached = coin; reached <= amount; reached++)
            {
                counts[reached] = Math.Min(PastInt, counts[reached] + counts[reached - coin]);
            }
        }

        return counts[amount] < PastInt;
    }

    // The statement's "0 <= amount <= 5000", "1 <= coins.length <= 300" and "1 <= coins[i] <= 5000".
    private static bool IsWithinStatedBounds(int amount, int[] coins) =>
        amount >= 0 && amount <= LargestAmount
            && coins.Length >= 1 && coins.Length <= MostCoins
            && coins.All(coin => coin >= 1 && coin <= LargestCoin);
}
