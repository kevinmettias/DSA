using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Grids;

/// <summary>
/// The edge topology witness for <see cref="WeightedGridNode"/>, reading each node's weighted edges from its edge list.
/// </summary>
public readonly struct WeightedGridTopology
    : IEdgeTopology<WeightedGridNode, ListEdges<WeightedGridNode, int>, int>
{
    public static ListEdges<WeightedGridNode, int> GetEdges(WeightedGridNode node) => new(node.Edges);
}
