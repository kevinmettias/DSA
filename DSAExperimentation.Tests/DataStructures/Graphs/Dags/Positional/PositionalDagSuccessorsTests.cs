using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Positional;

// The positional DAG's witness reads the graph's children in the injected order and holds the DAG tier's law, here
// over a diamond whose bottom vertex two paths share.
public sealed partial class PositionalDagSuccessorsTests
{
    private static readonly PositionalDag Diamond = new(new PositionalGraph(4, [(0, 1, 0), (0, 2, 1), (1, 3, 0), (2, 3, 0)]));

    [Fact]
    public void Successors_UnderTheNaturalOrder_FollowPositions()
    {
        var children = new PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>(Diamond).Successors(0);

        Assert.Equal([1, 2], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Successors_UnderTheReverseOrder_RunBackwards()
    {
        var children = new PositionalDagSuccessors<ReverseChildOrder<int, PositionalChildren>, ReversedChildren<int, PositionalChildren>>(Diamond).Successors(0);

        Assert.Equal([2, 1], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    public sealed class DiamondAsDag
        : DagSuccessorsContractTests<int, PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren>, PositionalChildren>
    {
        protected override PositionalDagSuccessors<NaturalChildOrder<int, PositionalChildren>, PositionalChildren> Successors => new(Diamond);

        protected override IReadOnlyList<int> Roots => [0];
    }
}
