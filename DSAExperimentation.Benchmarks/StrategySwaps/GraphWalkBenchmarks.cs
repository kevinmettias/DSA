using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The unweighted representations' walk alone (program S; ARCHITECTURE 21.10): GraphRepresentationBenchmarks' graph,
// each representation built once in setup and only the breadth-first walk through HopDistanceReadings timed, so a row
// reads what reaching a vertex's successors costs apart from what building the representation cost - the arrays per
// vertex (the baseline), the node graph, the compressed runs, the sorted edge list and the bit matrix.
// Its arms are generated from UnweightedRepresentationConfigurations (phase 5): one per configuration declared
// benchmarked, each prepared by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline
// marked so; this class keeps the workload.
[ArmConfigurations(typeof(UnweightedRepresentationConfigurations))]
public partial class GraphWalkBenchmarks
{
    private const int Seed = 5150;
    private const int Degree = 8;

    private (int From, int To)[] _edges = [];

    [Params(1_000, 10_000)]
    public int Vertices { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _edges = [.. Enumerable.Range(0, Vertices * Degree).Select(_ => (random.Next(Vertices), random.Next(Vertices))).Distinct()];
        PrepareDeclaredConfigurations();
    }

    private int VertexCount => Vertices;

    private IReadOnlyList<(int From, int To)> Edges => _edges;

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TSuccessors, TChildren>(TSuccessors configuration)
        where TSuccessors : ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int> =>
        HopDistanceReadings.DistancesFrom<TSuccessors, TChildren>(configuration, Vertices, 0);
}
