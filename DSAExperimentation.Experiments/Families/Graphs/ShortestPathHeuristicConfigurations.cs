using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The shortest-path heuristic experiment (program S; phase 5): Dijkstra with no heuristic against A* with the
// Manhattan heuristic on one open weighted grid and one source-target pair, so the two rows differ only in the
// injected heuristic axis. The experiment has no generic contract suite of its own; its harness tests hold the
// arms to one another, so both configurations are admitted to the benchmark alone.
/// <summary>The shortest-path heuristic family's configurations and their search strategies.</summary>
[Family(typeof(ShortestPathHeuristicConfigurations.IShortestPathStrategy<>), Benchmark = "ShortestPathHeuristicBenchmarks")]
public static class ShortestPathHeuristicConfigurations
{
    private const string NoLawSuite = "the shortest-path heuristic experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A shortest-path strategy over the weighted grid.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IShortestPathStrategy<TSelf>
        where TSelf : struct, IShortestPathStrategy<TSelf>
    {
        /// <summary>Finds the distance from the source to the target.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="source">The starting cell.</param>
        /// <param name="target">The target cell.</param>
        /// <returns>The shortest distance.</returns>
        static abstract int Distance(TSelf strategy, WeightedGridNode source, WeightedGridNode target);
    }

    /// <summary>Dijkstra with no heuristic, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Dijkstra", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static DijkstraStrategy Dijkstra() => default;

    /// <summary>A* with the Manhattan heuristic.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("AStar", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static AStarStrategy AStar() => default;

    /// <summary>The Dijkstra strategy.</summary>
    public readonly struct DijkstraStrategy : IShortestPathStrategy<DijkstraStrategy>
    {
        /// <inheritdoc/>
        public static int Distance(DijkstraStrategy strategy, WeightedGridNode source, WeightedGridNode target) =>
            ShortestPath.Dijkstra<WeightedGridNode, WeightedGridTopology, ListEdges<WeightedGridNode, int>, int>(source)[target];
    }

    /// <summary>The A* strategy.</summary>
    public readonly struct AStarStrategy : IShortestPathStrategy<AStarStrategy>
    {
        /// <inheritdoc/>
        public static int Distance(AStarStrategy strategy, WeightedGridNode source, WeightedGridNode target) =>
            ShortestPath.AStar<WeightedGridNode, WeightedGridTopology, ListEdges<WeightedGridNode, int>, int, ManhattanHeuristic>(
                source, target)!.Value;
    }
}
