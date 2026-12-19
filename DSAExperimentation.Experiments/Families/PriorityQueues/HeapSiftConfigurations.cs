using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The heap-sift experiment (program S; phase 5): one push-then-pop workload run through Heap's hand-written
// SiftUp/SiftDown and through the general top-down walk in HeapByTopology, which reads its child table from the
// heap-array witness. Both arms draw the same values and pop the same number, so their rolling checksums are equal by
// construction. The experiment has no generic contract suite of its own; its harness tests hold the arms to one
// another, so both configurations are admitted to the benchmark alone.
/// <summary>The heap-sift family's configurations and their push-pop strategies.</summary>
[Family(typeof(HeapSiftConfigurations.IHeapSiftStrategy<>), Benchmark = "HeapSiftBenchmarks")]
public static class HeapSiftConfigurations
{
    private const string NoLawSuite = "the heap-sift experiment has no generic law suite; its harness tests hold the arms to one another";
    private const int RollingHashMultiplier = 31;

    /// <summary>A heap-sift strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IHeapSiftStrategy<TSelf>
        where TSelf : struct, IHeapSiftStrategy<TSelf>
    {
        /// <summary>Pushes every value, pops half of them and returns the rolling checksum.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="values">The values to push.</param>
        /// <returns>The rolling checksum of the popped values.</returns>
        static abstract long Checksum(TSelf strategy, int[] values);
    }

    /// <summary>Heap's hand-written SiftUp/SiftDown, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("HandWritten", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static HandWrittenStrategy HandWritten() => default;

    /// <summary>The general top-down walk in HeapByTopology.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("GeneralWalk", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static GeneralWalkStrategy GeneralWalk() => default;

    /// <summary>The hand-written sift strategy.</summary>
    public readonly struct HandWrittenStrategy : IHeapSiftStrategy<HandWrittenStrategy>
    {
        /// <inheritdoc/>
        public static long Checksum(HandWrittenStrategy strategy, int[] values) =>
            Run(new HandWrittenOperations(new Heap<int, MinHeapOrder<int>>()), values);
    }

    /// <summary>The general top-down walk strategy.</summary>
    public readonly struct GeneralWalkStrategy : IHeapSiftStrategy<GeneralWalkStrategy>
    {
        /// <inheritdoc/>
        public static long Checksum(GeneralWalkStrategy strategy, int[] values) =>
            Run(new GeneralWalkOperations(new HeapByTopology<int, MinHeapOrder<int>>()), values);
    }

    // The workload is the fact both arms share: every value once, then half the elements removed. The
    // checksum is order-sensitive, so the arms agree only if they remove in the same order.
    private static long Run<TOperations>(TOperations operations, int[] values)
        where TOperations : struct, IHeapOperations
    {
        foreach (var value in values)
        {
            operations.Push(value);
        }

        var checksum = 0L;

        for (var position = 0; position < values.Length / 2; position++)
        {
            operations.TryPop(out var value);
            checksum = unchecked((checksum * RollingHashMultiplier) + value);
        }

        return checksum;
    }

    // The two heaps' public surfaces are the same but unrelated by type, so each arm names its own
    // operations as a struct over the class: the generic workload compiles one copy per arm and calls
    // each heap directly, with no boxing and no interface dispatch.
    private interface IHeapOperations
    {
        void Push(int value);

        bool TryPop(out int value);
    }

    private readonly struct HandWrittenOperations(Heap<int, MinHeapOrder<int>> heap) : IHeapOperations
    {
        public void Push(int value) => heap.Push(value);

        public bool TryPop(out int value) => heap.TryPop(out value);
    }

    private readonly struct GeneralWalkOperations(HeapByTopology<int, MinHeapOrder<int>> heap) : IHeapOperations
    {
        public void Push(int value) => heap.Push(value);

        public bool TryPop(out int value) => heap.TryPop(out value);
    }
}
