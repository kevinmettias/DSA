using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Positional;

// A positional DAG is a positional graph proved acyclic when it is made: a cycle, a self-loop among them, is
// refused, a shared descendant is not - that is a DAG's difference from a tree - and the graph is kept as given.
public sealed partial class PositionalDagTests
{
    [Fact]
    public void PositionalDag_ACycle_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new PositionalDag(new PositionalGraph(3, [(0, 1, 0), (1, 2, 0), (2, 1, 0)])));

    [Fact]
    public void PositionalDag_ASelfLoop_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new PositionalDag(new PositionalGraph(1, [(0, 0, 0)])));

    [Fact]
    public void PositionalDag_ASharedDescendant_IsKept()
    {
        var diamond = new PositionalGraph(4, [(0, 1, 0), (0, 2, 1), (1, 3, 0), (2, 3, 0)]);

        Assert.Same(diamond, new PositionalDag(diamond).Graph);
    }
}
