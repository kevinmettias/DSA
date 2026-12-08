using DSAExperimentation.Algorithms.Graphs.Dags.Folding;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Folding;

// The memoizing tiers' iterative evaluation (program S, S10). On random DAGs with shared descendants and
// repeated edges, DagFold.FoldIteratively gives what the recursive Fold gives, over hashed and dense memos,
// under a position-sensitive algebra and with the same number of Combine calls; a ladder of thirty rungs,
// whose path count is a Fibonacci number, is reached combining each rung once; without the memo it would
// take some 800,000 calls, so a lost memo fails fast here rather than hanging. On random graphs, cycles
// included, CheckedFold.TryFoldIteratively answers as TryFold does - the same verdict, the same Combine
// calls, a cycle ending both walks at the same vertex, and the same result when there is no cycle. A
// chain far deeper than the call stack allows is folded, and, closed into a cycle at its end, found
// cyclic.
public sealed partial class IterativeMemoizedFoldTests
{
    private const int Seed = 2026;
    private const int Graphs = 200;
    private const int VertexCount = 40;
    private const int MostEdges = 90;
    private const int Rungs = 30;
    private const int DeepChain = 200_000;
    private const long Modulus = 1_000_000_007;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void RandomDags_FoldIteratively_GivesTheRecursiveResultWithTheSameCalls()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < Graphs; graph++)
        {
            var dag = new Dag(RandomAdjacency(random, keeps: (from, to) => to > from));
            var (recursiveCalls, iterativeCalls, denseCalls) = (new CallCount(), new CallCount(), new CallCount());
            var root = random.Next(VertexCount);

            var recursive = DagFold.Fold<Dag, int, ListChildren<int>, Signature, long>(dag, root, new Signature(recursiveCalls));
            var iterative = DagFold.FoldIteratively<Dag, int, ListChildren<int>, Signature, long>(dag, root, new Signature(iterativeCalls));
            var dense = DagFold.FoldIteratively<Dag, ArrayVertices<int>, int, ListChildren<int>, Signature, long>(
                dag, Universe, root, new Signature(denseCalls));

            Assert.Equal(recursive, iterative);
            Assert.Equal(recursive, dense);
            Assert.Equal(recursiveCalls.Value, iterativeCalls.Value);
            Assert.Equal(recursiveCalls.Value, denseCalls.Value);
        }
    }

    [Fact]
    public void ALadder_FoldIteratively_CountsItsPathsCombiningEachRungOnce()
    {
        var calls = new CallCount();
        var (previous, current) = (0L, 1L);

        for (var rung = 1; rung < Rungs; rung++)
        {
            (previous, current) = (current, previous + current);
        }

        Assert.Equal(current, DagFold.FoldIteratively<Ladder, int, ListChildren<int>, PathCount, long>(default, 0, new PathCount(calls)));
        Assert.Equal(Rungs, calls.Value);
    }

    [Fact]
    public void RandomGraphs_TryFoldIteratively_AnswersAsTryFold()
    {
        var random = new Random(Seed + 1);

        for (var graph = 0; graph < Graphs; graph++)
        {
            var successors = new Graph(RandomAdjacency(random, keeps: (_, _) => true));
            var (recursiveCalls, iterativeCalls) = (new CallCount(), new CallCount());
            var root = random.Next(VertexCount);

            var acyclic = CheckedFold.TryFold<Graph, int, ListChildren<int>, Signature, long>(successors, root, new Signature(recursiveCalls), out var recursive);

            Assert.Equal(acyclic, CheckedFold.TryFoldIteratively<Graph, int, ListChildren<int>, Signature, long>(
                successors, root, new Signature(iterativeCalls), out var iterative));

            // Both stop at the same vertex when they meet a cycle, so the calls match either way.
            Assert.Equal(recursiveCalls.Value, iterativeCalls.Value);

            if (acyclic)
            {
                Assert.Equal(recursive, iterative);
            }
        }
    }

    [Fact]
    public void AChainDeeperThanTheCallStack_IsFolded_AndFoundCyclicWhenClosed()
    {
        Assert.Equal(DeepChain, DagFold.FoldIteratively<Chain, int, ListChildren<int>, Height, int>(new Chain(closed: false), 0, default));
        Assert.Equal(DeepChain, DagFold.FoldIteratively<Chain, ChainVertices, int, ListChildren<int>, Height, int>(
            new Chain(closed: false), default, 0, default));

        Assert.True(CheckedFold.TryFoldIteratively<Chain, int, ListChildren<int>, Height, int>(new Chain(closed: false), 0, default, out var height));
        Assert.Equal(DeepChain, height);
        Assert.False(CheckedFold.TryFoldIteratively<Chain, int, ListChildren<int>, Height, int>(new Chain(closed: true), 0, default, out _));
    }

    // Random edges the predicate keeps - to higher-numbered vertices only for a DAG, any for a graph; repeated
    // edges kept, so a vertex can be its parent's child twice.
    private static List<int>[] RandomAdjacency(Random random, Func<int, int, bool> keeps)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<int>()).ToArray();

        for (var edge = random.Next(MostEdges); edge > 0; edge--)
        {
            var from = random.Next(VertexCount);
            var to = random.Next(VertexCount);

            if (keeps(from, to))
            {
                adjacency[from].Add(to);
            }
        }

        return adjacency;
    }

    private readonly struct Dag(List<int>[] adjacency) : IDagSuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }

    private readonly struct Graph(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }

    private readonly struct Ladder : IDagSuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new([.. new[] { vertex + 1, vertex + 2 }.Where(next => next < Rungs)]);
    }

    // 0 -> 1 -> ... -> the last vertex, which, closed, points back to 0.
    private readonly struct Chain(bool closed) : IDagSuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex)
        {
            if (vertex + 1 < DeepChain)
            {
                return new([vertex + 1]);
            }

            return closed ? new([0]) : new([]);
        }
    }

    // The chain's universe, each vertex its own index: ArrayVertices scans linearly, which a chain this long
    // would make quadratic.
    private readonly struct ChainVertices : IDenseVertices<int>
    {
        public int Count => DeepChain;

        public int VertexAt(int index) => index;

        public int IndexOf(int vertex) => vertex;
    }

    private sealed class CallCount
    {
        public int Value { get; set; }
    }

    // A vertex's signature over its children's in order, so a reordered or misplaced child changes it.
    private readonly struct Signature(CallCount calls) : IFoldAlgebra<int, long>
    {
        public long Empty => 0;

        public long Combine(int node, ReadOnlySpan<long> children)
        {
            calls.Value++;
            var signature = node + 1L;

            for (var position = 0; position < children.Length; position++)
            {
                signature = ((signature * 31) + ((position + 1) * children[position])) % Modulus;
            }

            return signature;
        }
    }

    private readonly struct PathCount(CallCount calls) : IFoldAlgebra<int, long>
    {
        public long Empty => 0;

        public long Combine(int node, ReadOnlySpan<long> children)
        {
            calls.Value++;
            var total = children.IsEmpty ? 1L : 0L;

            foreach (var child in children)
            {
                total += child;
            }

            return total;
        }
    }

    private readonly struct Height : IFoldAlgebra<int, int>
    {
        public int Empty => 0;

        public int Combine(int node, ReadOnlySpan<int> children)
        {
            var tallest = 0;

            foreach (var child in children)
            {
                tallest = Math.Max(tallest, child);
            }

            return tallest + 1;
        }
    }
}
