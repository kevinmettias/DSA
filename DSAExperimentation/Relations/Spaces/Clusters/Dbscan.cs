namespace DSAExperimentation.Relations.Spaces.Clusters;

/// <summary>Density-based spatial clustering of applications with noise (DBSCAN).</summary>
public static class Dbscan
{
    /// <summary>Clusters points by density reachability, labelling noise -1.</summary>
    /// <param name="points">The points to cluster.</param>
    /// <param name="epsilon">The neighbourhood radius.</param>
    /// <param name="minimumPoints">The minimum neighbourhood size for a core point.</param>
    /// <returns>The cluster label of each point; -1 for noise.</returns>
    public static int[] Cluster(double[][] points, double epsilon, int minimumPoints)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(epsilon);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minimumPoints);

        var labels = Enumerable.Repeat(-1, points.Length).ToArray();
        var visited = new bool[points.Length];
        var cluster = 0;

        for (var index = 0; index < points.Length; index++)
        {
            if (visited[index])
            {
                continue;
            }

            visited[index] = true;
            var neighbors = Neighbors(points, index, epsilon);

            if (neighbors.Count < minimumPoints)
            {
                continue;
            }

            labels[index] = cluster;
            var queue = new Queue<int>(neighbors);
            var inQueue = new HashSet<int>(neighbors);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (!visited[current])
                {
                    visited[current] = true;
                    var currentNeighbors = Neighbors(points, current, epsilon);

                    if (currentNeighbors.Count >= minimumPoints)
                    {
                        foreach (var neighbor in currentNeighbors.Where(inQueue.Add))
                        {
                            queue.Enqueue(neighbor);
                        }
                    }
                }

                if (labels[current] == -1)
                {
                    labels[current] = cluster;
                }
            }

            cluster++;
        }

        return labels;
    }

    private static List<int> Neighbors(double[][] points, int index, double epsilon)
    {
        var neighbors = new List<int>();
        for (var other = 0; other < points.Length; other++)
        {
            var sum = 0.0;
            for (var dimension = 0; dimension < points[index].Length; dimension++)
            {
                var difference = points[index][dimension] - points[other][dimension];
                sum += difference * difference;
            }

            if (Math.Sqrt(sum) <= epsilon)
            {
                neighbors.Add(other);
            }
        }

        return neighbors;
    }
}
