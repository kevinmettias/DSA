using ReversedCursor = DSAExperimentation.Algorithms.Graphs.Folding.OrderedFrameCursor<
    int, DSAExperimentation.Tests.Algorithms.Graphs.Folding.FoldIterationTests.Dag,
    DSAExperimentation.DataStructures.Graphs.ListChildren<int>,
    DSAExperimentation.Tests.Algorithms.Graphs.Folding.FoldIterationTests.Reversed,
    DSAExperimentation.Tests.Algorithms.Graphs.Folding.FoldIterationTests.ReversedChildren>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Folding;

// The ordered cursor (program S, S14): it opens on a vertex's children in the child order's order - here
// FoldIterationTests' reversing order - gives them one by one, and reports none after the last.
public sealed partial class OrderedFrameCursorTests
{
    [Fact]
    public void Open_StandsBeforeTheFirstChildInTheOrdersOrder()
    {
        var dag = new FoldIterationTests.Dag([[3, 1, 2], [], [], []]);
        var cursor = ReversedCursor.Open(dag, 0);

        Assert.True(cursor.TryNext(dag, 0, out var first));
        Assert.Equal(2, first);
    }

    [Fact]
    public void TryNext_GivesEachChildInTurn_ThenNone()
    {
        var dag = new FoldIterationTests.Dag([[3, 1, 2], [], [], []]);
        var cursor = ReversedCursor.Open(dag, 0);
        var children = new List<int>();

        while (cursor.TryNext(dag, 0, out var child))
        {
            children.Add(child);
        }

        Assert.Equal([2, 1, 3], children);
        Assert.False(cursor.TryNext(dag, 0, out _));
    }
}
