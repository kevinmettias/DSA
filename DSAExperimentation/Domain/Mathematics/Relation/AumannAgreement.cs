namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Finite Aumann agreement and common-knowledge posterior checks.</summary>
public static class AumannAgreement
{
    /// <summary>Computes each agent's posterior probability of an event at every world.</summary>
    /// <param name="prior">The common prior over worlds.</param>
    /// <param name="partitions">One cell-id per world for each agent.</param>
    /// <param name="eventWorlds">Whether each world belongs to the event.</param>
    /// <returns>Posteriors indexed [agent][world].</returns>
    public static double[][] Posteriors(
        IReadOnlyList<double> prior,
        IReadOnlyList<int[]> partitions,
        IReadOnlyList<bool> eventWorlds)
    {
        ArgumentNullException.ThrowIfNull(prior);
        ArgumentNullException.ThrowIfNull(partitions);
        ArgumentNullException.ThrowIfNull(eventWorlds);
        var worlds = prior.Count;
        if (worlds == 0 || eventWorlds.Count != worlds || partitions.Count == 0
            || partitions.Any(partition => partition.Length != worlds))
        {
            throw new ArgumentException("Worlds, event and agent partitions must match.");
        }

        var result = new double[partitions.Count][];
        for (var agent = 0; agent < partitions.Count; agent++)
        {
            result[agent] = new double[worlds];
            var cellMass = new Dictionary<int, double>();
            var eventMass = new Dictionary<int, double>();
            for (var world = 0; world < worlds; world++)
            {
                var cell = partitions[agent][world];
                cellMass[cell] = cellMass.GetValueOrDefault(cell) + prior[world];
                if (eventWorlds[world])
                {
                    eventMass[cell] = eventMass.GetValueOrDefault(cell) + prior[world];
                }
            }

            for (var world = 0; world < worlds; world++)
            {
                var cell = partitions[agent][world];
                result[agent][world] = cellMass[cell] <= 0 ? 0 : eventMass.GetValueOrDefault(cell) / cellMass[cell];
            }
        }

        return result;
    }

    /// <summary>Computes the common-knowledge component (meet of partitions) containing a world.</summary>
    /// <param name="partitions">One cell-id per world for each agent.</param>
    /// <param name="world">The starting world.</param>
    /// <returns>The worlds reachable through any agent's information cell.</returns>
    public static int[] CommonKnowledgeComponent(IReadOnlyList<int[]> partitions, int world)
    {
        ArgumentNullException.ThrowIfNull(partitions);
        if (partitions.Count == 0)
        {
            throw new ArgumentException("At least one agent partition is required.", nameof(partitions));
        }

        var worlds = partitions[0].Length;
        if (world < 0 || world >= worlds)
        {
            throw new ArgumentOutOfRangeException(nameof(world));
        }

        var visited = new bool[worlds];
        var queue = new Queue<int>();
        visited[world] = true;
        queue.Enqueue(world);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            for (var target = 0; target < worlds; target++)
            {
                if (visited[target])
                {
                    continue;
                }

                foreach (var partition in partitions)
                {
                    if (partition[current] == partition[target])
                    {
                        visited[target] = true;
                        queue.Enqueue(target);
                        break;
                    }
                }
            }
        }

        return Enumerable.Range(0, worlds).Where(index => visited[index]).ToArray();
    }

    /// <summary>Checks whether an agent's posterior is constant on its information cell.</summary>
    /// <param name="posterior">The agent's posterior vector.</param>
    /// <param name="partition">The agent's cell ids.</param>
    /// <param name="world">The world to check.</param>
    /// <returns>True when every world in the same cell has the same posterior.</returns>
    public static bool PosteriorIsKnown(double[] posterior, int[] partition, int world)
    {
        ArgumentNullException.ThrowIfNull(posterior);
        ArgumentNullException.ThrowIfNull(partition);
        var cell = partition[world];
        for (var other = 0; other < posterior.Length; other++)
        {
            if (partition[other] == cell && Math.Abs(posterior[other] - posterior[world]) > 1e-12)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks whether all agents' posteriors are common knowledge at a world.</summary>
    /// <param name="posteriors">Posteriors indexed [agent][world].</param>
    /// <param name="partitions">One cell-id per world for each agent.</param>
    /// <param name="world">The world to check.</param>
    /// <returns>True when the posterior vector is constant on the common-knowledge component.</returns>
    public static bool PosteriorsAreCommonKnowledge(
        double[][] posteriors, IReadOnlyList<int[]> partitions, int world)
    {
        ArgumentNullException.ThrowIfNull(posteriors);
        ArgumentNullException.ThrowIfNull(partitions);
        var component = CommonKnowledgeComponent(partitions, world);
        var reference = Enumerable.Range(0, posteriors.Length).Select(agent => posteriors[agent][world]).ToArray();
        foreach (var other in component)
        {
            for (var agent = 0; agent < posteriors.Length; agent++)
            {
                if (Math.Abs(posteriors[agent][other] - reference[agent]) > 1e-12)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
