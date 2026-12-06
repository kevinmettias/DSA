using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// The update tree's own facts at a size small enough to state by hand: the positions whose step
// passes the end are its roots, and a position's children are the positions whose step lands on it,
// in increasing order.
public sealed partial class FenwickUpdateTreeSuccessorsTests
{
    private const int Size = 10;

    [Fact]
    public void Roots_AreThePositionsWhoseStepPassesTheEnd()
    {
        var successors = new FenwickUpdateTreeSuccessors(Size);

        // 8 steps to 16 and 10 steps to 12; every other position's parent is at most 10.
        Assert.Equal([8, 10], successors.Roots);
    }

    [Fact]
    public void Successors_AreThePositionsWhoseStepReachesThePosition()
    {
        var successors = new FenwickUpdateTreeSuccessors(Size);

        Assert.Equal([4, 6, 7], ChildrenOf(successors, 8));
        Assert.Equal([9], ChildrenOf(successors, 10));
        Assert.Equal([2, 3], ChildrenOf(successors, 4));
        Assert.Equal([1], ChildrenOf(successors, 2));
        Assert.Equal([5], ChildrenOf(successors, 6));
    }

    private static int[] ChildrenOf(FenwickUpdateTreeSuccessors successors, int position)
    {
        var children = successors.Successors(position);
        var ids = new int[children.Count];

        for (var index = 0; index < children.Count; index++)
        {
            ids[index] = children.Get(index);
        }

        return ids;
    }
}
