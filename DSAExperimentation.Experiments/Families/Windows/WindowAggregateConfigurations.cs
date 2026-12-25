using DSAExperimentation.DataStructures.Capabilities.Windows;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using EntryStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<(int Position, int Key)>;

namespace DSAExperimentation.Experiments.Families.Windows;

// The sliding-window aggregations under maximum (program S; phase 5, extending the declarations to the core DSA
// families): the monotonic deque, two stacks under the maximum monoid, the heap with lazy deletion and the scan, each
// running WindowAggregateContractTests; and the monotonic deque's compare-and-evict over bounded storage - the fixed
// array, the circular buffer, the linked deque and the deque composed from three array stacks - each holding the
// width plus one in the benchmark and the law suite's script capacity in the test.
/// <summary>The sliding-window aggregate family's configurations.</summary>
[Family(typeof(IWindowAggregate<int>), LawSuite = "WindowAggregateContractTests", Benchmark = "WindowAggregateImplementationBenchmarks")]
public static class WindowAggregateConfigurations
{
    /// <summary>The monotonic deque under the maximum order.</summary>
    /// <returns>An empty window aggregate.</returns>
    [Configuration("Monotonic", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 35", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static MonotonicDeque<int, MaxWindowOrder<int>> Monotonic() => new();

    /// <summary>Two stacks of running maxima.</summary>
    /// <returns>An empty window aggregate.</returns>
    [Configuration("TwoStacks", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 35", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static TwoStackWindow<int, Maximum<int>> TwoStacks() => new();

    /// <summary>The max-heap with lazy deletion.</summary>
    /// <returns>An empty window aggregate.</returns>
    [Configuration("HeapLazy", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 35", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static HeapWindow<int, MaxHeapOrder<int>> HeapLazy() => new();

    /// <summary>The scan of every key.</summary>
    /// <returns>An empty window aggregate.</returns>
    [Configuration("Scanned", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 35", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ScanWindow<int, Maximum<int>> Scanned() => new();

    /// <summary>Compare-and-evict over the fixed array of a bounded deque.</summary>
    /// <param name="scriptCapacity">How many entries the bounded deque holds.</param>
    /// <returns>An empty window aggregate.</returns>
    [Configuration("MonotonicOverBoundedDeque", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 35", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>> MonotonicOverBoundedDeque(int scriptCapacity) =>
        new(new(scriptCapacity));

    /// <summary>Compare-and-evict over the circular buffer behind a cap.</summary>
    /// <param name="scriptCapacity">How many entries the capped deque holds.</param>
    /// <returns>An empty window aggregate.</returns>
    [Configuration("MonotonicOverCappedCircular", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 35", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), Deque<(int Position, int Key)>>> MonotonicOverCappedCircular(
        int scriptCapacity) =>
        new(new(scriptCapacity, new()));

    /// <summary>Compare-and-evict over the linked list behind a cap.</summary>
    /// <param name="scriptCapacity">How many entries the capped deque holds.</param>
    /// <returns>An empty window aggregate.</returns>
    [Configuration("MonotonicOverCappedLinked", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 35", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), LinkedDeque<(int Position, int Key)>>> MonotonicOverCappedLinked(
        int scriptCapacity) =>
        new(new(scriptCapacity, new()));

    /// <summary>Compare-and-evict over the deque composed from three array stacks, behind a cap.</summary>
    /// <param name="scriptCapacity">How many entries the capped deque holds.</param>
    /// <returns>An empty window aggregate.</returns>
    [Configuration("MonotonicOverCappedStackTriple", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 35", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), StackTripleDeque<(int Position, int Key), EntryStack>>> MonotonicOverCappedStackTriple(
        int scriptCapacity) =>
        new(new(scriptCapacity, new(new(), new(), new())));
}
