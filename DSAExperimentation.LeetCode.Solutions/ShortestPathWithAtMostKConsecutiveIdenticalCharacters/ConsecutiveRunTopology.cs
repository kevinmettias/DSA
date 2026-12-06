using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.ShortestPathWithAtMostKConsecutiveIdenticalCharacters;

// The IEdgeTopology witness Algorithms.Graphs.ShortestPaths.ShortestPath.Dijkstra needs
// to run over ConsecutiveRunNode - the same one-line shape RecoveryTopology
// already uses for its own weighted, eagerly-wired nodes.
internal readonly struct ConsecutiveRunTopology
    : IEdgeTopology<ConsecutiveRunNode, ListEdges<ConsecutiveRunNode, long>, long>
{
    public static ListEdges<ConsecutiveRunNode, long> GetEdges(ConsecutiveRunNode node) => new(node.Edges);
}
