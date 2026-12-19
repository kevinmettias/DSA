using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Experiments.Declarations;
using Plain = DSAExperimentation.DataStructures.Graphs.WeightedSuccessorsAsSuccessors<
    int, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedSuccessors<int>,
    DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedEdges<int>, int>;
using PlainChildren = DSAExperimentation.DataStructures.Graphs.EdgeTargets<
    int, int, DSAExperimentation.DataStructures.Graphs.Adjacency.CompressedWeightedEdges<int>>;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The reverse relations (program S; phase 5): the reversal into lists, the compressed runs, the symmetric reading of a
// symmetric relation and the scan of every edge, each running PredecessorsContractTests, the bidirectional-search
// benchmark and its use-only twin.
/// <summary>The predecessor family's configurations.</summary>
[Family(typeof(IPredecessors<,>), LawSuite = "PredecessorsContractTests", Benchmark = "PredecessorImplementationBenchmarks", SecondBenchmark = "PredecessorUseBenchmarks")]
public static class PredecessorsConfigurations
{
    /// <summary>The reversal into one list per vertex.</summary>
    /// <param name="successors">The forward successors.</param>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <returns>The reverse relation.</returns>
    [Configuration("Reversed", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true, LawSuiteArguments = new[] { typeof(ListChildren<int>) },
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ReversedSuccessors<int, Plain, PlainChildren, DenseRangeVertices> Reversed(Plain successors, int vertexCount) =>
        new(successors, new DenseRangeVertices(vertexCount));

    /// <summary>The compressed runs.</summary>
    /// <param name="successors">The forward successors.</param>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <returns>The reverse relation.</returns>
    [Configuration("Compressed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuiteArguments = new[] { typeof(OffsetChildren) },
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static CompressedPredecessors Compressed(Plain successors, int vertexCount) =>
        CompressedPredecessors.Of<Plain, PlainChildren>(successors, vertexCount);

    /// <summary>The symmetric relation's own successors.</summary>
    /// <param name="successors">The symmetric successors.</param>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <returns>The reverse relation.</returns>
    [Configuration("Symmetric", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuiteArguments = new[] { typeof(PlainChildren) },
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static SuccessorsAsPredecessors<int, Plain, PlainChildren> Symmetric(Plain successors, int vertexCount) =>
        new(successors);

    /// <summary>The scan of every edge at each question.</summary>
    /// <param name="successors">The forward successors.</param>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <returns>The reverse relation.</returns>
    [Configuration("Scanned", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true, LawSuiteArguments = new[] { typeof(ListChildren<int>) },
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ScannedPredecessors<Plain, PlainChildren> Scanned(Plain successors, int vertexCount) =>
        new(successors, vertexCount);
}
