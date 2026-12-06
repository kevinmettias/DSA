using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Algorithms.Graphs.Dags.Folding;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Metrics;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using Dedicated = DSAExperimentation.DataStructures.Graphs.Contracts.Topologies.SlotTreeSuccessors<
    DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.BinaryTreeNode<int>,
    DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.BinaryTreeSlots<int>,
    DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.BinaryTreeSlotsSource<int>>;
using DedicatedChildren = DSAExperimentation.DataStructures.Graphs.Contracts.Topologies.ChildSlotsChildren<
    DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.BinaryTreeNode<int>,
    DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.BinaryTreeSlots<int>>;
using FormChildren = DSAExperimentation.DataStructures.Graphs.Contracts.Topologies.ChildSlotsChildren<
    int, DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.BinaryTreeFormSlots<int>>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Phase 3's controlled substitution (§21.2, §21.6, P3.3-W1a): one binary tree, read once into a
// BinaryTreeForm, derived four ways - the form as a general graph, as a DAG and as an n-ary tree
// through P3.1-W2's three witnesses, and the dedicated BinaryTreeNode tree the form builds - and run
// under every algorithm tier each derivation declares, one arm per compatible cell of ARCHITECTURE
// §13.7's matrix. Within a tier the algorithm, its algebra and the answer are held constant and only
// the representation changes; every arm answers the tree's height in vertices and its size, the
// TreeMetrics convention, so the arms are held to one value. The form and the dedicated tree are built
// in the setup, outside the timed region.
//
// The graph tier is a depth-first reduce whose guard the representation picks: the forms carry
// BinaryTreeFormVertices, so P2.3's dense guard over an array; the dedicated tree has no dense
// universe, so P2.2's tracked guard over a hash set. The DAG tier is DagFold with TreeMetrics' own
// height-and-size algebra, the tree tier TreeMetrics itself, the binary tier Reduce.Binary's in-order.
// The dedicated tree's tree-tier arm is the baseline. The phase-3 measurement judges the rows; no
// cost is claimed here.
public class BinaryTreeRepresentationBenchmarks
{
    private BinaryTreeForm<int> _form = null!;

    private BinaryTreeNode<int> _dedicated = null!;

    [Params(BinaryTreeShape.Balanced, BinaryTreeShape.Skewed)]
    public BinaryTreeShape Shape { get; set; }

    // The skewed tree is as deep as it is large, and the recursive folds and the in-order walk take one
    // frame per level - larger frames than SkewedFoldTierBenchmarks' static topology, since the slot views
    // ride in each one: 3,000 levels overflowed a test thread in DagFold, so the deepest size here is a
    // third of that.
    [Params(500, 1_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _form = BinaryTreeRepresentationForms.Build(Shape, NodeCount);
        _dedicated = _form.ToBinaryTreeNode();
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) GraphTierOverGraphForm() =>
        Reduce.Graph<
            BinaryTreeFormSuccessors<int>, BinaryTreeFormVertices<int>, int, FormChildren,
            DepthFirstReduceOrder<int>, HeightAndSizeReduceAlgebra<int>, (int Height, int Size)>(
            new BinaryTreeFormSuccessors<int>(_form), new BinaryTreeFormVertices<int>(_form), _form.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) GraphTierOverDagForm() =>
        Reduce.Graph<
            BinaryTreeFormDagSuccessors<int>, BinaryTreeFormVertices<int>, int, FormChildren,
            DepthFirstReduceOrder<int>, HeightAndSizeReduceAlgebra<int>, (int Height, int Size)>(
            new BinaryTreeFormDagSuccessors<int>(_form), new BinaryTreeFormVertices<int>(_form), _form.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) GraphTierOverTreeForm() =>
        Reduce.Graph<
            BinaryTreeFormTreeSuccessors<int>, BinaryTreeFormVertices<int>, int, FormChildren,
            DepthFirstReduceOrder<int>, HeightAndSizeReduceAlgebra<int>, (int Height, int Size)>(
            new BinaryTreeFormTreeSuccessors<int>(_form), new BinaryTreeFormVertices<int>(_form), _form.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) GraphTierOverDedicatedTree() =>
        Reduce.Graph<
            Dedicated, BinaryTreeNode<int>, DedicatedChildren,
            DepthFirstReduceOrder<BinaryTreeNode<int>>, HeightAndSizeReduceAlgebra<BinaryTreeNode<int>>, (int Height, int Size),
            HashVertexSet<BinaryTreeNode<int>>>(
            default, _dedicated, HeightAndSizeReduceAlgebra<BinaryTreeNode<int>>.Seed, new HashVertexSet<BinaryTreeNode<int>>());

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) DagTierOverDagForm() =>
        DagFold.Fold<BinaryTreeFormDagSuccessors<int>, int, FormChildren, ZipFoldAlgebra<int, int, int, HeightAlgebra<int>, SizeAlgebra<int>>, (int Height, int Size)>(
            new BinaryTreeFormDagSuccessors<int>(_form), _form.Root, default);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) DagTierOverTreeForm() =>
        DagFold.Fold<BinaryTreeFormTreeSuccessors<int>, int, FormChildren, ZipFoldAlgebra<int, int, int, HeightAlgebra<int>, SizeAlgebra<int>>, (int Height, int Size)>(
            new BinaryTreeFormTreeSuccessors<int>(_form), _form.Root, default);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) DagTierOverDedicatedTree() =>
        DagFold.Fold<Dedicated, BinaryTreeNode<int>, DedicatedChildren, ZipFoldAlgebra<BinaryTreeNode<int>, int, int, HeightAlgebra<BinaryTreeNode<int>>, SizeAlgebra<BinaryTreeNode<int>>>, (int Height, int Size)>(
            default, _dedicated, default);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) TreeTierOverTreeForm() =>
        TreeMetrics.HeightAndSize<BinaryTreeFormTreeSuccessors<int>, int, FormChildren>(
            new BinaryTreeFormTreeSuccessors<int>(_form), _form.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public (int Height, int Size) TreeTierOverDedicatedTree() =>
        TreeMetrics.HeightAndSize<Dedicated, BinaryTreeNode<int>, DedicatedChildren>(default, _dedicated);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) BinaryTierOverFormSlots() =>
        Reduce.Binary<
            BinaryTreeFormSlotsSource, int, BinaryTreeFormSlots<int>, InOrderSlotReduceOrder<int, BinaryTreeFormSlots<int>>,
            HeightAndSizeReduceAlgebra<int>, (int Height, int Size)>(new BinaryTreeFormSlotsSource(_form), _form.Root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public (int Height, int Size) BinaryTierOverDedicatedSlots() =>
        Reduce.Binary<
            BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>,
            InOrderSlotReduceOrder<BinaryTreeNode<int>, BinaryTreeSlots<int>>,
            HeightAndSizeReduceAlgebra<BinaryTreeNode<int>>, (int Height, int Size)>(default, _dedicated);
}
