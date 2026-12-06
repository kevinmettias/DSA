using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

public sealed partial class ReversedSuccessorsTests
{
    // A -> [B, C], B -> D, C -> D: D's predecessors are B and C, and A stands behind B and C.
    [Fact]
    public void Predecessors_HoldsExactlyTheVerticesWhoseSuccessorsIncludeTheVertex()
    {
        var (a, b, c, d) = Diamond();
        var vertices = new ArrayVertices<TestNode>([a, b, c, d]);
        var reverse = Reverse(vertices);

        foreach (var vertex in new[] { a, b, c, d })
        {
            var expected = new[] { a, b, c, d }
                .Where(source => ForwardNames(source).Contains(vertex.Name))
                .Select(source => source.Name)
                .Order()
                .ToArray();

            Assert.Equal(expected, PredecessorNames(reverse, vertex));
        }
    }

    [Fact]
    public void Predecessors_ReversingTheReverse_RestoresTheForwardRelation()
    {
        var (a, b, c, d) = Diamond();
        var vertices = new ArrayVertices<TestNode>([a, b, c, d]);
        var reverse = Reverse(vertices);
        var twice = ReverseOfReverse(reverse, vertices);

        foreach (var vertex in new[] { a, b, c, d })
        {
            Assert.Equal(ForwardNames(vertex), PredecessorNames(twice, vertex));
        }
    }

    [Fact]
    public void Predecessors_ALeaf_HasTheVerticesThatReachIt()
    {
        var (a, b, c, d) = Diamond();

        Assert.Equal(["B", "C"], PredecessorNames(Reverse(new ArrayVertices<TestNode>([a, b, c, d])), d));
    }

    private static ReversedSuccessors<TestNode, StaticGraphSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>, ArrayVertices<TestNode>> Reverse(
        ArrayVertices<TestNode> vertices)
        => new(default, vertices);

    private static ReversedSuccessors<TestNode, PredecessorsAsSuccessors<TestNode, TReverse, ListChildren<TestNode>>, ListChildren<TestNode>, ArrayVertices<TestNode>> ReverseOfReverse<TReverse>(
        TReverse reverse, ArrayVertices<TestNode> vertices)
        where TReverse : struct, IPredecessors<TestNode, ListChildren<TestNode>>
        => new(new PredecessorsAsSuccessors<TestNode, TReverse, ListChildren<TestNode>>(reverse), vertices);

    private static string[] ForwardNames(TestNode node) =>
        Names(TestTopology.GetChildren(node));

    private static string[] Names(ListChildren<TestNode> children) =>
        Enumerable.Range(0, children.Count).Select(index => children.Get(index).Name).Order().ToArray();

    private static string[] PredecessorNames<TReverse>(TReverse reverse, TestNode vertex)
        where TReverse : struct, IPredecessors<TestNode, ListChildren<TestNode>>
    {
        var parents = reverse.Predecessors(vertex);

        return Enumerable.Range(0, parents.Count).Select(index => parents.Get(index).Name).Order().ToArray();
    }

    private static (TestNode A, TestNode B, TestNode C, TestNode D) Diamond()
    {
        var d = new TestNode("D");
        var b = new TestNode("B") { Children = { d } };
        var c = new TestNode("C") { Children = { d } };
        var a = new TestNode("A") { Children = { b, c } };

        return (a, b, c, d);
    }

    // A test-only bridge so the reverse can be reversed again: the item's law is about the set of
    // edges, and a second reversal needs the first one read as a forward relation.
    private readonly struct PredecessorsAsSuccessors<TVertex, TPredecessors, TParents>(TPredecessors predecessors)
        : ISuccessors<TVertex, TParents>
        where TVertex : notnull
        where TParents : struct, IChildren<TVertex>
        where TPredecessors : struct, IPredecessors<TVertex, TParents>
    {
        public TParents Successors(TVertex vertex) => predecessors.Predecessors(vertex);
    }
}
