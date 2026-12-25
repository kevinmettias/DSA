using DSAExperimentation.DataStructures.Associative.Prefixes;
using DSAExperimentation.DataStructures.Capabilities.Prefixes;
using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

namespace DSAExperimentation.Experiments.Families.Tries;

// The prefix maps (program S; phase 5): the word trie under dense and packed slots and hashed children, the edge-map
// trie, the sorted array and the prefix closure, each running PrefixMapContractTests and the prefix-map benchmark.
/// <summary>The prefix map family's configurations.</summary>
[Family(typeof(IPrefixMap<int>), LawSuite = "PrefixMapContractTests", Benchmark = "PrefixMapImplementationBenchmarks")]
public static class PrefixMapConfigurations
{
    /// <summary>The word trie under dense slots.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("TrieOverDenseSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static Trie<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int> TrieOverDenseSlots() => new();

    /// <summary>The word trie under packed slots.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("TrieOverPackedSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static Trie<AlphabetSlots<EnglishLowercase, PackedTrieLayout, int>, int> TrieOverPackedSlots() => new();

    /// <summary>The word trie under hashed children.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("TrieOverHashedChildren", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static Trie<HashedChildren<int>, int> TrieOverHashedChildren() => new();

    /// <summary>The edge-map trie.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("EdgeMap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static EdgeMapTrie<int> EdgeMap() => new();

    /// <summary>The compressed radix trie.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("RadixTrie", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static RadixTrie<int> RadixTrie() => new();

    /// <summary>The sorted array.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("SortedArray", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SortedPrefixMap<int> SortedArray() => new();

    /// <summary>The prefix closure.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("PrefixClosure", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static PrefixClosureMap<int> PrefixClosure() => new();
}
