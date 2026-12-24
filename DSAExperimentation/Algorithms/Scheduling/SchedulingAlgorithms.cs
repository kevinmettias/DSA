namespace DSAExperimentation.Algorithms.Scheduling;

/// <summary>Weighted interval scheduling and the earliest-deadline order.</summary>
public static class SchedulingAlgorithms
{
    /// <summary>Maximum total weight of pairwise non-overlapping intervals; one may start where another ends.</summary>
    /// <param name="intervals">The intervals as (start, end, weight).</param>
    /// <returns>The maximum weight.</returns>
    public static int WeightedIntervalScheduling(IReadOnlyList<(int Start, int End, int Weight)> intervals)
    {
        ArgumentNullException.ThrowIfNull(intervals);

        // An interval of no length comes after the ones that end where it stands, so equal ends go by their starts.
        var sorted = intervals.OrderBy(interval => interval.End).ThenBy(interval => interval.Start).ToArray();
        var dp = new int[sorted.Length + 1];

        for (var index = 1; index <= sorted.Length; index++)
        {
            var current = sorted[index - 1];
            var previous = 0;

            for (var back = index - 1; back >= 1; back--)
            {
                if (sorted[back - 1].End <= current.Start)
                {
                    previous = back;
                    break;
                }
            }

            dp[index] = Math.Max(dp[index - 1], dp[previous] + current.Weight);
        }

        return dp[sorted.Length];
    }

    /// <summary>Earliest-deadline-first ordering of unit tasks.</summary>
    /// <param name="tasks">The tasks as (name, deadline, weight).</param>
    /// <returns>Task names in deadline order.</returns>
    public static IReadOnlyList<string> EarliestDeadlineFirst(
        IReadOnlyList<(string Name, int Deadline, int Weight)> tasks) =>
        [.. tasks.OrderBy(task => task.Deadline).Select(task => task.Name)];
}

/// <summary>Freivalds randomized matrix-product verification.</summary>
public static class Freivalds
{
    private const int Trials = 16;

    // Where the claim D = A·B − C is not 0 it has a row that is not, and a random vector of zeros and ones is orthogonal to
    // that row at most half the time. The vectors are independent, so all of them miss with probability 2^-16 at most.
    /// <summary>Verifies A·B = C by comparing both sides on random vectors of zeros and ones.</summary>
    /// <param name="first">The left matrix.</param>
    /// <param name="second">The right matrix, with a row for each column of the left one.</param>
    /// <param name="product">The claimed product.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>False when the product is certainly wrong, and true when no vector tells the two sides apart.</returns>
    public static bool Verify(int[][] first, int[][] second, int[][] product, int seed)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(product);
        var columns = second.Length == 0 ? 0 : second[0].Length;

        if (first.Any(row => row.Length != second.Length)
            || second.Any(row => row.Length != columns)
            || product.Length != first.Length
            || product.Any(row => row.Length != columns))
        {
            throw new ArgumentException("The shapes of the matrices do not fit a product.", nameof(product));
        }

        var random = new Random(seed);

        for (var trial = 0; trial < Trials; trial++)
        {
            Int128[] vector = [.. Enumerable.Range(0, columns).Select(_ => (Int128)random.Next(2))];

            if (!Apply(first, Apply(second, vector)).SequenceEqual(Apply(product, vector)))
            {
                return false;
            }
        }

        return true;
    }

    private static Int128[] Apply(int[][] matrix, Int128[] vector) =>
        [.. matrix.Select(row => row.Zip(vector).Aggregate(Int128.Zero, (sum, pair) => sum + (pair.First * pair.Second)))];
}
