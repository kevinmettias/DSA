using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Orders.BitPatternSets;

namespace DSAExperimentation.Experiments.Families.Tries;

// The bit-wise XOR multisets (program S; phase 5): the pooled counted bit trie, the one trie's CountedBitTrie, the
// scanned list and the sorted array, each running XorMultisetContractTests and the sliding-window benchmark.
/// <summary>The XOR multiset family's configurations.</summary>
[Family(typeof(IXorMultiset<>), LawSuite = "XorMultisetContractTests", Benchmark = "XorMultisetBenchmarks")]
public static class XorMultisetConfigurations
{
    /// <summary>The hand-specialized pooled counted bit trie.</summary>
    /// <returns>An empty multiset.</returns>
    [Configuration("PooledArrays", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static PooledCountedBitTrieMultiset PooledArrays() => PooledCountedBitTrieMultiset.Empty();

    /// <summary>The one trie's CountedBitTrie through its view.</summary>
    /// <returns>An empty multiset.</returns>
    [Configuration("LinkedNodes", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CountedBitTrieMultiset LinkedNodes() => CountedBitTrieMultiset.Empty();

    /// <summary>The scanned list.</summary>
    /// <returns>An empty multiset.</returns>
    [Configuration("ScannedList", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ScanXorMultiset ScannedList() => ScanXorMultiset.Empty();

    /// <summary>The sorted array.</summary>
    /// <returns>An empty multiset.</returns>
    [Configuration("SortedArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SortedXorMultiset SortedArray() => SortedXorMultiset.Empty();
}
