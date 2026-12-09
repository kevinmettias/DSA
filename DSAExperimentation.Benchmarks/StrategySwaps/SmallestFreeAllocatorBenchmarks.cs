using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The smallest-free allocation experiment (program S; ARCHITECTURE 21.10): one seeded seat-manager script - every seat
// reserved, then rounds of releases and reservations that keep every seat held between rounds - through
// AllocationReadings over every implementation of the rule: the dedicated allocator (the baseline, its released numbers
// in the library's binary heap), the bounded one, the general arm over that same heap, the int-specialized heap and the
// pairing heap, the ordered-set arm over the AVL tree and the sorted array, and the scanned flags. Each row builds its
// allocator inside the timed call.
public class SmallestFreeAllocatorBenchmarks
{
    private const int Seed = 1845;
    private const int Steps = 65_536;
    private const int HalfDivisor = 2;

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

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<int> Dedicated() => AllocationReadings.ReservationsOf(new SmallestFreeAllocator(0), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Bounded() => AllocationReadings.ReservationsOf(new BoundedAllocator(Held), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> QueueInHeap() =>
        AllocationReadings.ReservationsOf(new QueueSmallestFreeAllocator<Heap<int, MinHeapOrder<int>>>(0, new()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> QueueInIntHeap() => AllocationReadings.ReservationsOf(new QueueSmallestFreeAllocator<IntMinBinaryHeap>(0, new()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> QueueInPairingHeap() =>
        AllocationReadings.ReservationsOf(new QueueSmallestFreeAllocator<PairingHeap<int, MinHeapOrder<int>>>(0, new()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> OrderedInAvlTree() => AllocationReadings.ReservationsOf(new OrderedSmallestFreeAllocator<AvlTree<int>>(0, new()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> OrderedInSortedArray() =>
        AllocationReadings.ReservationsOf(new OrderedSmallestFreeAllocator<SortedArraySet<int>>(0, new()), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<int> Scan() => AllocationReadings.ReservationsOf(new ScanSmallestFreeAllocator(0), _script);
}
