using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The heap-sift experiment (program S; phase 5): one push-then-pop workload run through Heap's hand-written
// SiftUp/SiftDown, through the general top-down walk in HeapByTopology (which reads its child table from the
// heap-array witness), and through ComposedHeap over the same binary shape and growable buffer with each hand sift
// (SwapSift, HoleSift, BottomUpSift) and the general walk (WalkSift). The composed arms hold shape, storage and order
// equal, so their maintenance is the one changed choice. Every arm draws the same values and pops the same number, so
// their rolling checksums are equal by construction. The experiment has no generic contract suite of its own; its
// harness tests hold the arms to one another, so its configurations are admitted to the benchmark alone.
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

    /// <summary>The composed heap with swap sift, binary shape and growable buffer.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ComposedSwapSift", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ComposedSwapSiftStrategy ComposedSwapSift() => default;

    /// <summary>The composed heap with hole sift, binary shape and growable buffer.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ComposedHoleSift", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ComposedHoleSiftStrategy ComposedHoleSift() => default;

    /// <summary>The composed heap with bottom-up sift, binary shape and growable buffer.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ComposedBottomUpSift", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ComposedBottomUpSiftStrategy ComposedBottomUpSift() => default;

    /// <summary>The composed heap with the general walk sift, binary shape and growable buffer.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ComposedWalkSift", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ComposedWalkSiftStrategy ComposedWalkSift() => default;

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

    /// <summary>The composed heap with swap sift strategy.</summary>
    public readonly struct ComposedSwapSiftStrategy : IHeapSiftStrategy<ComposedSwapSiftStrategy>
    {
        /// <inheritdoc/>
        public static long Checksum(ComposedSwapSiftStrategy strategy, int[] values) =>
            Run(ComposedOperations<SwapSift>(), values);
    }

    /// <summary>The composed heap with hole sift strategy.</summary>
    public readonly struct ComposedHoleSiftStrategy : IHeapSiftStrategy<ComposedHoleSiftStrategy>
    {
        /// <inheritdoc/>
        public static long Checksum(ComposedHoleSiftStrategy strategy, int[] values) =>
            Run(ComposedOperations<HoleSift>(), values);
    }

    /// <summary>The composed heap with bottom-up sift strategy.</summary>
    public readonly struct ComposedBottomUpSiftStrategy : IHeapSiftStrategy<ComposedBottomUpSiftStrategy>
    {
        /// <inheritdoc/>
        public static long Checksum(ComposedBottomUpSiftStrategy strategy, int[] values) =>
            Run(ComposedOperations<BottomUpSift>(), values);
    }

    /// <summary>The composed heap with the general walk sift strategy.</summary>
    public readonly struct ComposedWalkSiftStrategy : IHeapSiftStrategy<ComposedWalkSiftStrategy>
    {
        /// <inheritdoc/>
        public static long Checksum(ComposedWalkSiftStrategy strategy, int[] values) =>
            Run(ComposedOperations<WalkSift>(), values);
    }

    private static ComposedHeapOperations<TMaintenance> ComposedOperations<TMaintenance>()
        where TMaintenance : struct, IHeapMaintenance =>
        new(new ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, TMaintenance>(
            new BinaryHeapIndex(),
            new()));

    // The workload is the fact every arm shares: every value once, then half the elements removed. The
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

    private readonly struct ComposedHeapOperations<TMaintenance>(
        ComposedHeap<int, MinHeapOrder<int>, BinaryHeapIndex, GrowableIndexedBuffer<int>, TMaintenance> heap) : IHeapOperations
        where TMaintenance : struct, IHeapMaintenance
    {
        public void Push(int value) => heap.Push(value);

        public bool TryPop(out int value) => heap.TryPop(out value);
    }
}
