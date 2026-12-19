using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Grids;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The grid shortest-path witness experiment (program S; phase 5): one board's one target searched through the
// reference GridNode witness, whose visited set is keyed by the node, against the value GridCell over the board's
// dense GridVertices, whose visited set is a bool array keyed by the cell's own rank. The experiment has no generic
// contract suite of its own; its harness tests hold the arms to one answer, so both configurations are admitted to
// the benchmark alone.
/// <summary>The grid shortest-path family's configurations and their search strategies.</summary>
[Family(typeof(GridShortestPathConfigurations.IGridShortestPathStrategy<>), Benchmark = "GridShortestPathBenchmarks")]
public static class GridShortestPathConfigurations
{
    private const string NoLawSuite = "the grid shortest-path experiment has no generic law suite; its harness tests hold the arms to one answer";

    /// <summary>A grid shortest-path strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IGridShortestPathStrategy<TSelf>
        where TSelf : struct, IGridShortestPathStrategy<TSelf>
    {
        /// <summary>Finds the distance from the start node to the target.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="grid">The board.</param>
        /// <param name="start">The reference start node.</param>
        /// <param name="target">The reference target node.</param>
        /// <param name="startCell">The value start cell.</param>
        /// <param name="targetCell">The value target cell.</param>
        /// <returns>The shortest distance, or null when unreachable.</returns>
        static abstract int? Distance(
            TSelf strategy,
            Grid grid,
            GridNode start,
            GridNode target,
            GridCell startCell,
            GridCell targetCell);
    }

    /// <summary>The reference GridNode witness, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ReferenceNode", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static ReferenceNodeStrategy ReferenceNode() => default;

    /// <summary>The value GridCell witness.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ValueVertex", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ValueVertexStrategy ValueVertex() => default;

    /// <summary>The reference node strategy.</summary>
    public readonly struct ReferenceNodeStrategy : IGridShortestPathStrategy<ReferenceNodeStrategy>
    {
        /// <inheritdoc/>
        public static int? Distance(
            ReferenceNodeStrategy strategy,
            Grid grid,
            GridNode start,
            GridNode target,
            GridCell startCell,
            GridCell targetCell) =>
            GridShortestPath.Distance<NodePerStep>(start, target);
    }

    /// <summary>The value vertex strategy.</summary>
    public readonly struct ValueVertexStrategy : IGridShortestPathStrategy<ValueVertexStrategy>
    {
        /// <inheritdoc/>
        public static int? Distance(
            ValueVertexStrategy strategy,
            Grid grid,
            GridNode start,
            GridNode target,
            GridCell startCell,
            GridCell targetCell) =>
            GridShortestPath.Distance(grid, startCell, targetCell);
    }
}
