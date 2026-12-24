using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// The path is checked for what makes it one: it starts and ends where it was asked to, follows edges, and is as short as
// the distances an all-pairs closure finds.
public sealed partial class BreadthFirstPathTests
{
    [Fact]
    public void Between_TakesTheShorterRoute() =>
        Assert.Equal([0, 3, 4], Between([[1, 3], [2], [4], [4], []], 0, 4));

    [Fact]
    public void Between_TwoShortestRoutes_TakesTheEarlierSuccessor() =>
        Assert.Equal([0, 2, 3], Between([[2, 1], [3], [3], []], 0, 3));

    [Fact]
    public void Between_TheSourceItself_IsTheSourceAlone() => Assert.Equal([1], Between([[1], [0]], 1, 1));

    [Fact]
    public void Between_AnUnreachableTarget_IsEmpty() => Assert.Empty(Between([[1], [0], [0]], 0, 2));

    [Fact]
    public void Between_RandomGraphs_FollowsEdgesAndIsAsShortAsTheClosureSays()
    {
        var random = new Random(2026);

        for (var round = 0; round < 300; round++)
        {
            var size = random.Next(1, 8);
            int[][] targets = [.. Enumerable.Range(0, size).Select(_ => Enumerable.Range(0, size).Where(_ => random.Next(4) == 0).ToArray())];
            var closure = Closure(targets);

            for (var source = 0; source < size; source++)
            {
                for (var target = 0; target < size; target++)
                {
                    var path = Between(targets, source, target);

                    if (closure[source, target] is not { } distance)
                    {
                        Assert.Empty(path);
                        continue;
                    }

                    Assert.Equal((source, target, distance), (path[0], path[^1], path.Count - 1));
                    Assert.All(path.Zip(path.Skip(1)), edge => Assert.Contains(edge.Second, targets[edge.First]));
                }
            }
        }
    }

    private static IReadOnlyList<int> Between(int[][] targets, int source, int target) =>
        BreadthFirstPath.Between<AdjacencyArraySuccessors, int, OffsetChildren>(new(targets), source, target);

    private static int?[,] Closure(int[][] targets)
    {
        var size = targets.Length;
        var distances = new int?[size, size];

        for (var from = 0; from < size; from++)
        {
            foreach (var to in targets[from])
            {
                distances[from, to] = 1;
            }

            distances[from, from] = 0;
        }

        for (var middle = 0; middle < size; middle++)
        {
            for (var from = 0; from < size; from++)
            {
                for (var to = 0; to < size; to++)
                {
                    var through = distances[from, middle] + distances[middle, to];

                    if (through is not null && (distances[from, to] is null || through < distances[from, to]))
                    {
                        distances[from, to] = through;
                    }
                }
            }
        }

        return distances;
    }
}
