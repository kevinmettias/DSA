using DSAExperimentation.DataStructures.Sequences.Circular;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The buffer-capacity experiment (program S; phase 5): one churn through the general circular buffer configured
// unbounded and bounded, where the bound sits above anything the churn holds so it never refuses: same work, same
// answer, and the row is the bound's check on each push. The experiment has no generic contract suite of its own; its
// harness tests hold the arms to one another, so both configurations are admitted to the benchmark alone.
/// <summary>The buffer-capacity family's configurations and their churn strategies.</summary>
[Family(typeof(BufferCapacityConfigurations.IBufferCapacityStrategy<>), Benchmark = "BufferCapacityBenchmarks")]
public static class BufferCapacityConfigurations
{
    private const string NoLawSuite = "the buffer-capacity experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A buffer-capacity churn strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IBufferCapacityStrategy<TSelf>
        where TSelf : struct, IBufferCapacityStrategy<TSelf>
    {
        /// <summary>Runs the churn for the given number of steps and returns the running sum.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="operationCount">How many churn steps to run.</param>
        /// <returns>The sum of the values popped back and peeked front.</returns>
        static abstract long Churn(TSelf strategy, int operationCount);
    }

    /// <summary>The unbounded capacity, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Unbounded", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static UnboundedStrategy Unbounded() => default;

    /// <summary>The bounded capacity with headroom above the churn's fullest size.</summary>
    /// <param name="headroom">The extra capacity above the churn's fullest size.</param>
    /// <returns>The strategy value.</returns>
    [Configuration("Bounded", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static BoundedStrategy Bounded(int headroom) => new(headroom);

    /// <summary>The unbounded churn strategy.</summary>
    public readonly struct UnboundedStrategy : IBufferCapacityStrategy<UnboundedStrategy>
    {
        /// <inheritdoc/>
        public static long Churn(UnboundedStrategy strategy, int operationCount) =>
            ChurnCore(new CircularBuffer<int, UnboundedCapacity>(default), operationCount);
    }

    /// <summary>The bounded churn strategy.</summary>
    /// <param name="headroom">The extra capacity above the churn's fullest size.</param>
    public readonly struct BoundedStrategy(int headroom) : IBufferCapacityStrategy<BoundedStrategy>
    {
        private readonly int _headroom = headroom;

        /// <inheritdoc/>
        public static long Churn(BoundedStrategy strategy, int operationCount) =>
            ChurnCore(new CircularBuffer<int, BoundedCapacity>(new BoundedCapacity(operationCount + strategy._headroom)), operationCount);
    }

    // Step i pops back the i it pushed there and peeks the i it pushed at the front.
    private static long ChurnCore<TCapacity>(CircularBuffer<int, TCapacity> buffer, int operationCount)
        where TCapacity : struct, IBufferCapacity
    {
        long sum = 0;

        for (var i = 0; i < operationCount; i++)
        {
            buffer.TryPushBack(i);
            buffer.TryPushFront(i);

            if (buffer.TryPopBack(out var back))
            {
                sum += back;
            }

            if (buffer.TryPeekFront(out var front))
            {
                sum += front;
            }
        }

        return sum;
    }
}
