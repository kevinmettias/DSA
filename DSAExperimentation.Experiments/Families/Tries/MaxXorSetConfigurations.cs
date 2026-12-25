using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Orders.BitPatternSets;

namespace DSAExperimentation.Experiments.Families.Tries;

// The bit-wise maximum-XOR sets (program S; phase 5): the hand-specialized two-field bit trie, the one trie's
// BitTrie through its view, the scanned hash set and the sorted array, each running MaxXorSetContractTests, the
// insertion benchmark and the prebuilt query benchmark.
/// <summary>The maximum-XOR set family's configurations.</summary>
[Family(typeof(IMaxXorSet<>), LawSuite = "MaxXorSetContractTests", Benchmark = "MaxXorSetInsertBenchmarks", SecondBenchmark = "MaxXorSetQueryBenchmarks", Preparation = "Filled")]
public static class MaxXorSetConfigurations
{
    /// <summary>The hand-specialized two-field bit trie.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("TwoFields", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static TwoFieldBitTrie TwoFields() => TwoFieldBitTrie.Empty();

    /// <summary>The one trie's BitTrie through its view.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("IndexedSlots", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static BitTrieSet IndexedSlots() => BitTrieSet.Empty();

    /// <summary>The scanned hash set.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("Scanned", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ScanXorSet Scanned() => ScanXorSet.Empty();

    /// <summary>The sorted array.</summary>
    /// <returns>An empty set.</returns>
    [Configuration("Sorted", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SortedXorSet Sorted() => SortedXorSet.Empty();
}
