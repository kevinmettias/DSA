using DSAExperimentation.LeetCode.Solutions.DistributeRepeatingIntegers;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are DistributeRepeatingIntegersSolution's, the same
// methods DistributeRepeatingIntegersSolutionTests proves correct - a hand-written
// recursion against this repo's generic Backtrack.TrySearch closed over the
// identical choose/explore/unchoose steps. Each arm is handed the prepared stock
// counts its hoisted overload takes, so collapsing nums into per-value counts is
// charged to [GlobalSetup] rather than to the search being measured.
//
// _orders is ValueCount interleaved copies of 1..OrdersPerValue and every stock
// bucket holds their shared sum, so a valid distribution always exists - each
// bucket can be exactly refilled by re-assembling the copy it came from. LC 1655
// caps the orders at 10, so each value contributes two, and the larger ValueCount's
// ten orders are that cap. Both arms place the largest order first, which on these
// buckets finds the distribution without backtracking, so what they compare is the
// search machinery rather than a deep search.
public class DistributeRepeatingIntegersBenchmarks
{
    private const int OrdersPerValue = 2;

    // LeetCode problem number, reused as the RNG seed for reproducible benchmark input.
    private const int RandomSeed = 1655;

    private int[] _orders = [];

    private DynamicArray<int> _stock = new();
    [Params(3, 5)]
    public int ValueCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var perValue = Enumerable.Range(1, OrdersPerValue).ToArray();
        var all = new List<int>();

        for (var value = 0; value < ValueCount; value++)
        {
            all.AddRange(perValue);
        }

        var random = new Random(RandomSeed);
        _orders = all.OrderBy(_ => random.Next()).ToArray();
        _stock = new DynamicArray<int>();
        var capacity = perValue.Sum();

        for (var value = 0; value < ValueCount; value++)
        {
            _stock.Add(capacity);
        }
    }

    [Benchmark(Baseline = true)]
    public bool CanDistributeByNaiveBacktracking() =>
        DistributeRepeatingIntegersSolution.CanDistributeByNaiveBacktracking(_stock, _orders);

    [Benchmark]
    public bool CanDistributeByGenericBacktrack() =>
        DistributeRepeatingIntegersSolution.CanDistributeByGenericBacktrack(_stock, _orders);
}
