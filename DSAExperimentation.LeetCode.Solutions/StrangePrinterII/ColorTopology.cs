using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.LeetCode.Solutions.StrangePrinterII;

internal readonly struct ColorTopology : IGraphTopology<ColorNode, ListChildren<ColorNode>>
{
    public static ListChildren<ColorNode> GetChildren(ColorNode node) => new(node.MustPrintBefore);
}
