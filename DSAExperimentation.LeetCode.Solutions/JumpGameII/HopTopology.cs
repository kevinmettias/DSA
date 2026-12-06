using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.LeetCode.Solutions.JumpGameII;

internal readonly struct HopTopology : IGraphTopology<HopNode, ListChildren<HopNode>>
{
    public static ListChildren<HopNode> GetChildren(HopNode node) => new(node.Targets);
}
