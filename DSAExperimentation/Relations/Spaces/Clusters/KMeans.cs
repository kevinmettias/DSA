namespace DSAExperimentation.Relations.Spaces.Clusters;

/// <summary>The result of a k-means clustering.</summary>
/// <param name="Assignments">The cluster index of each point.</param>
/// <param name="Centroids">The final centroid of each cluster.</param>
public sealed record KMeansResult(int[] Assignments, double[][] Centroids);

/// <summary>Lloyd's k-means clustering.</summary>
public static class KMeans
{
    /// <summary>Clusters points by Lloyd's fixed-point iteration.</summary>
    /// <param name="points">The points to cluster.</param>
    /// <param name="clusterCount">The number of clusters.</param>
    /// <param name="maxIterations">The maximum iteration count.</param>
    /// <returns>The assignments and centroids.</returns>
    public static KMeansResult Cluster(double[][] points, int clusterCount, int maxIterations = 100)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(clusterCount);
        if (points.Length < clusterCount)
        {
            throw new ArgumentException("Need at least as many points as clusters.", nameof(points));
        }

        var centroids = points.Take(clusterCount).Select(point => (double[])point.Clone()).ToArray();
        var assignments = new int[points.Length];
        Array.Fill(assignments, -1);

        for (var iteration = 0; iteration < maxIterations; iteration++)
        {
            var changed = false;
            for (var index = 0; index < points.Length; index++)
            {
                var nearest = Nearest(points[index], centroids);
                if (assignments[index] != nearest)
                {
                    assignments[index] = nearest;
                    changed = true;
                }
            }

            if (!changed && iteration > 0)
            {
                break;
            }

            var sums = new double[clusterCount][];
            var counts = new int[clusterCount];
            for (var cluster = 0; cluster < clusterCount; cluster++)
            {
                sums[cluster] = new double[points[0].Length];
            }

            for (var index = 0; index < points.Length; index++)
            {
                var cluster = assignments[index];
                counts[cluster]++;
                for (var dimension = 0; dimension < points[index].Length; dimension++)
                {
                    sums[cluster][dimension] += points[index][dimension];
                }
            }

            for (var cluster = 0; cluster < clusterCount; cluster++)
            {
                if (counts[cluster] == 0)
                {
                    continue;
                }

                for (var dimension = 0; dimension < points[0].Length; dimension++)
                {
                    centroids[cluster][dimension] = sums[cluster][dimension] / counts[cluster];
                }
            }
        }

        return new KMeansResult(assignments, centroids);
    }

    private static int Nearest(double[] point, double[][] centroids)
    {
        var best = 0;
        var bestDistance = double.PositiveInfinity;

        for (var cluster = 0; cluster < centroids.Length; cluster++)
        {
            var distance = SquaredDistance(point, centroids[cluster]);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = cluster;
            }
        }

        return best;
    }

    private static double SquaredDistance(double[] left, double[] right)
    {
        var sum = 0.0;
        for (var dimension = 0; dimension < left.Length; dimension++)
        {
            var difference = left[dimension] - right[dimension];
            sum += difference * difference;
        }

        return sum;
    }
}
