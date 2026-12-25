using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The right-to-left binary tree experiment's second reading (program S; ARCHITECTURE 21.10): reverse in-order,
// which reads each vertex's two slots, over the same arms as RightToLeftBinaryTreeRightSideBenchmarks and the
// same problem-minimal baseline. The slots are where the arms differ most: the positional arms find a slot by
// scanning the vertex's edges for its position, the bounded arm indexes its positions, the dedicated arm reads a
// field; the slot-tree arms read a form's slot arrays or a node's fields through the generic slot view. The linked
// arm's row includes reading its answer's nodes back as labels. Every structure is built in the setup, outside the
// timed region. The measured rows are recorded in the decision log (§17.10).
// Its arms are generated from RightToLeftBinaryTreeReadingsConfigurations (phase 5): one per configuration declared
// benchmarked, each prepared by PrepareDeclaredConfigurations and read from its field by the arm, the declared
// baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(RightToLeftBinaryTreeReadingsConfigurations))]
public partial class RightToLeftBinaryTreeReverseInOrderBenchmarks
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
        TStrategy.ReverseInOrder(configuration);
}
