using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Caches;
using DSAExperimentation.Mechanisms.Caches;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The least-frequently-used experiment (program S; ARCHITECTURE 21.10): the LRU experiment's seeded request trace -
// four in five requests on a hot set half the capacity, the rest anywhere in a universe eight times it - replayed
// through CacheReadings over every LFU arm: the dedicated LfuCache (the baseline, one map and its buckets), the policy
// cache under the same buckets as a policy beside its own map, the policy cache with its ranks in an AVL tree and in a
// skip list, and the scanned arrays. Each row builds its cache inside the timed call; the scanned arrays cost
// O(capacity) a request, which bounds the sizes.
// Its arms are generated from LfuCacheConfigurations (phase 5, P5.3): one per configuration declared benchmarked, each
// Arm over the cache, the declared baseline marked so; this class keeps the workload and what a factory takes.
[ArmConfigurations(typeof(LfuCacheConfigurations))]
public partial class LfuCacheImplementationBenchmarks
{
    private const int Seed = 460;
    private const int Requests = 50_000;
    private const int PercentScale = 100;
    private const int HotPercent = 80;
    private const int UniverseFactor = 8;
    private const int SkipListSeed = 7;

    private int[] _requests = [];

    [Params(16, 1_024)]
    public int Capacity { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _requests = [.. Enumerable.Range(0, Requests).Select(_ => NextRequest(random))];
    }

    // Four in five requests on the hot set, the rest anywhere in the universe.
    private int NextRequest(Random random)
    {
        if (random.Next(PercentScale) < HotPercent)
        {
            return random.Next(Capacity / AlgorithmConstants.HalvingFactor);
        }

        return random.Next(Capacity * UniverseFactor);
    }

    // What a miss loads: the key itself.
    private static int Load(int key) => key;

    // The stream the skip list draws its towers from.
    private static Random Towers() => new(SkipListSeed);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TCache>(TCache configuration)
        where TCache : ICache<int, int> =>
        CacheReadings.HitsOf<TCache, int, int>(configuration, _requests, Load);
}
