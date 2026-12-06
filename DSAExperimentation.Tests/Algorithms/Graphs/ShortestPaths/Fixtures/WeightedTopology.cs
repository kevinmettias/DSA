using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

internal readonly struct WeightedTopology : IEdgeTopology<WeightedNode, ListEdges<WeightedNode, int>, int>
{
    public static ListEdges<WeightedNode, int> GetEdges(WeightedNode node) => new(node.Edges);
}
