namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Pareto efficiency over a finite list of allocations.</summary>
public static class ParetoEfficiency
{
    /// <summary>Returns the allocations not Pareto dominated by another allocation.</summary>
    /// <param name="allocations">One utility vector per allocation, one entry per agent.</param>
    /// <returns>The indices of Pareto-efficient allocations.</returns>
    public static int[] Frontier(IReadOnlyList<double[]> allocations)
    {
        ArgumentNullException.ThrowIfNull(allocations);
        var efficient = new List<int>();

        for (var candidate = 0; candidate < allocations.Count; candidate++)
        {
            var dominated = false;
            for (var other = 0; other < allocations.Count && !dominated; other++)
            {
                if (candidate == other)
                {
                    continue;
                }

                var weaklyBetter = true;
                var strictlyBetter = false;
                for (var agent = 0; agent < allocations[candidate].Length; agent++)
                {
                    if (allocations[other][agent] < allocations[candidate][agent])
                    {
                        weaklyBetter = false;
                        break;
                    }

                    strictlyBetter |= allocations[other][agent] > allocations[candidate][agent];
                }

                dominated = weaklyBetter && strictlyBetter;
            }

            if (!dominated)
            {
                efficient.Add(candidate);
            }
        }

        return [.. efficient];
    }
}
