using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Hamming;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The Hamming mutation-search experiment (program S; phase 5): one word chain's start-to-last search through the
// reference HammingSearch over mutations generated on the fly, its visited set a BCL set of words, against the value
// witness over HammingVertices, whose guard is a bool array keyed by each word's own rank. The experiment has no
// generic contract suite of its own; its harness tests hold the arms to one answer, so both configurations are
// admitted to the benchmark alone.
/// <summary>The Hamming mutation-search family's configurations and their search strategies.</summary>
[Family(typeof(HammingMutationSearchConfigurations.IHammingMutationSearchStrategy<>), Benchmark = "HammingMutationSearchBenchmarks")]
public static class HammingMutationSearchConfigurations
{
    private const string NoLawSuite = "the Hamming mutation-search experiment has no generic law suite; its harness tests hold the arms to one answer";

    /// <summary>A Hamming mutation-search strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IHammingMutationSearchStrategy<TSelf>
        where TSelf : struct, IHammingMutationSearchStrategy<TSelf>
    {
        /// <summary>Finds the mutation distance from the start to the target.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="start">The start position.</param>
        /// <param name="target">The target position.</param>
        /// <param name="allowed">The allowed words.</param>
        /// <param name="successors">The value mutation successors.</param>
        /// <param name="vertices">The value vertices.</param>
        /// <returns>The shortest mutation distance, or null when unreachable.</returns>
        static abstract int? Distance(
            TSelf strategy,
            MutationStart start,
            MutationTarget target,
            Set<string> allowed,
            HammingMutationSuccessors<EnglishLowercase> successors,
            HammingVertices vertices);
    }

    /// <summary>The reference HammingSearch, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ReferenceSearch", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static ReferenceSearchStrategy ReferenceSearch() => default;

    /// <summary>The value witness over HammingVertices.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ValueVertex", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ValueVertexStrategy ValueVertex() => default;

    /// <summary>The reference search strategy.</summary>
    public readonly struct ReferenceSearchStrategy : IHammingMutationSearchStrategy<ReferenceSearchStrategy>
    {
        /// <inheritdoc/>
        public static int? Distance(
            ReferenceSearchStrategy strategy,
            MutationStart start,
            MutationTarget target,
            Set<string> allowed,
            HammingMutationSuccessors<EnglishLowercase> successors,
            HammingVertices vertices) =>
            HammingSearch.MutationDistance<EnglishLowercase>(start, target, allowed);
    }

    /// <summary>The value vertex strategy.</summary>
    public readonly struct ValueVertexStrategy : IHammingMutationSearchStrategy<ValueVertexStrategy>
    {
        /// <inheritdoc/>
        public static int? Distance(
            ValueVertexStrategy strategy,
            MutationStart start,
            MutationTarget target,
            Set<string> allowed,
            HammingMutationSuccessors<EnglishLowercase> successors,
            HammingVertices vertices) =>
            HammingValueDistances.MutationDistance(successors, vertices, start, target);
    }
}
