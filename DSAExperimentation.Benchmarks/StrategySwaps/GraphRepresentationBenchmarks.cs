using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The unweighted graph's representation measured under one walk (program S; ARCHITECTURE 21.10): one seeded simple
// directed graph, eight edges a vertex, built into each representation and walked breadth-first from vertex zero
// through HopDistanceReadings - the arrays per vertex (the baseline), the node graph, the compressed runs, the sorted
// edge list and the bit matrix. Each row builds its representation inside the timed call, so the memory column reads
// each representation's footprint; the bit matrix holds V squared bits, which bounds the sizes.
// Its arms are generated from UnweightedRepresentationConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the representation and its children, the declared baseline marked so; this class keeps
// the workload.
[ArmConfigurations(typeof(UnweightedRepresentationConfigurations))]
public partial class GraphRepresentationBenchmarks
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
    }

    private int VertexCount => Vertices;

    private IReadOnlyList<(int From, int To)> Edges => _edges;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TSuccessors, TChildren>(TSuccessors configuration)
        where TSuccessors : ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int> =>
        HopDistanceReadings.DistancesFrom<TSuccessors, TChildren>(configuration, Vertices, 0);
}
