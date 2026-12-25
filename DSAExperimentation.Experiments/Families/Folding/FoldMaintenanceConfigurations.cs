using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

namespace DSAExperimentation.Experiments.Families.Folding;

// One fold, the sum of a vertex's own value and the results of its children, and seven ways of having its results while the
// graph is edited. The first folds afresh and is the definition. The other six are every pair of a schedule and a repair.
/// <summary>The configurations of the family of folds over a graph that changes.</summary>
[Family(typeof(IMaintainedFold<>), LawSuite = "MaintainedFoldContractTests", Benchmark = "FoldMaintenanceBenchmarks")]
public static class FoldMaintenanceConfigurations
{
    /// <summary>Folds the graph again for each question.</summary>
    /// <param name="graph">The graph.</param>
    /// <param name="ownValue">The value of a vertex.</param>
    /// <returns>The fold.</returns>
    [Configuration("Recomputed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static RecomputedFold<long, SumWithChildren<long, Addition<long>>> Recomputed(EditableDag graph, Func<int, long> ownValue) =>
        new(graph, new(ownValue));

    /// <summary>Follows a change upwards and combines each vertex it reaches again.</summary>
    /// <param name="graph">The graph.</param>
    /// <param name="ownValue">The value of a vertex.</param>
    /// <returns>The fold.</returns>
    [Configuration("PushedAndRecombined", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static MaintainedFold<long, RecombineChildren<long, SumWithChildren<long, Addition<long>>>, PushInOrder> PushedAndRecombined(
        EditableDag graph, Func<int, long> ownValue) =>
        new(graph, new(new(ownValue)));

    /// <summary>Follows a change upwards and adds the difference at each vertex it reaches.</summary>
    /// <param name="graph">The graph.</param>
    /// <param name="ownValue">The value of a vertex.</param>
    /// <returns>The fold.</returns>
    [Configuration("PushedAsDifferences", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static MaintainedFold<long, AddDifferences<long, Addition<long>>, PushInOrder> PushedAsDifferences(
        EditableDag graph, Func<int, long> ownValue) =>
        new(graph, new(ownValue));

    /// <summary>Follows a change upwards and updates a tree of children at each vertex it reaches.</summary>
    /// <param name="graph">The graph.</param>
    /// <param name="ownValue">The value of a vertex.</param>
    /// <returns>The fold.</returns>
    [Configuration("PushedThroughChildTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static MaintainedFold<long, KeepChildTree<long, Addition<long>>, PushInOrder> PushedThroughChildTrees(
        EditableDag graph, Func<int, long> ownValue) =>
        new(graph, new(ownValue));

    /// <summary>Marks what a change may reach and combines again only what is asked for.</summary>
    /// <param name="graph">The graph.</param>
    /// <param name="ownValue">The value of a vertex.</param>
    /// <returns>The fold.</returns>
    [Configuration("PulledAndRecombined", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static MaintainedFold<long, RecombineChildren<long, SumWithChildren<long, Addition<long>>>, PullOnDemand> PulledAndRecombined(
        EditableDag graph, Func<int, long> ownValue) =>
        new(graph, new(new(ownValue)));

    /// <summary>Marks what a change may reach and adds the differences only below what is asked for.</summary>
    /// <param name="graph">The graph.</param>
    /// <param name="ownValue">The value of a vertex.</param>
    /// <returns>The fold.</returns>
    [Configuration("PulledAsDifferences", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static MaintainedFold<long, AddDifferences<long, Addition<long>>, PullOnDemand> PulledAsDifferences(
        EditableDag graph, Func<int, long> ownValue) =>
        new(graph, new(ownValue));

    /// <summary>Marks what a change may reach and updates trees of children only below what is asked for.</summary>
    /// <param name="graph">The graph.</param>
    /// <param name="ownValue">The value of a vertex.</param>
    /// <returns>The fold.</returns>
    [Configuration("PulledThroughChildTrees", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static MaintainedFold<long, KeepChildTree<long, Addition<long>>, PullOnDemand> PulledThroughChildTrees(
        EditableDag graph, Func<int, long> ownValue) =>
        new(graph, new(ownValue));
}
