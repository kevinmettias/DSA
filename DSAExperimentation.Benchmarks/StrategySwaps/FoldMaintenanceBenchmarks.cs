using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// What it costs to have a result again after one value has changed: a round of changes of one leaf each, the result asked
// for after every one. The three shapes ask different things of a repair and of a schedule. In a tree each change reaches
// one vertex on each level, and every vertex has two children. In a hub it reaches one vertex, which has every leaf for a
// child. In a forest of small trees only one of them is ever asked for, and most changes are made in the others.
//
// Each leaf is raised by one and later lowered again, so that a round leaves the values as it found them and the next round
// does the same work.
//
// Its arms are generated from FoldMaintenanceConfigurations, each prepared once over the same graph. The changes are of
// values and not of edges, because an edit would be told to the folds of the other arms as well.
/// <summary>The ways of keeping a fold's results, over changes of single values.</summary>
[ArmConfigurations(typeof(FoldMaintenanceConfigurations))]
public partial class FoldMaintenanceBenchmarks
{
    private const int Leaves = 4_096;
    private const int SmallTree = 16;
    private const int ChangedLeaves = 32;
    private const int ChangeSeed = 71;

    private long[] _ownValues = [];
    private int[] _changed = [];
    private int _asked;

    /// <summary>The shapes of the graph.</summary>
    public enum GraphShape
    {
        /// <summary>One complete binary tree.</summary>
        Tree,

        /// <summary>One vertex over all leaves.</summary>
        Hub,

        /// <summary>Many small trees, of which one is asked for.</summary>
        Forest,
    }

    [Params(GraphShape.Tree, GraphShape.Hub, GraphShape.Forest)]
    public GraphShape Shape { get; set; }

    private EditableDag Graph { get; set; } = null!;

    private Func<int, long> OwnValue => vertex => _ownValues[vertex];

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(ChangeSeed);
        Graph = new EditableDag();
        int[] level = [.. Enumerable.Range(0, Leaves).Select(_ => Graph.AddVertex())];

        // The first leaf stands under the vertex that is asked for, whatever the shape.
        _changed = [0, .. Enumerable.Range(1, ChangedLeaves - 1).Select(_ => random.Next(Leaves))];
        level = Shape switch
        {
            GraphShape.Hub => [Graph.AddVertex(level)],
            GraphShape.Forest => Halved(level, Leaves / SmallTree),
            _ => Halved(level, 1),
        };
        _asked = level[0];
        _ownValues = new long[Graph.Count];
        PrepareDeclaredConfigurations();
    }

    // Pairs of a level under a vertex each, until so many are left.
    private int[] Halved(int[] level, int roots)
    {
        while (level.Length > roots)
        {
            level = [.. level.Chunk(2).Select(pair => Graph.AddVertex(pair))];
        }

        return level;
    }

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TFold>(TFold configuration)
        where TFold : IMaintainedFold<long> =>
        TotalOverChanges(configuration);

    private long TotalOverChanges<TFold>(TFold fold)
        where TFold : IMaintainedFold<long> =>
        TotalWhileAdding(fold, 1) + TotalWhileAdding(fold, -1);

    private long TotalWhileAdding<TFold>(TFold fold, long change)
        where TFold : IMaintainedFold<long>
    {
        var total = 0L;

        foreach (var vertex in _changed)
        {
            _ownValues[vertex] += change;
            fold.Refresh(vertex);
            total += fold.ResultAt(_asked);
        }

        return total;
    }
}
