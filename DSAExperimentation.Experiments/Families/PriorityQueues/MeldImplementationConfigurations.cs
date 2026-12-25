using DSAExperimentation.Algorithms.Sequences.Sorting;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The meld experiment (program S; ARCHITECTURE 21.10): seeded runs merged through MeldReadings over every
// implementation of IMeldablePriorityQueue under minimum order - the pairing heap (the baseline, whose meld links two
// roots), the leftist, skew and randomized heaps (which merge along a path), the binomial heap (binary addition),
// the array heap made meldable by moving the smaller queue's elements, the pairing heap made meldable the same way,
// and the scanned list. The two moving arms price the meld strategy and the heap apart (the review of 2026-12-09,
// its intermediate rungs). The experiment has no generic contract suite of its own; its harness tests hold the arms
// to one another, so the benchmark is their only suite: run 31 measured them under ARCHITECTURE 21.5 and they declare
// Measured with that reason.
/// <summary>The meld experiment's configurations and their queue strategies.</summary>
[Family(typeof(MeldImplementationConfigurations.IMeldImplementationStrategy<>), Benchmark = "MeldImplementationBenchmarks")]
public static class MeldImplementationConfigurations
{
    private const string NoLawSuite = "the meld experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A meld implementation strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IMeldImplementationStrategy<TSelf>
        where TSelf : struct, IMeldImplementationStrategy<TSelf>
    {
        /// <summary>Runs the meld tournament over the seeded runs.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="runs">The seeded runs to push and meld.</param>
        /// <param name="merged">Whether the melded queue is also drained.</param>
        /// <returns>The melded queue's count and top, or every element released in order.</returns>
        static abstract int[] Run(TSelf strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged);
    }

    /// <summary>The pairing heap, linking two roots, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Pairing", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true, Reason = NoLawSuite,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PairingStrategy Pairing() => default;

    /// <summary>The leftist heap, merging right spines by rank.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Leftist", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Reason = NoLawSuite,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static LeftistStrategy Leftist() => default;

    /// <summary>The skew heap, merging right spines with a swap.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Skew", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Reason = NoLawSuite,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static SkewStrategy Skew() => default;

    /// <summary>The randomized heap, merging into a child the coin picks.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Randomized", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Reason = NoLawSuite,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static RandomizedStrategy Randomized() => default;

    /// <summary>The binomial heap, melding by binary addition.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Binomial", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true, Reason = NoLawSuite,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static BinomialStrategy Binomial() => default;

    /// <summary>The array heap made meldable by moving the smaller queue's elements.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ArrayHeapMovingElements", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, Reason = NoLawSuite,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ArrayHeapMovingElementsStrategy ArrayHeapMovingElements() => default;

    /// <summary>The pairing heap made meldable by moving the smaller queue's elements.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("PairingHeapMovingElements", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, Reason = NoLawSuite,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static PairingHeapMovingElementsStrategy PairingHeapMovingElements() => default;

    /// <summary>The unordered list, appending on meld.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ScannedList", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Measured, Benchmarked = true, Reason = NoLawSuite,
        MeasuredRun = "run 31", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static ScannedListStrategy ScannedList() => default;

    /// <summary>The pairing heap strategy.</summary>
    public readonly struct PairingStrategy : IMeldImplementationStrategy<PairingStrategy>
    {
        /// <inheritdoc/>
        public static int[] Run(PairingStrategy strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged) =>
            Run<PairingHeap<int, MinHeapOrder<int>>>(runs, merged);
    }

    /// <summary>The leftist heap strategy.</summary>
    public readonly struct LeftistStrategy : IMeldImplementationStrategy<LeftistStrategy>
    {
        /// <inheritdoc/>
        public static int[] Run(LeftistStrategy strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged) =>
            Run<LeftistHeap<int, MinHeapOrder<int>>>(runs, merged);
    }

    /// <summary>The skew heap strategy.</summary>
    public readonly struct SkewStrategy : IMeldImplementationStrategy<SkewStrategy>
    {
        /// <inheritdoc/>
        public static int[] Run(SkewStrategy strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged) =>
            Run<SkewHeap<int, MinHeapOrder<int>>>(runs, merged);
    }

    /// <summary>The randomized heap strategy.</summary>
    public readonly struct RandomizedStrategy : IMeldImplementationStrategy<RandomizedStrategy>
    {
        /// <inheritdoc/>
        public static int[] Run(RandomizedStrategy strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged) =>
            Run<RandomizedMeldableHeap<int, MinHeapOrder<int>>>(runs, merged);
    }

    /// <summary>The binomial heap strategy.</summary>
    public readonly struct BinomialStrategy : IMeldImplementationStrategy<BinomialStrategy>
    {
        /// <inheritdoc/>
        public static int[] Run(BinomialStrategy strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged) =>
            Run<BinomialHeap<int, MinHeapOrder<int>>>(runs, merged);
    }

    /// <summary>The array heap made meldable strategy.</summary>
    public readonly struct ArrayHeapMovingElementsStrategy : IMeldImplementationStrategy<ArrayHeapMovingElementsStrategy>
    {
        /// <inheritdoc/>
        public static int[] Run(ArrayHeapMovingElementsStrategy strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged) =>
            Run<QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>>>(runs, merged);
    }

    /// <summary>The pairing heap made meldable strategy.</summary>
    public readonly struct PairingHeapMovingElementsStrategy : IMeldImplementationStrategy<PairingHeapMovingElementsStrategy>
    {
        /// <inheritdoc/>
        public static int[] Run(PairingHeapMovingElementsStrategy strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged) =>
            Run<QueueAsMeldable<int, MinHeapOrder<int>, PairingHeap<int, MinHeapOrder<int>>>>(runs, merged);
    }

    /// <summary>The scanned list strategy.</summary>
    public readonly struct ScannedListStrategy : IMeldImplementationStrategy<ScannedListStrategy>
    {
        /// <inheritdoc/>
        public static int[] Run(ScannedListStrategy strategy, IReadOnlyList<IReadOnlyList<int>> runs, bool merged) =>
            Run<ScanMeldQueue<int, MinHeapOrder<int>>>(runs, merged);
    }

    // The tournament over one queue type: the melded queue's count and top, or every element in order.
    private static int[] Run<TQueue>(IReadOnlyList<IReadOnlyList<int>> runs, bool merged)
        where TQueue : IMeldablePriorityQueue<int, MinHeapOrder<int>, TQueue>, new()
    {
        if (merged)
        {
            return MeldReadings.MergedRuns<TQueue, int, MinHeapOrder<int>>(runs);
        }

        var queue = MeldReadings.MeldedRuns<TQueue, int, MinHeapOrder<int>>(runs);
        queue.TryPeek(out var top);

        return [queue.Count, top];
    }
}
