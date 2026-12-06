using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// The query tree's own facts at a size small enough to state by hand: the positions whose step lands
// at 0 are its roots, and a position's children are the positions whose step lands on it, in
// increasing order. The 0 itself is never a vertex.
public sealed partial class FenwickQueryTreeSuccessorsTests
{
    private const int Size = 10;

    [Fact]
    public void Roots_AreThePositionsWhoseStepLandsAtZero()
    {
        var successors = new FenwickQueryTreeSuccessors(Size);

        Assert.Equal([1, 2, 4, 8], successors.Roots);
    }

    [Fact]
    public void Successors_AreThePositionsWhoseStepReachesThePosition()
    {
        var successors = new FenwickQueryTreeSuccessors(Size);

        Assert.Equal([5, 6], ChildrenOf(successors, 4));
        Assert.Equal([3], ChildrenOf(successors, 2));
        Assert.Equal([7], ChildrenOf(successors, 6));
        Assert.Equal([9, 10], ChildrenOf(successors, 8));
    }

    private static int[] ChildrenOf(FenwickQueryTreeSuccessors successors, int position)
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
