using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Grids;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Graphs;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One board's one target searched through the two witnesses: the reference GridNode per cell, whose
// visited set is a dictionary keyed by the node, and the value GridCell over the board's dense
// GridVertices, whose visited set is a bool array keyed by the cell's own rank. Both arms are handed
// the board built in setup, so the row is the two witnesses' cost and nothing else. The target is the
// far corner of an open board, so each search explores most of the board before it stops.
// Its arms are generated from GridShortestPathConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the search strategy, the declared baseline marked so; this class keeps the board.
[ArmConfigurations(typeof(GridShortestPathConfigurations))]
public partial class GridShortestPathBenchmarks
{
    private Grid _grid = null!;

    private GridNode _start = null!;

    private GridNode _target = null!;

    private GridCell _startCell;

    private GridCell _targetCell;

    [Params(8, 32)]
    public int Size { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _grid = new Grid(Size, Size);
        _start = _grid.NodeAt(0, 0);
        _target = _grid.NodeAt(Size - 1, Size - 1);
        _startCell = new GridCell(0, 0);
        _targetCell = new GridCell(Size - 1, Size - 1);
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int? Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, GridShortestPathConfigurations.IGridShortestPathStrategy<TStrategy> =>
        TStrategy.Distance(configuration, _grid, _start, _target, _startCell, _targetCell);
}
