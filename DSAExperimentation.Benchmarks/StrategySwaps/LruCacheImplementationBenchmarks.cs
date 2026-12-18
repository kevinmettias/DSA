using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Caches;
using DSAExperimentation.Mechanisms.Caches;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The least-recently-used experiment (program S; ARCHITECTURE 21.10): one seeded request trace replayed through
// CacheReadings over every LRU arm - the dedicated LruCache (the baseline, one map and one list), the policy cache under
// the same list as a policy beside its own map, the policy cache with its uses stamped in an AVL tree, a treap and a
// skip list, and the scanned arrays. Most requests fall on a hot set half the capacity's size and the rest anywhere in
// a universe eight times it, so every arm both hits and evicts. Each row builds its cache inside the timed call. The
// scanned arrays cost O(capacity) a request, which bounds the sizes.
// Its arms are generated from LruCacheConfigurations (phase 5, P5.3): one per configuration declared benchmarked, each
// Arm over the cache, the declared baseline marked so; this class keeps the workload and what a factory takes.
[ArmConfigurations(typeof(LruCacheConfigurations))]
public partial class LruCacheImplementationBenchmarks
{
    private const int Seed = 146;
    private const int Requests = 50_000;
    private const int PercentScale = 100;
    private const int HotPercent = 80;
    private const int UniverseFactor = 8;
    private const int TreeSeed = 7;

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

    // The streams the treap draws its priorities from and the skip list its towers, both from the tree seed.
    private static Random Priorities() => new(TreeSeed);

    private static Random Towers() => new(TreeSeed);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TCache>(TCache configuration)
        where TCache : ICache<int, int> =>
        CacheReadings.HitsOf<TCache, int, int>(configuration, _requests, Load);
}
