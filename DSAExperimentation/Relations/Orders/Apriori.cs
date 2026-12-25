namespace DSAExperimentation.Relations.Orders;

/// <summary>Apriori frequent-itemset mining over transaction item sets.</summary>
public static class Apriori
{
    /// <summary>Finds all itemsets occurring in at least the minimum number of transactions.</summary>
    /// <param name="transactions">Each transaction's item ids.</param>
    /// <param name="minimumSupport">The minimum transaction count.</param>
    /// <returns>The frequent itemsets, sorted by length and then lexicographically.</returns>
    public static IReadOnlyList<int[]> FrequentItemsets(IReadOnlyList<int[]> transactions, int minimumSupport)
    {
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minimumSupport);
        var frequent = new List<int[]>();
        var previous = new List<int[]>();

        foreach (var item in transactions.SelectMany(transaction => transaction).Distinct().Order())
        {
            var candidate = new[] { item };
            if (Support(transactions, candidate) >= minimumSupport)
            {
                previous.Add(candidate);
                frequent.Add(candidate);
            }
        }

        while (previous.Count > 0)
        {
            var candidates = new List<int[]>();

            for (var first = 0; first < previous.Count; first++)
            {
                for (var second = first + 1; second < previous.Count; second++)
                {
                    var joined = Join(previous[first], previous[second]);
                    if (joined is null || candidates.Any(existing => existing.SequenceEqual(joined)))
                    {
                        continue;
                    }

                    if (AllSubsetsFrequent(joined, previous) && Support(transactions, joined) >= minimumSupport)
                    {
                        candidates.Add(joined);
                    }
                }
            }

            previous = candidates;
            frequent.AddRange(candidates);
        }

        return frequent;
    }

    private static int[]? Join(int[] left, int[] right)
    {
        if (left.Length != right.Length)
        {
            return null;
        }

        for (var index = 0; index < left.Length - 1; index++)
        {
            if (left[index] != right[index])
            {
                return null;
            }
        }

        var joined = new int[left.Length + 1];
        Array.Copy(left, joined, left.Length);
        joined[^1] = right[^1];
        return joined;
    }

    private static bool AllSubsetsFrequent(int[] candidate, List<int[]> previous)
    {
        for (var omitted = 0; omitted < candidate.Length; omitted++)
        {
            var subset = candidate.Where((_, index) => index != omitted).ToArray();
            if (!previous.Any(existing => existing.SequenceEqual(subset)))
            {
                return false;
            }
        }

        return true;
    }

    private static int Support(IReadOnlyList<int[]> transactions, int[] itemset)
    {
        var count = 0;
        foreach (var transaction in transactions)
        {
            if (itemset.All(item => transaction.Contains(item)))
            {
                count++;
            }
        }

        return count;
    }
}
