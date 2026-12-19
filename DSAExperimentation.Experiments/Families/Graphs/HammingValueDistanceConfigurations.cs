using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;
using DSAExperimentation.DataStructures.Graphs.Hamming;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The Hamming value-distance experiment (program S; phase 5): one word chain's target searched through the reference
// HammingNode witness, whose visited set is keyed by the node, against the value witness over HammingVertices, whose
// visited set is a bool array keyed by the word's own rank. The experiment has no generic contract suite of its own;
// its harness tests hold the arms to one answer, so both configurations are admitted to the benchmark alone.
/// <summary>The Hamming value-distance family's configurations and their search strategies.</summary>
[Family(typeof(HammingValueDistanceConfigurations.IHammingValueDistanceStrategy<>), Benchmark = "HammingValueDistanceBenchmarks")]
public static class HammingValueDistanceConfigurations
{
    private const string NoLawSuite = "the Hamming value-distance experiment has no generic law suite; its harness tests hold the arms to one answer";

    /// <summary>A Hamming value-distance search strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IHammingValueDistanceStrategy<TSelf>
        where TSelf : struct, IHammingValueDistanceStrategy<TSelf>
    {
        /// <summary>Finds the chain distance from the graph's root to the target.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="graph">The reference Hamming graph.</param>
        /// <param name="target">The reference target node.</param>
        /// <param name="successors">The value successors.</param>
        /// <param name="vertices">The value vertices.</param>
        /// <param name="rootValue">The root's word.</param>
        /// <param name="targetValue">The target's word.</param>
        /// <returns>The shortest distance, or null when unreachable.</returns>
        static abstract int? Distance(
            TSelf strategy,
            HammingGraph graph,
            HammingNode target,
            HammingSuccessors successors,
            HammingVertices vertices,
            string rootValue,
            string targetValue);
    }

    /// <summary>The reference HammingNode witness, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ReferenceNode", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static ReferenceNodeStrategy ReferenceNode() => default;

    /// <summary>The value witness over HammingVertices.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ValueVertex", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ValueVertexStrategy ValueVertex() => default;

    /// <summary>The reference node strategy.</summary>
    public readonly struct ReferenceNodeStrategy : IHammingValueDistanceStrategy<ReferenceNodeStrategy>
    {
        /// <inheritdoc/>
        public static int? Distance(
            ReferenceNodeStrategy strategy,
            HammingGraph graph,
            HammingNode target,
            HammingSuccessors successors,
            HammingVertices vertices,
            string rootValue,
            string targetValue) =>
            HammingDistances.To(graph.Root, target);
    }

    /// <summary>The value vertex strategy.</summary>
    public readonly struct ValueVertexStrategy : IHammingValueDistanceStrategy<ValueVertexStrategy>
    {
        /// <inheritdoc/>
        public static int? Distance(
            ValueVertexStrategy strategy,
            HammingGraph graph,
            HammingNode target,
            HammingSuccessors successors,
            HammingVertices vertices,
            string rootValue,
            string targetValue) =>
            HammingValueDistances.To(successors, vertices, rootValue, targetValue);
    }
}
