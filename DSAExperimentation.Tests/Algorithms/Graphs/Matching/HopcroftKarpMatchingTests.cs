using DSAExperimentation.Algorithms.Graphs.Matching;
using DSAExperimentation.DataStructures.Capabilities.Matching;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Matching;

// Both bipartite searches against the largest matching found by trying every one, and on the graph that makes them follow
// a path through all its vertices.
public sealed class HopcroftKarpMatchingTests
{
    public static TheoryData<string> Searches => ["Kuhn", "Hopcroft and Karp"];

    [Theory]
    [MemberData(nameof(Searches))]
    public void MaximumMatching_OnRandomGraphs_IsAsLargeAsAny(string search)
    {
        var random = new Random(20261224);

        for (var graph = 0; graph < 400; graph++)
        {
            var (leftCount, rightCount) = (random.Next(1, 8), random.Next(1, 8));
            var edges = Enumerable.Range(0, random.Next(0, 20))
                .Select(_ => (random.Next(leftCount), random.Next(rightCount)))
                .ToArray();

            var matched = SearchNamed(search).MaximumMatching(leftCount, rightCount, edges);

            Assert.All(
                Enumerable.Range(0, leftCount).Where(left => matched[left] >= 0),
                left => Assert.Contains((left, matched[left]), edges));
            Assert.Distinct(matched.Where(right => right >= 0));
            Assert.Equal(LargestSize(0, 0), matched.Count(right => right >= 0));

            int LargestSize(int left, int taken) => left == leftCount
                ? 0
                : edges.Where(edge => edge.Item1 == left && (taken >> edge.Item2 & 1) == 0)
                    .Select(edge => 1 + LargestSize(left + 1, taken | 1 << edge.Item2))
                    .Append(LargestSize(left + 1, taken))
                    .Max();
        }
    }

    // Left i has the right vertices i and i + 1, and takes i. The last left vertex has only 0, so every other one must move on.
    [Theory]
    [MemberData(nameof(Searches))]
    public void MaximumMatching_AlongAPathThroughEveryVertex_MovesEveryOne(string search)
    {
        const int Last = 20_000;
        var edges = Enumerable.Range(0, Last).SelectMany(left => new[] { (left, left), (left, left + 1) }).Append((Last, 0)).ToArray();

        var matched = SearchNamed(search).MaximumMatching(Last + 1, Last + 1, edges);

        Assert.Equal([.. Enumerable.Range(1, Last), 0], matched);
    }

    private static IMatching SearchNamed(string name) => name == "Kuhn" ? new KuhnMatching() : new HopcroftKarpMatching();
}
