namespace DSAExperimentation.Relations.Spaces.Clusters;

/// <summary>Single-linkage agglomerative clustering.</summary>
public static class HierarchicalClustering
{
    /// <summary>Clusters points by repeatedly merging the closest single-linkage pair.</summary>
    /// <param name="points">The points to cluster.</param>
    /// <param name="clusterCount">The final number of clusters.</param>
    /// <returns>The cluster index of each point.</returns>
    public static int[] SingleLinkage(double[][] points, int clusterCount)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(clusterCount);
        if (points.Length < clusterCount)
        {
            throw new ArgumentException("Need at least as many points as clusters.", nameof(points));
        }

        var clusters = points.Select((_, index) => new List<int> { index }).ToList();

        while (clusters.Count > clusterCount)
        {
            var bestFirst = 0;
            var bestSecond = 1;
            var bestDistance = double.PositiveInfinity;

            for (var first = 0; first < clusters.Count; first++)
            {
                for (var second = first + 1; second < clusters.Count; second++)
                {
                    var distance = clusters[first].Min(left => clusters[second].Min(right => Distance(points[left], points[right])));
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        bestFirst = first;
                        bestSecond = second;
                    }
                }
            }

            clusters[bestFirst].AddRange(clusters[bestSecond]);
            clusters.RemoveAt(bestSecond);
        }

        var labels = new int[points.Length];
        for (var cluster = 0; cluster < clusters.Count; cluster++)
        {
            foreach (var index in clusters[cluster])
            {
                labels[index] = cluster;
            }
        }

        return labels;
    }

    private static double Distance(double[] left, double[] right)
    {
        var sum = 0.0;
        for (var dimension = 0; dimension < left.Length; dimension++)
        {
            var difference = left[dimension] - right[dimension];
            sum += difference * difference;
        }

        return Math.Sqrt(sum);
    }
}
