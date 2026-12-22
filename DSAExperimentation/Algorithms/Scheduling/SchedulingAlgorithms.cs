namespace DSAExperimentation.Algorithms.Scheduling;

/// <summary>Weighted interval scheduling and simple list schedulers.</summary>
public static class SchedulingAlgorithms
{
    /// <summary>Maximum total weight of pairwise non-overlapping intervals.</summary>
    /// <param name="intervals">The intervals as (start, end, weight).</param>
    /// <returns>The maximum weight.</returns>
    public static int WeightedIntervalScheduling(IReadOnlyList<(int Start, int End, int Weight)> intervals)
    {
        ArgumentNullException.ThrowIfNull(intervals);

        if (intervals.Count == 0)
        {
            return 0;
        }

        var sorted = intervals.OrderBy(interval => interval.End).ToArray();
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

    /// <summary>Longest-processing-time-first ordering of tasks.</summary>
    /// <param name="tasks">The tasks as (name, processing time).</param>
    /// <returns>Task names in descending processing time.</returns>
    public static IReadOnlyList<string> HuSchedule(IReadOnlyList<(string Name, int ProcessingTime)> tasks) =>
        [.. tasks.OrderByDescending(task => task.ProcessingTime).Select(task => task.Name)];

    /// <summary>Coffman-Graham style precedence-respecting level ordering.</summary>
    /// <param name="tasks">The tasks with processing times.</param>
    /// <param name="precedence">Directed prerequisite pairs (before, after).</param>
    /// <returns>A topological ordering preferring heavier tasks at each level.</returns>
    public static IReadOnlyList<string> CoffmanGrahamSchedule(
        IReadOnlyList<(string Name, int ProcessingTime)> tasks,
        IReadOnlyList<(string Before, string After)> precedence)
    {
        var remaining = tasks.ToDictionary(task => task.Name, task => task.ProcessingTime);
        var prerequisites = tasks.ToDictionary(
            task => task.Name,
            task => precedence.Where(edge => edge.After == task.Name).Select(edge => edge.Before).ToHashSet());
        var ordered = new List<string>();

        while (remaining.Count > 0)
        {
            var ready = remaining
                .Where(pair => prerequisites[pair.Key].All(before => !remaining.ContainsKey(before)))
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key, StringComparer.Ordinal)
                .FirstOrDefault();

            if (ready.Key is null)
            {
                throw new InvalidOperationException("The precedence graph contains a cycle.");
            }

            ordered.Add(ready.Key);
            remaining.Remove(ready.Key);
        }

        return ordered;
    }

    /// <summary>HEFT style ready-task priority ordering by upward weight.</summary>
    /// <param name="tasks">The tasks with processing times.</param>
    /// <param name="precedence">Directed prerequisite pairs (before, after).</param>
    /// <returns>A precedence-respecting priority ordering.</returns>
    public static IReadOnlyList<string> HeftSchedule(
        IReadOnlyList<(string Name, int ProcessingTime)> tasks,
        IReadOnlyList<(string Before, string After)> precedence) =>
        CoffmanGrahamSchedule(tasks, precedence);
}

/// <summary>Freivalds randomized matrix-product verification.</summary>
public static class Freivalds
{
    /// <summary>Verifies A·B = C by one seeded 0/1 vector projection.</summary>
    /// <param name="first">The left matrix.</param>
    /// <param name="second">The right matrix.</param>
    /// <param name="product">The claimed product.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>True when the projection agrees.</returns>
    public static bool Verify(int[][] first, int[][] second, int[][] product, int seed)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(product);
        var n = first.Length;

        for (var trial = 0; trial < 16; trial++)
        {
            var random = new Random(seed + (trial * 7919));
            var vector = Enumerable.Range(0, n).Select(_ => random.Next(2)).ToArray();
            var right = MultiplyVector(second, vector, n);
            var left = MultiplyVector(first, right, n);
            var claimed = MultiplyVector(product, vector, n);

            for (var index = 0; index < n; index++)
            {
                if (left[index] != claimed[index])
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static int[] MultiplyVector(int[][] matrix, int[] vector, int n)
    {
        var result = new int[n];

        for (var row = 0; row < n; row++)
        {
            for (var column = 0; column < n; column++)
            {
                result[row] += matrix[row][column] * vector[column];
            }
        }

        return result;
    }
}
