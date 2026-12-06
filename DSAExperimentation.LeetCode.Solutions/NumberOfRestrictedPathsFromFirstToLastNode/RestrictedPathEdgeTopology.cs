using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.NumberOfRestrictedPathsFromFirstToLastNode;

// The IEdgeTopology witness Algorithms.Graphs.ShortestPaths.ShortestPath.Dijkstra needs to
// run over RestrictedPathNode's weighted adjacency, so RestrictedPathGraph can label
// every node with its distance to the last one.
internal readonly struct RestrictedPathEdgeTopology
    : IEdgeTopology<RestrictedPathNode, ListEdges<RestrictedPathNode, int>, int>
{
    public static ListEdges<RestrictedPathNode, int> GetEdges(RestrictedPathNode node) => new(node.Edges);
}
