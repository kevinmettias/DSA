using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.MinimumCostToConvertStringII;

// The IEdgeTopology witness Algorithms.Graphs.ShortestPaths.AllPairsShortestPaths
// needs to run Floyd-Warshall over StringNode - the same one-line shape
// LetterTopology already uses for a different weighted node.
internal readonly struct StringTopology : IEdgeTopology<StringNode, ListEdges<StringNode, int>, int>
{
    public static ListEdges<StringNode, int> GetEdges(StringNode node) => new(node.Edges);
}
