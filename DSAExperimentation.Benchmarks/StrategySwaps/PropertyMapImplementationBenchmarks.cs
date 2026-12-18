using DSAExperimentation.DataStructures.Capabilities.Properties;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Properties;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The property-map experiment (program S; ARCHITECTURE 21.10): a frequency count over seeded keys - each looked up
// and set - through one generic loop over every implementation of IPropertyMap: the library's chained hash map
// (the baseline), the BCL dictionary, open addressing, direct addressing over the keys' dense universe, the sorted
// array and the association list. The sizes start at a handful of keys, where a scan or a shift costs nothing and
// hashing's fixed cost shows, and stop where the association list's O(n) lookup still finishes.
// Its arms are generated from PropertyMapConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the map, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(PropertyMapConfigurations))]
public partial class PropertyMapImplementationBenchmarks
{
    private const int Seed = 1;

    private int[] _keys = null!;
    private int _distinct;

    [Params(16, 256, 4_096)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _distinct = Math.Max(1, Steps / 2);
        _keys = [.. Enumerable.Range(0, Steps).Select(_ => random.Next(_distinct))];
    }

    private int Keys => _distinct;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TMap>(TMap configuration)
        where TMap : IPropertyMap<int, int> =>
        FrequencyRun.Of(configuration, _keys);
}
