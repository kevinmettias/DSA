using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Ancestry;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Experiments.Families.Ancestry;

// The lowest-common-ancestor structures (program S; phase 5): the pre-order tour's range minimum in a sparse table, a
// bottom-up segment tree and the recursive segment tree, the tour hard-wired to its segment tree, the jump pointers and
// the climb, each running LowestCommonAncestorsContractTests.
/// <summary>The lowest-common-ancestor family's configurations.</summary>
[Family(typeof(ILowestCommonAncestors), LawSuite = "LowestCommonAncestorsContractTests", Benchmark = "LowestCommonAncestorBenchmarks", SecondBenchmark = "LowestCommonAncestorUseBenchmarks")]
public static class LowestCommonAncestorConfigurations
{
    /// <summary>The tour's range minimum in a sparse table.</summary>
    /// <param name="tour">The pre-order tour to answer over.</param>
    /// <returns>An ancestor oracle over the tour.</returns>
    [Configuration("TourOverSparseTable", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static TourAncestors<SparseTable<int, Minimum<int>>> TourOverSparseTable(PreOrderTour tour) =>
        new(tour, positions => new(positions));

    /// <summary>The tour's range minimum in a bottom-up segment tree.</summary>
    /// <param name="tour">The pre-order tour to answer over.</param>
    /// <returns>An ancestor oracle over the tour.</returns>
    [Configuration("TourOverBottomUpSegmentTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static TourAncestors<BottomUpSegmentTree<int, Minimum<int>>> TourOverBottomUpSegmentTree(PreOrderTour tour) =>
        new(tour, positions => new(positions));

    /// <summary>The tour's range minimum in the recursive segment tree the hard-wired tour fixes, injected.</summary>
    /// <param name="tour">The pre-order tour to answer over.</param>
    /// <returns>An ancestor oracle over the tour.</returns>
    [Configuration("TourOverRecursiveSegmentTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static TourAncestors<SegmentTree<int, Minimum<int>>> TourOverRecursiveSegmentTree(PreOrderTour tour) =>
        new(tour, positions => new(positions));

    /// <summary>The tour hard-wired to its segment tree.</summary>
    /// <param name="tour">The pre-order tour to answer over.</param>
    /// <returns>An ancestor oracle over the tour.</returns>
    [Configuration("PreOrderSegmentTree", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PreOrderLowestCommonAncestor PreOrderSegmentTree(PreOrderTour tour) => new(tour);

    /// <summary>Jump pointers at every power-of-two distance.</summary>
    /// <param name="tour">The pre-order tour to answer over.</param>
    /// <returns>An ancestor oracle over the tour.</returns>
    [Configuration("JumpPointers", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static JumpPointerAncestors JumpPointers(PreOrderTour tour) => new(tour);

    /// <summary>Parent links climbed from both nodes.</summary>
    /// <param name="tour">The pre-order tour to answer over.</param>
    /// <returns>An ancestor oracle over the tour.</returns>
    [Configuration("Climbing", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 32", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ClimbingAncestors Climbing(PreOrderTour tour) => new(tour);
}
