using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.ShortestDistanceToTargetStringInACircularArray;

// Bare IGraphTopology, not IDagTopology: the circle is one big cycle, so nothing
// here may promise an engine that there are none.
internal readonly struct CircularArrayTopology : IGraphTopology<CircularArrayNode, ListChildren<CircularArrayNode>>
{
    public static ListChildren<CircularArrayNode> GetChildren(CircularArrayNode node) => new(node.Neighbors);
}
