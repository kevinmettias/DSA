using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Partitions;

// The keyed disjoint sets (program S; phase 5): the indexed partition over the reachability partition, quick-find,
// the forest and DisjointSet behind different maps, the composed chained map and DisjointSet, the forest over
// dictionaries and the member lists, each running KeyedDisjointSetsContractTests. Their benchmark adds rows the law
// suite does not configure, so this family declares its law configurations only.
/// <summary>The keyed disjoint set family's configurations.</summary>
[Family(typeof(IKeyedDisjointSets<string>), LawSuite = "KeyedDisjointSetsContractTests")]
public static class KeyedDisjointSetsConfigurations
{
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
    [Configuration("IndexedForest", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static IndexedDisjointSets<string, HashVertexMap<string, int>, UnionFindForest<LinkBySize, PathHalving>> IndexedForest(
        IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>DisjointSet, its keys numbered by the BCL dictionary.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("IndexedDisjointSet", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static IndexedDisjointSets<string, HashVertexMap<string, int>, DisjointSet> IndexedDisjointSet(IEnumerable<string> keys) =>
        new(keys, new(), count => new(count));

    /// <summary>The chained hash map and DisjointSet, composed by hand.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("Composed", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified)]
    public static KeyedDisjointSet<string> Composed(IEnumerable<string> keys) => new(keys);

    /// <summary>The forest kept in dictionaries over the keys.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("ParentMap", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static ParentMapForest<string> ParentMap(IEnumerable<string> keys) => new(keys);

    /// <summary>The member lists, merged smaller into larger.</summary>
    /// <param name="keys">The keys in the universe.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("MemberLists", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static MemberListPartition<string> MemberLists(IEnumerable<string> keys) => new(keys);
}
