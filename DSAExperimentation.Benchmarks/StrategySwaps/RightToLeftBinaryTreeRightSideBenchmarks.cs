using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The right-to-left binary tree experiment's first reading (program S; ARCHITECTURE 21.10): the right side view,
// which reads each vertex's children view, over one tree held by every arm of IRightToLeftBinaryTree - the
// positional graph and the positional DAG configured as one, the binary bounded tree with its order bound, the
// slot-tree configuration over the arena form and over linked nodes, and the dedicated tree - and, as the baseline,
// the problem-minimal walk over two arrays. The consumer and its walk are held constant; only the representation
// and the machinery around it change: the positional arms reverse a compressed edge run, the bounded arm reverses
// two positions, the dedicated arm reads two fields. Every structure is built in the setup, outside the timed region;
// construction is RightToLeftBinaryTreeConstructionBenchmarks'. The slot-tree arms read through the
// binary-tree-general configuration over the arena form and over linked nodes; the linked arm's row includes
// reading its answer's nodes back as labels.
// Its arms are generated from RightToLeftBinaryTreeReadingsConfigurations (phase 5): one per configuration declared
// benchmarked, each prepared by PrepareDeclaredConfigurations and read from its field by the arm, the declared
// baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(RightToLeftBinaryTreeReadingsConfigurations))]
public partial class RightToLeftBinaryTreeRightSideBenchmarks
{
    private RightToLeftBinaryTreeWorkload _workload = null!;

    [Params(BinaryTreeShape.Balanced, BinaryTreeShape.Skewed)]
    public BinaryTreeShape Shape { get; set; }

    // Every walk here is iterative, so the skewed tree's depth costs no stack and the sizes can show scaling.
    [Params(1_000, 100_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = RightToLeftBinaryTreeWorkload.Build(Shape, NodeCount);
        PrepareDeclaredConfigurations();
    }

    private int[] Left => _workload.Left;

    private int[] Right => _workload.Right;

    private int[] Positions => _workload.Positions;

    private int[] Values => _workload.Values;

    private int VertexCount => _workload.VertexCount;

    private (int From, int To, int Position)[] Edges => _workload.Edges;

    private BinaryTreeForm<int> Form => _workload.Form;

    private int Root => _workload.Root;

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<int> Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, RightToLeftBinaryTreeReadingsConfigurations.IReadingStrategy<TStrategy> =>
        TStrategy.RightSide(configuration);
}
