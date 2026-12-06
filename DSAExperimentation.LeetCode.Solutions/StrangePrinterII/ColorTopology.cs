using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.LeetCode.Solutions.StrangePrinterII;

internal readonly struct ColorTopology : IGraphTopology<ColorNode, ListChildren<ColorNode>>
{
    public static ListChildren<ColorNode> GetChildren(ColorNode node) => new(node.MustPrintBefore);
}
