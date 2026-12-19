using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Traversal;

// The connected-components order experiment (program S; phase 5): breadth-first and depth-first traversal counting the
// islands of a grid through ConnectedComponents' multi-root entry, the same answer either way because a component's
// membership does not depend on visit order. The experiment has no generic contract suite of its own; its harness tests
// hold the arms to one another, so both configurations are admitted to the benchmark alone.
/// <summary>The connected-components order family's configurations.</summary>
[Family(typeof(IReduceOrderStrategy<>), Benchmark = "ConnectedComponentsOrderBenchmarks")]
public static class ConnectedComponentsOrderConfigurations
{
    private const string NoLawSuite = "the connected-components order experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>The depth-first reduce order, the baseline.</summary>
    /// <returns>The order strategy.</returns>
    [Configuration("DepthFirst", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static DepthFirstReduceOrder<GridNode> DepthFirst() => default;

    /// <summary>The breadth-first reduce order.</summary>
    /// <returns>The order strategy.</returns>
    [Configuration("BreadthFirst", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static BreadthFirstReduceOrder<GridNode> BreadthFirst() => default;
}
