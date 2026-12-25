using DSAExperimentation.Relations.Spaces.Clusters;

namespace DSAExperimentation.Tests.Relations.Spaces.Clusters;

// Held to the definition: core points within reach of each other share a cluster, a point near a core point belongs to one of
// the clusters it is near, and every other point is noise.
public sealed class DbscanTests
{
    private const int Seed = 20261225;
    private const int Trials = 400;
    private const int Count = 14;
    private const int MinimumPoints = 4;
    private const int Noise = -1;

    [Fact]
    public void Cluster_RandomPoints_IsWhatTheDefinitionSays()
    {
        var random = new Random(Seed);
        var (edgePoints, noise) = (0, 0);

        for (var trial = 0; trial < Trials; trial++)
        {
            double[][] points = [.. Enumerable.Range(0, Count).Select(_ => new double[] { random.Next(8), random.Next(5) })];
            var labels = Dbscan.Cluster(points, epsilon: 1, MinimumPoints);
            int[][] near = [.. points.Select(one => Enumerable.Range(0, Count).Where(other => IsNear(one, points[other])).ToArray())];
            int[] cores = [.. Enumerable.Range(0, Count).Where(point => near[point].Length >= MinimumPoints)];
            var clusterOf = SpreadLeast(cores, near);

            Assert.Equal(cores.Select(core => clusterOf[core]).Distinct().Count(), labels.Where(label => label != Noise).Distinct().Count());
            Assert.All(cores, one => Assert.All(cores, other => Assert.Equal(clusterOf[one] == clusterOf[other], labels[one] == labels[other])));

            foreach (var point in Enumerable.Range(0, Count).Except(cores))
            {
                int[] allowed = [.. near[point].Intersect(cores).Select(core => labels[core])];
                Assert.Contains(labels[point], allowed.DefaultIfEmpty(Noise));
                (edgePoints, noise) = allowed.Length > 0 ? (edgePoints + 1, noise) : (edgePoints, noise + 1);
            }
        }

        Assert.InRange(edgePoints, Trials, Trials * Count);
        Assert.InRange(noise, Trials, Trials * Count);
    }

    private static bool IsNear(double[] one, double[] other) =>
        Math.Pow(one[0] - other[0], 2) + Math.Pow(one[1] - other[1], 2) <= 1;

    // Names each core point after the least one it is joined to.
    private static Dictionary<int, int> SpreadLeast(int[] cores, int[][] near)
    {
        var least = cores.ToDictionary(core => core);

        for (var round = 0; round < cores.Length; round++)
        {
            foreach (var core in cores)
            {
                least[core] = near[core].Intersect(cores).Min(other => least[other]);
            }
        }

        return least;
    }
}
