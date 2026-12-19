using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;
using Plain = DSAExperimentation.DataStructures.Graphs.WeightedSuccessorsAsSuccessors<int, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedSuccessors<int>, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedEdges<int>, int>;
using PlainChildren = DSAExperimentation.DataStructures.Graphs.EdgeTargets<int, int, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedEdges<int>>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The reverse relation's use alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// PredecessorImplementationBenchmarks' graph and pairs, the forward successors and each reverse relation built once in
// setup and only the bidirectional searches timed, so a row reads what walking a relation backwards costs apart from
// what building it cost - the reversed lists (the baseline), the compressed runs, the symmetric reading and the scan.
// The record's "the cost of a reverse relation is the cost of building one" is the build-and-use class less this one.
// Its arms are generated from PredecessorsConfigurations (phase 5): one per configuration declared benchmarked, each
// prepared once by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline marked so;
// this class keeps the workload.
[ArmConfigurations(typeof(PredecessorsConfigurations))]
public partial class PredecessorUseBenchmarks
{
    private const int EdgesPerVertex = 2;
    private const int Pairs = 20;
    private const int PairSeed = 53;
    private const int Unreachable = -1;

    private (int Source, int Target)[] _pairs = [];
    private Plain _forward;

    [Params(1_000, 4_000)]
    public int VertexCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(PairSeed);
        _pairs = [.. Enumerable.Range(0, Pairs).Select(_ => (random.Next(VertexCount), random.Next(VertexCount)))];
        BuildRelations();
    }

    private Plain Successors => _forward;

    // The forward successors over the workload's graph, then each reverse relation built from them ahead of the timing.
    private void BuildRelations()
    {
        var workload = FrontierGraphWorkload.Build(VertexCount, EdgesPerVertex);
        var successors = new CompressedWeightedSuccessors<int>(workload.Graph);
        _forward = new(successors);
        PrepareDeclaredConfigurations();
    }

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TPredecessors, TParents>(TPredecessors configuration)
        where TPredecessors : struct, IPredecessors<int, TParents>
        where TParents : struct, IChildren<int> =>
        DistanceTotal<TPredecessors, TParents>(configuration);

    // Every pair's fewest edges, an unreachable target counting -1.
    private long DistanceTotal<TPredecessors, TParents>(TPredecessors predecessors)
        where TPredecessors : struct, IPredecessors<int, TParents>
        where TParents : struct, IChildren<int>
    {
        var total = 0L;

        foreach (var (source, target) in _pairs)
        {
            total += BidirectionalDistance.Between<Plain, TPredecessors, int, PlainChildren, TParents>(_forward, predecessors, source, target) ?? Unreachable;
        }

        return total;
    }
}
