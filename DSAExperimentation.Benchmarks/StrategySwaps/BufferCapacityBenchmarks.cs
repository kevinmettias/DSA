using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One churn through the general buffer, configured unbounded and bounded (ARCHITECTURE 20). Each step
// pushes at both ends, pops the back and peeks the front, so the buffer gains one element a step,
// wrapping its head backwards and growing as it goes. The bound sits above anything the churn holds,
// so it never refuses: same work, same answer, and the ratio is the bound's check on each push - a
// compare against the capacity where UnboundedCapacity's constant answer folds away - and nothing
// else.
// Its arms are generated from BufferCapacityConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the churn strategy, the declared baseline marked so; this class keeps the operation count.
[ArmConfigurations(typeof(BufferCapacityConfigurations))]
public partial class BufferCapacityBenchmarks
{
    private const int Headroom = 1;

    [Params(1_000, 100_000)]
    public int OperationCount { get; set; }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, BufferCapacityConfigurations.IBufferCapacityStrategy<TStrategy> =>
        TStrategy.Churn(configuration, OperationCount);
}
