using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Relations.Orders.Schedules;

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
