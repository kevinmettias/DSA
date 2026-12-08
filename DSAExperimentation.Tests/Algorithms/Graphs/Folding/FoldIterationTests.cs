using DSAExperimentation.Algorithms.Graphs.Dags.Folding;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags;
using DSAExperimentation.DataStructures.Graphs.Properties;

using Memo = DSAExperimentation.Algorithms.Graphs.Folding.MemoizedFold<
    int, long, DSAExperimentation.DataStructures.Graphs.Properties.HashVertexMap<int, long>>;
using ReversedCursor = DSAExperimentation.Algorithms.Graphs.Folding.OrderedFrameCursor<
    int, DSAExperimentation.Tests.Algorithms.Graphs.Folding.FoldIterationTests.Dag,
    DSAExperimentation.DataStructures.Graphs.ListChildren<int>,
    DSAExperimentation.Tests.Algorithms.Graphs.Folding.FoldIterationTests.Reversed,
    DSAExperimentation.Tests.Algorithms.Graphs.Folding.FoldIterationTests.ReversedChildren>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Folding;

// FoldIteration.Visit held directly (program S, S14): over the ordered cursor it folds children in the child
// order's order, not the topology's - under a reversing order it gives what the recursive DagFold gives under
// the same order, on random DAGs where the natural order gives something else. The fixtures here, a DAG and
// the reversing order, serve OrderedFrameCursorTests too.
public sealed partial class FoldIterationTests
{
    private const int Seed = 2026;
    private const int Graphs = 100;
    private const int VertexCount = 30;
    private const int MostEdges = 80;
    private const long Modulus = 1_000_000_007;

    [Fact]
    public void Visit_OverTheOrderedCursor_FoldsChildrenInTheOrdersOrder()
    {
        var random = new Random(Seed);
        var differedFromNatural = false;

        for (var graph = 0; graph < Graphs; graph++)
        {
            var dag = new Dag(RandomDag(random));
            var root = random.Next(VertexCount);
            var expected = DagFold.Fold<Dag, int, ListChildren<int>, Reversed, ReversedChildren, Signature, long>(dag, root, default);
            var visited = FoldIteration.Visit<int, Dag, ListChildren<int>, ReversedCursor, Memo, Signature, long>(
                root, dag, new Memo(new HashVertexMap<int, long>()), default, new FoldStack<long>());

            Assert.Equal(expected, visited);
            differedFromNatural |= visited != DagFold.Fold<Dag, int, ListChildren<int>, Signature, long>(dag, root, default);
        }

        Assert.True(differedFromNatural);
    }

    // Edges to higher-numbered vertices only, so the graph is a DAG with shared descendants.
    private static List<int>[] RandomDag(Random random)
    {
        var children = Enumerable.Range(0, VertexCount).Select(_ => new List<int>()).ToArray();

        for (var edge = random.Next(MostEdges); edge > 0; edge--)
        {
            var (from, to) = (random.Next(VertexCount), random.Next(VertexCount));

            if (to > from)
            {
                children[from].Add(to);
            }
        }

        return children;
    }

    internal readonly struct Dag(List<int>[] children) : IDagSuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(children[vertex]);
    }

    // The children in the opposite of the topology's order.
    internal readonly struct ReversedChildren(ListChildren<int> children) : IChildren<int>
    {
        public int Count => children.Count;

        public int Get(int index) => children.Get(children.Count - 1 - index);
    }

    internal readonly struct Reversed : IChildOrder<int, ListChildren<int>, ReversedChildren>
    {
        public static ReversedChildren Apply(ListChildren<int> children) => new(children);
    }

    // A vertex's signature over its children's in order, so the order they are folded in changes it.
    private readonly struct Signature : IFoldAlgebra<int, long>
    {
        public long Empty => 0;

        public long Combine(int node, ReadOnlySpan<long> children)
        {
            var signature = node + 1L;

            for (var position = 0; position < children.Length; position++)
            {
                signature = ((signature * 31) + ((position + 1) * children[position])) % Modulus;
            }

            return signature;
        }
    }
}
