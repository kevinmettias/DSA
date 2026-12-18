using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.OrderedSets;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The order-statistic experiment (program S; ARCHITECTURE 21.10): seeded values from 0 to Count - 1 inserted into
// every implementation of IOrderStatisticSet through one generic loop with periodic Select and RankOf - the treap,
// a balanced tree augmented with sizes (the baseline); the sorted array, whose insert shifts later members; and
// the Fenwick counts, specialized to the values' universe. Each arm builds its set from empty. The composed
// order-statistic tree (R6) runs twice: under the treap's balance, over the treap's comparer object and seed, so it
// differs from the baseline only in the composition; and under AVL's, the combination no dedicated tree has.
// Its arms are generated from OrderStatisticSetConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the order-statistic set, the declared baseline marked so; this class keeps the workload and count.
[ArmConfigurations(typeof(OrderStatisticSetConfigurations))]
public partial class OrderStatisticImplementationBenchmarks
{
    private const int Seed = 315;

    private int[] _values = null!;

    [Params(1_000, 20_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _values = [.. Enumerable.Range(0, Count).Select(_ => random.Next(Count))];
    }

    private int Universe => Count;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TSet>(TSet configuration)
        where TSet : IOrderStatisticSet<int> =>
        OrderStatisticRun.Of(configuration, _values);
}
