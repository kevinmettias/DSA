using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.LeetCode.Solutions.LargestColorValueInADirectedGraph;

internal readonly struct ColorGraphTopology : IGraphTopology<ColorGraphNode, ListChildren<ColorGraphNode>>
{
    public static ListChildren<ColorGraphNode> GetChildren(ColorGraphNode node) => new(node.Successors);
}
