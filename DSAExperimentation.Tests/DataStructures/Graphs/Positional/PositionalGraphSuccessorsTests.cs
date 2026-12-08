using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Positional;

// The positional graph's order is open: the natural order follows positions, the reverse runs backwards, over a
// vertex with three children - the arity open too.
public sealed partial class PositionalGraphSuccessorsTests
{
    private static readonly PositionalGraph Graph = new(4, [(0, 1, 0), (0, 2, 1), (0, 3, 2)]);

    [Fact]
    public void Successors_UnderTheNaturalOrder_FollowPositions()
    {
        var children = new PositionalGraphSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>(Graph).Successors(0);

        Assert.Equal([1, 2, 3], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Successors_UnderTheReverseOrder_RunBackwards()
    {
        var children = new PositionalGraphSuccessors<ReverseChildOrder<int, PositionalChildren>, ReversedChildren<int, PositionalChildren>>(Graph).Successors(0);

        Assert.Equal([3, 2, 1], Enumerable.Range(0, children.Count).Select(children.Get));
    }
}
