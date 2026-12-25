using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths.Fixtures;

internal readonly struct WeightedTopology : IEdgeTopology<WeightedNode, ListEdges<WeightedNode, int>, int>
{
    public static ListEdges<WeightedNode, int> GetEdges(WeightedNode node) => new(node.Edges);
}
