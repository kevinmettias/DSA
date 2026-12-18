using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Allocation;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The smallest-free allocation experiment (program S; ARCHITECTURE 21.10): one seeded seat-manager script - every seat
// reserved, then rounds of releases and reservations that keep every seat held between rounds - through
// AllocationReadings over every implementation of the rule: the dedicated allocator (the baseline, its released numbers
// in the library's binary heap), the bounded one, the general arm over that same heap, the int-specialized heap and the
// pairing heap, the ordered-set arm over the AVL tree and the sorted array, and the scanned flags. Each row builds its
// allocator inside the timed call.
// Its arms are generated from SmallestFreeAllocatorConfigurations (phase 5, P5.3): one per configuration declared
// benchmarked, each Arm over the allocator, the declared baseline marked so; this class keeps the workload and what a
// factory takes.
[ArmConfigurations(typeof(SmallestFreeAllocatorConfigurations))]
public partial class SmallestFreeAllocatorBenchmarks
{
    private const int Seed = 1845;
    private const int Steps = 65_536;
    private const int HalfDivisor = 2;
    private const int First = 0;

    private int?[] _script = [];

    [Params(32, 2_048)]
    public int Held { get; set; }

    [Params(AllocationShape.SingleHole, AllocationShape.HalfReleased)]
    public AllocationShape Shape { get; set; }

    [GlobalSetup]
    public void Setup() => _script = ScriptOf(new Random(Seed));

    // Every seat reserved, then rounds until the script reaches its length.
    private int?[] ScriptOf(Random random)
    {
        var script = new List<int?>(Steps + Held);
        var reserveAll = Enumerable.Repeat<int?>(null, Held);
        script.AddRange(reserveAll);
        AppendRounds(script, random);

        return [.. script];
    }

    // Rounds over one array of the seats, which each round's partial shuffle reorders in place.
    private void AppendRounds(List<int?> script, Random random)
    {
        var seats = Enumerable.Range(0, Held).ToArray();

        while (script.Count < Steps)
        {
            AppendRound(script, seats, random);
        }
    }

    // One round: distinct seats drawn by a partial shuffle and released, then as many reservations, which take them back
    // because every other seat is held.
    private void AppendRound(List<int?> script, int[] seats, Random random)
    {
        var released = 1;

        if (Shape == AllocationShape.HalfReleased)
        {
            released = Held / HalfDivisor;
        }

        for (var drawn = 0; drawn < released; drawn++)
        {
            var pick = random.Next(drawn, Held);
            (seats[drawn], seats[pick]) = (seats[pick], seats[drawn]);
            script.Add(seats[drawn]);
        }

        var reservations = Enumerable.Repeat<int?>(null, released);
        script.AddRange(reservations);
    }

    // The bounded allocator holds every seat.
    private int Capacity => Held;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<int> Arm<TAllocator>(TAllocator configuration)
        where TAllocator : ISmallestFreeAllocator =>
        AllocationReadings.ReservationsOf(configuration, _script);
}
