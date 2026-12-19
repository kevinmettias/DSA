using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Compares ShortestPath.Dijkstra (THeuristic = ZeroHeuristic) against
// ShortestPath.AStar (THeuristic = ManhattanHeuristic) on the same open grid and
// the same source/target pair - per ARCHITECTURE.md, "AStar is Dijkstra closed
// over a heuristic," so this is one algorithm with the injected axis swapped, not
// two competing implementations. On an open (wall-free) grid the Manhattan
// heuristic is exact, so AStar should settle far fewer nodes than Dijkstra's full
// expanding frontier before reaching the far corner.
// Its arms are generated from ShortestPathHeuristicConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the search strategy, the declared baseline marked so; this class keeps the grid.
[ArmConfigurations(typeof(ShortestPathHeuristicConfigurations))]
public partial class ShortestPathHeuristicBenchmarks
{
    private WeightedGridNode _source = null!;

    private WeightedGridNode _target = null!;

    [Params(20, 80)]
    public int GridSize { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var (source, farCorner) = WeightedGridWorkloads.OpenGrid(GridSize);
        _source = source;
        _target = farCorner;
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, ShortestPathHeuristicConfigurations.IShortestPathStrategy<TStrategy> =>
        TStrategy.Distance(configuration, _source, _target);
}
