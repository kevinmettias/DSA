using DSAExperimentation.LeetCode.Solutions.BuildAMatrixWithConditions;
using ValueNode = DSAExperimentation.DataStructures.Graphs.Adjacency.AdjacencyNode;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are BuildAMatrixWithConditionsSolution's, the same
// methods BuildAMatrixWithConditionsSolutionTests proves correct. Each arm is handed the
// prepared row and column value lists its hoisted overload takes, so building the
// two condition graphs is charged to [GlobalSetup] rather than to the sorts being
// measured - the same shape CourseScheduleIIBenchmarks uses. Conditions form a
// guaranteed-acyclic DAG (every edge points from a lower value to a higher one,
// capped fan-out) so both strategies run their full real workload, two orderings
// and a full k x k placement, instead of an early cycle bailout.
public class BuildAMatrixWithConditionsBenchmarks
{
    private const int MaxFanOut = 3;

    private List<ValueNode> _rowValues = new();

    private List<ValueNode> _colValues = new();
    // LC 2392's k is at most 400.
    [Params(50, 400)]
    public int ValueCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _rowValues = BuildChainValues(ValueCount);
        _colValues = BuildChainValues(ValueCount);
    }

    private static List<ValueNode> BuildChainValues(int valueCount)
    {
        var values = Enumerable.Range(1, valueCount).Select(id => new ValueNode(id)).ToList();

        for (var i = 0; i < valueCount; i++)
        {
            var fanOut = Math.Min(MaxFanOut, valueCount - 1 - i);
            for (var f = 1; f <= fanOut; f++)
            {
                values[i].Neighbors.Add(values[i + f]);
            }
        }

        return values;
    }

    // Both arms return the built matrix itself, so the full placement is consumed
    // rather than elided.
    [Benchmark(Baseline = true)]
    public int[][] NaiveRescanBothOrders() =>
        BuildAMatrixWithConditionsSolution.BuildMatrixByNaiveRescan(_rowValues, _colValues);

    [Benchmark]
    public int[][] KahnsTopologicalSortBothOrders() =>
        BuildAMatrixWithConditionsSolution.BuildMatrixByKahnsTopologicalSort(_rowValues, _colValues);
}
