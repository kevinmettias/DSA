namespace DSAExperimentation.Relations.Orders.Schedules;

/// <summary>A two-machine flow-shop job with machine processing times.</summary>
/// <param name="MachineOne">Processing time on machine 1.</param>
/// <param name="MachineTwo">Processing time on machine 2.</param>
public readonly record struct FlowShopJob(int MachineOne, int MachineTwo);

/// <summary>Johnson's rule for optimal two-machine flow-shop ordering.</summary>
public static class JohnsonFlowShop
{
    /// <summary>Computes the optimal job order by Johnson's rule.</summary>
    /// <param name="jobs">The jobs.</param>
    /// <returns>The job indices in optimal order.</returns>
    public static int[] Order(IReadOnlyList<FlowShopJob> jobs)
    {
        ArgumentNullException.ThrowIfNull(jobs);
        if (jobs.Count == 0)
        {
            throw new ArgumentException("At least one job is required.", nameof(jobs));
        }

        if (jobs.Any(job => job.MachineOne < 0 || job.MachineTwo < 0))
        {
            throw new ArgumentException("Processing times must be nonnegative.", nameof(jobs));
        }

        var front = new List<int>();
        var back = new List<int>();
        var remaining = Enumerable.Range(0, jobs.Count).ToList();
        while (remaining.Count > 0)
        {
            var bestIndex = remaining
                .OrderBy(index => Math.Min(jobs[index].MachineOne, jobs[index].MachineTwo))
                .ThenBy(index => index)
                .First();
            if (jobs[bestIndex].MachineOne <= jobs[bestIndex].MachineTwo)
            {
                front.Add(bestIndex);
            }
            else
            {
                back.Insert(0, bestIndex);
            }

            remaining.Remove(bestIndex);
        }

        return [.. front, .. back];
    }

    /// <summary>Computes the makespan of an order.</summary>
    /// <param name="order">The job indices.</param>
    /// <param name="jobs">The jobs.</param>
    /// <returns>The total completion time.</returns>
    public static int Makespan(IReadOnlyList<int> order, IReadOnlyList<FlowShopJob> jobs)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(jobs);
        var machineOne = 0;
        var machineTwo = 0;
        foreach (var index in order)
        {
            machineOne += jobs[index].MachineOne;
            machineTwo = Math.Max(machineTwo, machineOne) + jobs[index].MachineTwo;
        }

        return machineTwo;
    }
}
