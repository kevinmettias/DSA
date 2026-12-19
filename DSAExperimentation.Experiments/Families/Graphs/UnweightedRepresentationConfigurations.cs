using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The unweighted graph representations (program S; phase 5): the adjacency node graph, one array per vertex, the
// compressed runs, the sorted edge list and the bit matrix, each running UnweightedRepresentationLawTests,
// GraphRepresentationBenchmarks' build-and-walk and GraphWalkBenchmarks' walk alone.
/// <summary>The unweighted graph representation family's configurations.</summary>
[Family(typeof(ISuccessors<,>), LawSuite = "UnweightedRepresentationLawTests", Benchmark = "GraphRepresentationBenchmarks", SecondBenchmark = "GraphWalkBenchmarks")]
public static class UnweightedRepresentationConfigurations
{
    /// <summary>The graph of adjacency nodes.</summary>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <param name="edges">The directed edges.</param>
    /// <returns>The representation.</returns>
    [Configuration("Nodes", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuiteArguments = new[] { typeof(NeighborChildren) },
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static NodeSuccessors Nodes(int vertexCount, IReadOnlyList<(int From, int To)> edges) => NodeSuccessors.Of(vertexCount, edges);

    /// <summary>One array of targets per vertex.</summary>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <param name="edges">The directed edges.</param>
    /// <returns>The representation.</returns>
    [Configuration("ArraysPerVertex", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true, LawSuiteArguments = new[] { typeof(OffsetChildren) },
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static AdjacencyArraySuccessors ArraysPerVertex(int vertexCount, IReadOnlyList<(int From, int To)> edges) =>
        AdjacencyArraySuccessors.Of(vertexCount, edges);

    /// <summary>The compressed runs.</summary>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <param name="edges">The directed edges.</param>
    /// <returns>The representation.</returns>
    [Configuration("Compressed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuiteArguments = new[] { typeof(OffsetChildren) },
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static CompressedSuccessors Compressed(int vertexCount, IReadOnlyList<(int From, int To)> edges) => CompressedSuccessors.Of(vertexCount, edges);

    /// <summary>The edge list sorted by source.</summary>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <param name="edges">The directed edges.</param>
    /// <returns>The representation.</returns>
    [Configuration("SortedEdges", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuiteArguments = new[] { typeof(OffsetChildren) },
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static SortedEdgeSuccessors SortedEdges(int vertexCount, IReadOnlyList<(int From, int To)> edges) => SortedEdgeSuccessors.Of(edges);

    /// <summary>The bit matrix.</summary>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <param name="edges">The directed edges.</param>
    /// <returns>The representation.</returns>
    [Configuration("BitMatrix", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, LawSuiteArguments = new[] { typeof(BitRowChildren) },
        MeasuredRun = "run 30", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static BitMatrixSuccessors BitMatrix(int vertexCount, IReadOnlyList<(int From, int To)> edges) => BitMatrixSuccessors.Of(vertexCount, edges);
}
