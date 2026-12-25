using DSAExperimentation.Relations.Graphs.Reachability;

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
        var cluster = 0;

        for (var index = 0; index < points.Length; index++)
        {
            if (labels[index] != -1 || !IsCore(Neighbors(points, index, epsilon)))
            {
                continue;
            }

            // A cluster goes on from its core points alone. A point at its edge stays with the cluster that came first.
            foreach (var member in ReachableVertices<int>.From([index], NextFrom).InOrder.Where(member => labels[member] == -1))
            {
                labels[member] = cluster;
            }

            cluster++;
        }

        return labels;

        bool IsCore(List<int> neighbours) => neighbours.Count >= minimumPoints;

        IEnumerable<int> NextFrom(int point) => Neighbors(points, point, epsilon) is var neighbours && IsCore(neighbours) ? neighbours : [];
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
