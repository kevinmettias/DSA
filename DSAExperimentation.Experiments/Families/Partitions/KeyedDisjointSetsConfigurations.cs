using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Partitions;

// The keyed disjoint sets (program S; phase 5): the indexed partition over the reachability partition, quick-find,
// the forest and DisjointSet behind different maps, the composed chained map and DisjointSet, the forest over
// dictionaries and the member lists, each running KeyedDisjointSetsContractTests and the keyed disjoint-sets
// benchmark; three benchmark combinations (the chained map with DisjointSet, the sorted map with the forest, and
// the hashed map with quick-find) are admitted to the benchmark without a law configuration.
/// <summary>The keyed disjoint set family's configurations.</summary>
[Family(typeof(IKeyedDisjointSets<string>), LawSuite = "KeyedDisjointSetsContractTests", Benchmark = "KeyedDisjointSetsBenchmarks")]
public static class KeyedDisjointSetsConfigurations
{
    private const string NoLawSuite = "this benchmark combination has no law configuration of its own; its components are verified by other configurations of the family";

    /// <summary>The hand composition of the chained map and DisjointSet, the benchmark's baseline.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("Composed", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static KeyedDisjointSet<string> Composed(IEnumerable<string> keys) => new(keys);

    /// <summary>The reachability partition, its keys numbered by an association list.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("IndexedReachability", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static IndexedDisjointSets<string, AssociationList<string, int>, ReachabilityPartition> IndexedReachability(IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>Quick-find, its keys numbered by a sorted array.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("IndexedQuickFind", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static IndexedDisjointSets<string, SortedArrayMap<string, int>, QuickFind> IndexedQuickFind(IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>The forest under size and path halving, its keys numbered by the BCL dictionary.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("IndexedForest", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static IndexedDisjointSets<string, HashVertexMap<string, int>, UnionFindForest<LinkBySize, PathHalving>> IndexedForest(
        IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>DisjointSet, its keys numbered by the BCL dictionary.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("IndexedDisjointSet", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static IndexedDisjointSets<string, HashVertexMap<string, int>, DisjointSet> IndexedDisjointSet(IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>The chained map and DisjointSet, indexed by hand.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("IndexedChainedDisjointSet", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static IndexedDisjointSets<string, HashMapVertexMap<string, int>, DisjointSet> IndexedChainedDisjointSet(IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>Quick-find, its keys numbered by the BCL dictionary; generated as the benchmark's IndexedQuickFind arm.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("IndexedHashQuickFind", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, ArmName = "IndexedQuickFind", Reason = NoLawSuite)]
    public static IndexedDisjointSets<string, HashVertexMap<string, int>, QuickFind> IndexedHashQuickFind(IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>The forest under size and path halving, its keys numbered by a sorted array.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("IndexedSortedForest", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static IndexedDisjointSets<string, SortedArrayMap<string, int>, UnionFindForest<LinkBySize, PathHalving>> IndexedSortedForest(IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>The forest kept in dictionaries over the keys.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("ParentMap", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ParentMapForest<string> ParentMap(IEnumerable<string> keys) => new(keys);

    /// <summary>The member lists, merged smaller into larger.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("MemberLists", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static MemberListPartition<string> MemberLists(IEnumerable<string> keys) => new(keys);
}
