using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Allocation;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The contiguous allocation experiment (program S; ARCHITECTURE 21.10): one seeded memory script - requests stamped with
// one owner per eight identities, two in three steps, the rest freeing every run an owner holds - through ContiguousReadings
// over every implementation of IContiguousAllocator: first-fit over the run list (the baseline) and its cell scan, and
// best-fit over the run list and by size in the order-statistic treap and the sorted array. The first-fit arms answer
// alike and the best-fit arms alike; the two rules answer differently, so a row's time includes the fragmentation its
// own rule leaves. Each row builds its allocator inside the timed call.
// Its arms are generated from ContiguousAllocatorConfigurations (phase 5, P5.3): one per configuration declared
// benchmarked, each Arm over the allocator, the declared baseline marked so; this class keeps the workload and what a
// factory takes.
[ArmConfigurations(typeof(ContiguousAllocatorConfigurations))]
public partial class ContiguousAllocatorBenchmarks
{
    private const int Seed = 2502;
    private const int Steps = 20_000;
    private const int IdentitiesPerOwner = 8;
    private const int RequestOdds = 3;
    private const int FreeRoll = 0;
    private const int TreapSeed = 7;

    private (int? Size, int Owner)[] _script = [];

    [Params(1_024, 16_384)]
    public int Capacity { get; set; }

    [Params(RunLengthShape.SmallRuns, RunLengthShape.MixedRuns)]
    public RunLengthShape Shape { get; set; }

    [GlobalSetup]
    public void Setup() => _script = ScriptOf(new Random(Seed));

    // Two requests in three steps, the rest frees of a random owner's runs. An owner holds about two requests between its
    // frees, so one owner per eight identities keeps small-run demand just past the capacity at either size.
    private (int? Size, int Owner)[] ScriptOf(Random random)
    {
        var script = new (int? Size, int Owner)[Steps];
        var owners = Capacity / IdentitiesPerOwner;

        for (var step = 0; step < Steps; step++)
        {
            var owner = random.Next(owners);
            script[step] = (null, owner);

            if (random.Next(RequestOdds) != FreeRoll)
            {
                script[step] = (RunLengths.Next(Shape, random), owner);
            }
        }

        return script;
    }

    // The stream the size-indexed treap draws its priorities from.
    private static Random Priorities() => new(TreapSeed);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TAllocator>(TAllocator configuration)
        where TAllocator : IContiguousAllocator =>
        ContiguousReadings.AnswersOf(configuration, _script);
}
