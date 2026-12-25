using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Relations.Graphs.Properties;

namespace DSAExperimentation.Tests.Relations.Graphs.Folding;

// The folds' reusable workspace (program S, S13). One FoldWorkspace serves a tree fold of every random
// tree, and one workspace with one stamped memo, cleared between folds, serves a DAG fold from every vertex
// of a random DAG - each result the allocating overload's, and the memo holding every reached vertex's
// own fold. Over successors that allocate nothing, folds on a warm workspace allocate nothing, where the
// allocating overloads allocate a result stack each. A fold whose algebra throws leaves entries on the
// workspace yet serves the next fold correctly, and Clear drops them; a null workspace is refused.
public sealed partial class FoldWorkspaceTests
{
    private const int Seed = 2026;
    private const int Trials = 100;
    private const int VertexCount = 40;
    private const int MostEdges = 90;
    private const int Runs = 50;
    private const int AllocationAllowanceBytes = 1024;
    private const int MeasuredBatches = 3;
    private const long Modulus = 1_000_000_007;

    [Fact]
    public void OneWorkspace_ServesATreeFoldOfEveryTree()
    {
        var random = new Random(Seed);
        var workspace = new FoldWorkspace<long>();

        for (var trial = 0; trial < Trials; trial++)
        {
            var tree = new ListTree(RandomTree(random));

            Assert.Equal(
                TreeFold.Fold<ListTree, int, ListChildren<int>, Signature, long>(tree, 0, default),
                TreeFold.Fold<ListTree, int, ListChildren<int>, Signature, long>(tree, 0, default, workspace));
        }
    }

    [Fact]
    public void OneWorkspaceAndMemo_ServeADagFoldFromEveryVertex_TheMemoHoldingEachSubfold()
    {
        var random = new Random(Seed + 1);
        var workspace = new FoldWorkspace<long>();
        var memo = new StampedDenseVertexMap<int, long, Identity>(new Identity(VertexCount));

        for (var trial = 0; trial < Trials / 10; trial++)
        {
            var dag = new ListDag(RandomDag(random));

            for (var root = 0; root < VertexCount; root++)
            {
                memo.Clear();

                var folded = DagFold.Fold<ListDag, int, ListChildren<int>, StampedDenseVertexMap<int, long, Identity>, Signature, long>(
                    dag, root, default, memo, workspace);

                Assert.Equal(DagFold.Fold<ListDag, int, ListChildren<int>, Signature, long>(dag, root, default), folded);
                Assert.True(memo.TryGetValue(root, out var rootHeld));
                Assert.Equal(folded, rootHeld);

                for (var vertex = 0; vertex < VertexCount; vertex++)
                {
                    if (memo.TryGetValue(vertex, out var held))
                    {
                        Assert.Equal(DagFold.Fold<ListDag, int, ListChildren<int>, Signature, long>(dag, vertex, default), held);
                    }
                }
            }
        }
    }

    [Fact]
    public void OnAWarmWorkspace_FoldsAllocateNothing_WhereTheAllocatingOverloadsAllocate()
    {
        var workspace = new FoldWorkspace<long>();
        var memo = new StampedDenseVertexMap<int, long, Identity>(new Identity(VertexCount));
        var tree = new ImplicitBinaryTree(VertexCount);
        var ladder = new Ladder(VertexCount);
        TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, Signature, long>(tree, 0, default, workspace);
        DagFold.Fold<Ladder, int, RangeChildren, StampedDenseVertexMap<int, long, Identity>, Signature, long>(ladder, 0, default, memo, workspace);

        // The least of three warmed batches: the best observed steady state, not a proof of none (ARCHITECTURE
        // 21.5). An allocation in every run fails it; one that recurs only now and then can hide in the least
        // batch. Batching absorbs one-off noise seen in the parallel suite, plausibly a tiered-JIT recompilation.
        var least = long.MaxValue;

        for (var batch = 0; batch < MeasuredBatches; batch++)
        {
            var warm = GC.GetAllocatedBytesForCurrentThread();

            for (var run = 0; run < Runs; run++)
            {
                TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, Signature, long>(tree, 0, default, workspace);
                memo.Clear();
                DagFold.Fold<Ladder, int, RangeChildren, StampedDenseVertexMap<int, long, Identity>, Signature, long>(ladder, 0, default, memo, workspace);
            }

            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - warm);
        }

        Assert.True(least < AllocationAllowanceBytes);

        var before = GC.GetAllocatedBytesForCurrentThread();

        for (var run = 0; run < Runs; run++)
        {
            TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, Signature, long>(tree, 0, default);
        }

        Assert.True(GC.GetAllocatedBytesForCurrentThread() - before >= AllocationAllowanceBytes);
    }

    [Fact]
    public void AWorkspaceAFoldThrewIn_ServesTheNextFold_BeforeAndAfterClear()
    {
        var tree = new ImplicitBinaryTree(VertexCount);
        var workspace = new FoldWorkspace<long>();
        var expected = TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, Signature, long>(tree, 0, default);

        Assert.Throws<InvalidOperationException>(() =>
            TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, FailingAt, long>(tree, 0, new FailingAt(VertexCount / 2), workspace));
        Assert.Equal(expected, TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, Signature, long>(tree, 0, default, workspace));

        Assert.Throws<InvalidOperationException>(() =>
            TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, FailingAt, long>(tree, 0, new FailingAt(VertexCount / 2), workspace));
        Assert.NotEqual(0, workspace.Stack.Top);
        workspace.Clear();
        Assert.Equal(0, workspace.Stack.Top);
        Assert.Equal(expected, TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, Signature, long>(tree, 0, default, workspace));
        Assert.Equal(0, workspace.Stack.Top);
    }

    [Fact]
    public void ANullWorkspace_IsRefused()
    {
        Assert.Throws<ArgumentNullException>(() =>
            TreeFold.Fold<ImplicitBinaryTree, int, RangeChildren, Signature, long>(new ImplicitBinaryTree(1), 0, default, null!));
        Assert.Throws<ArgumentNullException>(() =>
            DagFold.Fold<Ladder, int, RangeChildren, StampedDenseVertexMap<int, long, Identity>, Signature, long>(
                new Ladder(1), 0, default, new StampedDenseVertexMap<int, long, Identity>(new Identity(1)), null!));
    }

    // Vertex 0 the root; every later vertex hangs under a random earlier one.
    private static List<int>[] RandomTree(Random random)
    {
        var children = Enumerable.Range(0, VertexCount).Select(_ => new List<int>()).ToArray();

        for (var vertex = 1; vertex < VertexCount; vertex++)
        {
            children[random.Next(vertex)].Add(vertex);
        }

        return children;
    }

    // Edges to higher-numbered vertices only, repeats kept, so descendants are shared.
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

    private readonly struct ListTree(List<int>[] children) : ITreeSuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(children[vertex]);
    }

    private readonly struct ListDag(List<int>[] children) : IDagSuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(children[vertex]);
    }

    // Consecutive vertices as children, computed, so reading them allocates nothing.
    private readonly struct RangeChildren(int first, int count) : IChildren<int>
    {
        public int Count => count;

        public int Get(int index) => first + index;
    }

    // The complete binary tree over 0 to count - 1: vertex v's children are 2v + 1 and 2v + 2.
    private readonly struct ImplicitBinaryTree(int count) : ITreeSuccessors<int, RangeChildren>
    {
        public RangeChildren Successors(int vertex) =>
            new((2 * vertex) + 1, Math.Clamp(count - ((2 * vertex) + 1), 0, 2));
    }

    // Vertex v steps to v + 1 and v + 2 below count, so every vertex past the second is shared.
    private readonly struct Ladder(int count) : IDagSuccessors<int, RangeChildren>
    {
        public RangeChildren Successors(int vertex) => new(vertex + 1, Math.Clamp(count - vertex - 1, 0, 2));
    }

    // Each vertex its own index.
    private readonly struct Identity(int count) : IDenseVertices<int>
    {
        public int Count => count;

        public int VertexAt(int index) => index;

        public int IndexOf(int vertex) => vertex;
    }

    // A vertex's signature over its children's in order, so a misplaced child changes it.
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

    // Throws on reaching one vertex, after the fold has pushed results below it.
    private readonly struct FailingAt(int vertex) : IFoldAlgebra<int, long>
    {
        public long Empty => 0;

        public long Combine(int node, ReadOnlySpan<long> children)
        {
            if (node == vertex)
            {
                throw new InvalidOperationException();
            }

            return default(Signature).Combine(node, children);
        }
    }
}
