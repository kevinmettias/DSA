using System.Collections.Immutable;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

internal static class TableWeightedGraphs
{
    // The same shape as WeightedGraphs.SampleGraph: 0-[1]->1, 0-[4]->2, 1-[2]->2, 1-[5]->3,
    // 2-[1]->3, so the value-vertex answers can be held to the reference-node ones.
    public static TableSuccessors Sample() => new(
    [
        [(1, new TableVertex(1)), (4, new TableVertex(2))],
        [(2, new TableVertex(2)), (5, new TableVertex(3))],
        [(1, new TableVertex(3))],
        [],
    ]);

    // 0-[1]->1, 1-[1]->2, 2-[-3]->1: the cycle B -> C -> B BellmanFordTests and AllPairsShortestPathsTests
    // use, over value vertices.
    public static TableSuccessors NegativeCycle() => new(
    [
        [(1, new TableVertex(1))],
        [(1, new TableVertex(2))],
        [(-3, new TableVertex(1))],
    ]);

    public static TableVertex[] Vertices() => [new(0), new(1), new(2), new(3)];
}
