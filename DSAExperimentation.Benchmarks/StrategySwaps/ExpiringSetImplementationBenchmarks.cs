using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Linked;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Timed;
using DSAExperimentation.Mechanisms.Timed;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The expiring-set experiment (program S; ARCHITECTURE 21.10): one seeded script of sets, renewals and counts, time
// advancing up to two units a command, replayed through ExpiryReadings over every implementation of IExpiringSet - the
// queue of lives (the baseline, ExpiringSet), the cache's deadline queue (TtlSet), lives in any deadline queue - the
// binary heap, the bucketed ring and the scan - lives in an AVL tree and in a skip list, and the scanned list - at a short lifetime, where few keys live at once, and a long one, where most of the universe
// does. Each row builds its set inside the timed call; the scanned list costs the live keys a command, which bounds
// the sizes.
// Its arms are generated from ExpiringSetConfigurations (phase 5, P5.3): one per configuration declared benchmarked,
// each Arm over the set, the declared baseline marked so; this class keeps the workload and what a factory takes.
[ArmConfigurations(typeof(ExpiringSetConfigurations))]
public partial class ExpiringSetImplementationBenchmarks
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

    // The stream the skip list draws its towers from.
    private static Random Towers() => new(SkipListSeed);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TSet>(TSet configuration)
        where TSet : IExpiringSet<int> =>
        ExpiryReadings.CountsOf<TSet, int>(configuration, _script);
}
