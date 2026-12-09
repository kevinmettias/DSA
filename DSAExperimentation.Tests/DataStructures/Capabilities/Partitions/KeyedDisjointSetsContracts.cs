using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Partitions;

// The keyed disjoint sets' configurations, each running KeyedDisjointSetsContractTests (program S), from most
// general to hard-coded: the indexed partition over the reachability partition behind a scanned list, over quick-find
// behind a sorted array, and over the forest and DisjointSet behind the BCL dictionary; the composition of the
// chained hash map and DisjointSet; the forest kept in dictionaries over the keys; and the member lists.
public static partial class KeyedDisjointSetsContracts
{
    /// <summary>The reachability partition, its keys numbered by an association list.</summary>
    public sealed class IndexedReachability : KeyedDisjointSetsContractTests<IndexedDisjointSets<string, AssociationList<string, int>, ReachabilityPartition>>
    {
        protected override IndexedDisjointSets<string, AssociationList<string, int>, ReachabilityPartition> Create(IEnumerable<string> keys) =>
            new(keys, new(), count => new(count));
    }

    /// <summary>Quick-find, its keys numbered by a sorted array.</summary>
    public sealed class IndexedQuickFind : KeyedDisjointSetsContractTests<IndexedDisjointSets<string, SortedArrayMap<string, int>, QuickFind>>
    {
        protected override IndexedDisjointSets<string, SortedArrayMap<string, int>, QuickFind> Create(IEnumerable<string> keys) =>
            new(keys, new(), count => new(count));
    }

    /// <summary>The forest under size and path halving, its keys numbered by the BCL dictionary.</summary>
    public sealed class IndexedForest : KeyedDisjointSetsContractTests<IndexedDisjointSets<string, HashVertexMap<string, int>, UnionFindForest<LinkBySize, PathHalving>>>
    {
        protected override IndexedDisjointSets<string, HashVertexMap<string, int>, UnionFindForest<LinkBySize, PathHalving>> Create(IEnumerable<string> keys) =>
            new(keys, new(), count => new(count));
    }

    /// <summary>DisjointSet, its keys numbered by the BCL dictionary.</summary>
    public sealed class IndexedDisjointSet : KeyedDisjointSetsContractTests<IndexedDisjointSets<string, HashVertexMap<string, int>, DisjointSet>>
    {
        protected override IndexedDisjointSets<string, HashVertexMap<string, int>, DisjointSet> Create(IEnumerable<string> keys) =>
            new(keys, new(), count => new(count));
    }

    /// <summary>The chained hash map and DisjointSet, composed by hand.</summary>
    public sealed class Composed : KeyedDisjointSetsContractTests<KeyedDisjointSet<string>>
    {
        protected override KeyedDisjointSet<string> Create(IEnumerable<string> keys) => new(keys);
    }

    /// <summary>The forest kept in dictionaries over the keys.</summary>
    public sealed class ParentMap : KeyedDisjointSetsContractTests<ParentMapForest<string>>
    {
        protected override ParentMapForest<string> Create(IEnumerable<string> keys) => new(keys);
    }

    /// <summary>The member lists, merged smaller into larger.</summary>
    public sealed class MemberLists : KeyedDisjointSetsContractTests<MemberListPartition<string>>
    {
        protected override MemberListPartition<string> Create(IEnumerable<string> keys) => new(keys);
    }
}
