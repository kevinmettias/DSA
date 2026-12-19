using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.DataStructures.Associative.Bitwise;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Tries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Maximum-XOR queries against a filled maximum-XOR set (IMaxXorSet), through each strategy for that
// layer: TwoFieldBitTrie, the hand-specialized set, against the one trie's BitTrie through its view
// BitTrieSet (ARCHITECTURE 13.9). Setup fills both sets with the same values, and each arm asks the
// same queries and answers the sum of their maximum XORs, so the ratio is the query walk, a branch
// on each bit to pick a named field against an indexed child slot, and nothing else. The sizes are
// LC 2932's bound on n and LC 2935's, the two problems that pick between these sets; values and
// queries alike spread over every non-negative int, as LC 421's do. The hand-specialized set is the
// baseline, as LC 208's textbook trie is (ARCHITECTURE 17.5). Program S adds the two sets without a trie: the
// scanned hash set, one XOR per value per query, and the sorted array, whose prefixes are contiguous runs narrowed
// by binary search.
// Its arms are generated from MaxXorSetConfigurations (phase 5): one per configuration declared benchmarked, each
// prepared and filled by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline
// marked so; this class keeps the workload and the fill.
[ArmConfigurations(typeof(MaxXorSetConfigurations))]
public partial class MaxXorSetQueryBenchmarks
{
    private const int RandomSeed = 421; // LC problem number

    private int[] _values = [];
    private int[] _queries = [];

    [Params(50, 50_000)]
    public int ValueCount { get; set; }

    // One stream draws the values, then the queries, so the two are not the same draw.
    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(RandomSeed);
        _values = SeededDraws.Values(ValueCount, 0, int.MaxValue, random);
        _queries = SeededDraws.Values(ValueCount, 0, int.MaxValue, random);
        PrepareDeclaredConfigurations();
    }

    private TSet Filled<TSet>(TSet set)
        where TSet : struct, IMaxXorSet<TSet>
    {
        foreach (var value in _values)
        {
            set.Insert(value);
        }

        return set;
    }

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TSet>(TSet configuration)
        where TSet : struct, IMaxXorSet<TSet> =>
        SumOfMaxXors(configuration);

    // The one replay, compiled once for each set: each set is a struct, so each call is direct.
    private long SumOfMaxXors<TSet>(TSet set)
        where TSet : struct, IMaxXorSet<TSet>
    {
        long sum = 0;

        foreach (var query in _queries)
        {
            set.TryMaxXor(query, out var maxXor);
            sum += maxXor;
        }

        return sum;
    }
}
