using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The expiring-set experiment (program S; ARCHITECTURE 21.10): one seeded script of sets, renewals and counts, time
// advancing up to two units a command, replayed through ExpiryReadings over every implementation of IExpiringSet - the
// queue of lives (the baseline, ExpiringSet), the cache's deadline queue (TtlSet), lives in any deadline queue - the
// binary heap, the bucketed ring and the scan - lives in an AVL tree and in a skip list, and the scanned list - at a short lifetime, where few keys live at once, and a long one, where most of the universe
// does. Each row builds its set inside the timed call; the scanned list costs the live keys a command, which bounds
// the sizes.
public class ExpiringSetImplementationBenchmarks
{
    private const int Seed = 1797;
    private const int Commands = 50_000;
    private const int KeyCount = 2_000;
    private const int LongestStep = 3;
    private const int CommandKinds = 3;
    private const int SkipListSeed = 13;

    private (ExpiryCommand Command, int Key, int Time)[] _script = [];

    [Params(8, 1_024)]
    public int TimeToLive { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        var now = 0;
        _script = [.. Enumerable.Range(0, Commands).Select(_ => ((ExpiryCommand)random.Next(CommandKinds), random.Next(KeyCount), now += random.Next(LongestStep)))];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] Dedicated() => ExpiryReadings.CountsOf<ExpiringSet<int>, int>(new ExpiringSet<int>(TimeToLive), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] DeadlineCacheLives() => ExpiryReadings.CountsOf<TtlSet<int>, int>(new TtlSet<int>(TimeToLive), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] LivesInDeadlineHeap() =>
        ExpiryReadings.CountsOf<QueueExpirySet<int, DeadlineQueue<int>>, int>(new(TimeToLive, new()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] LivesInBuckets() =>
        ExpiryReadings.CountsOf<QueueExpirySet<int, BucketedDeadlineQueue<int>>, int>(new(TimeToLive, new(TimeToLive)), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] LivesInScannedDeadlines() =>
        ExpiryReadings.CountsOf<QueueExpirySet<int, ScanDeadlineQueue<int>>, int>(new(TimeToLive, new()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] LivesInAvlTree() =>
        ExpiryReadings.CountsOf<OrderedExpirySet<int, AvlTree<(int Expiry, long Sequence)>>, int>(new(TimeToLive, new()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] LivesInSkipList() =>
        ExpiryReadings.CountsOf<OrderedExpirySet<int, SkipList<(int Expiry, long Sequence)>>, int>(
            new(TimeToLive, new SkipList<(int Expiry, long Sequence)>(new Random(SkipListSeed))), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] ScannedList() => ExpiryReadings.CountsOf<ScanExpiringSet<int>, int>(new ScanExpiringSet<int>(TimeToLive), _script);
}
