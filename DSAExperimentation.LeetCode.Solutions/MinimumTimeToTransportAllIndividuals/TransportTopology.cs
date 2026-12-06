using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.MinimumTimeToTransportAllIndividuals;

// The IEdgeTopology witness Algorithms.Graphs.ShortestPaths.ShortestPath.Dijkstra
// needs to run over TransportState - the same one-line shape
// DigitStepTopology already uses for DigitOperationsToMakeTwoIntegersEqual's
// own weighted node.
internal readonly struct TransportTopology
    : IEdgeTopology<TransportState, ListEdges<TransportState, double>, double>
{
    public static ListEdges<TransportState, double> GetEdges(TransportState node) => new(node.Edges);
}
