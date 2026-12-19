using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The random-access sequence experiment (program S; ARCHITECTURE 21.10): merge sort over one seeded array, through its
// dedicated array overload (the baseline) and through its general overload over every implementation of
// IMutableRandomAccessSequence - the array, the dynamic array, the BCL list and the segments. Copying the values into
// each arm's storage is in every row, so the rows differ by how an element is reached and nothing else.
// Its arms are generated from MergeSortSequenceConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the sort strategy, the declared baseline marked so; this class keeps the drawn values.
[ArmConfigurations(typeof(MergeSortSequenceConfigurations))]
public partial class MergeSortSequenceBenchmarks
{
    private const int Seed = 912;

    private int[] _values = [];

    [Params(1_000, 100_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _values = [.. Enumerable.Range(0, Length).Select(_ => random.Next())];
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, MergeSortSequenceConfigurations.IMergeSortSequenceStrategy<TStrategy> =>
        TStrategy.SortAndLast(configuration, _values);
}
