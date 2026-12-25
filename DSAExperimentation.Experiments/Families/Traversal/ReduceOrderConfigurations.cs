using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Experiments.Families.Traversal;

// The reduce-order strategies (program S; phase 5): breadth-first and depth-first traversal of a balanced binary tree,
// run through the same distance-map reduce algebra by ReduceOrderBenchmarks. The experiment has no generic contract
// suite of its own; its harness tests hold the arms to one another, so both configurations are admitted to the
// benchmark alone.
/// <summary>The reduce-order family's configurations.</summary>
[Family(typeof(IReduceOrderStrategy<BinaryTreeNode<int>>), Benchmark = "ReduceOrderBenchmarks")]
public static class ReduceOrderConfigurations
{
    private const string NoLawSuite = "the traversal-order experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>The breadth-first reduce order.</summary>
    /// <returns>The order strategy.</returns>
    [Configuration("BreadthFirst", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static BreadthFirstReduceOrder<BinaryTreeNode<int>> BreadthFirst() => default;

    /// <summary>The depth-first reduce order.</summary>
    /// <returns>The order strategy.</returns>
    [Configuration("DepthFirst", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static DepthFirstReduceOrder<BinaryTreeNode<int>> DepthFirst() => default;
}
