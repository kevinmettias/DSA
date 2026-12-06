using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// The shared scan both Fenwick witnesses read, held directly: each factory builds the forest its step
// names, and a position's view lists the positions whose step lands on it.
public sealed partial class FenwickForestLayoutTests
{
    private const int Size = 10;

    [Fact]
    public void Successors_ListThePositionsWhoseStepReachesThePosition()
    {
        Assert.Equal([4, 6, 7], ChildrenOf(FenwickForestLayout.UpdateTree(Size), 8));
        Assert.Equal([5, 6], ChildrenOf(FenwickForestLayout.QueryTree(Size), 4));
    }

    [Fact]
    public void UpdateTree_IsTheForestWhoseRootsStepPastTheEnd()
    {
        var layout = FenwickForestLayout.UpdateTree(Size);

        Assert.Equal([8, 10], layout.Roots);
    }

    [Fact]
    public void QueryTree_IsTheForestWhoseRootsStepToZero()
    {
        var layout = FenwickForestLayout.QueryTree(Size);

        Assert.Equal([1, 2, 4, 8], layout.Roots);
    }

    private static int[] ChildrenOf(FenwickForestLayout layout, int position)
    {
        var children = layout.Successors(position);
        var ids = new int[children.Count];

        for (var index = 0; index < children.Count; index++)
        {
            ids[index] = children.Get(index);
        }

        return ids;
    }
}
