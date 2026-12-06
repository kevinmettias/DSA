using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.LeetCode.Solutions.SortItemsByGroupsRespectingDependencies;

internal readonly struct ItemTopology : IGraphTopology<ItemNode, ListChildren<ItemNode>>
{
    public static ListChildren<ItemNode> GetChildren(ItemNode node) => new(node.EnabledItems);
}
