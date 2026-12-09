using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Partitions;

// The disjoint sets' configurations, each running DisjointSetsContractTests (program S), from most general to
// hard-coded: the reachability partition over a growing graph; the union-find forest under the standard pair and
// under the pairs that weaken one dimension or both; the forest in one array, its roots holding their sizes;
// quick-find; and DisjointSet.
public static partial class DisjointSetsContracts
{
    /// <summary>The components of the graph of unions.</summary>
    public sealed class Reachability : DisjointSetsContractTests<ReachabilityPartition>
    {
        protected override ReachabilityPartition Create(int count) => new(count);
    }

    /// <summary>The forest under rank and full compression, DisjointSet's pair composed.</summary>
    public sealed class ForestByRankFullyCompressed : DisjointSetsContractTests<UnionFindForest<LinkByRank, FullCompression>>
    {
        protected override UnionFindForest<LinkByRank, FullCompression> Create(int count) => new(count);
    }

    /// <summary>The forest under size and path halving.</summary>
    public sealed class ForestBySizeHalved : DisjointSetsContractTests<UnionFindForest<LinkBySize, PathHalving>>
    {
        protected override UnionFindForest<LinkBySize, PathHalving> Create(int count) => new(count);
    }

    /// <summary>The forest under size and full compression, the one-array forest's pair composed.</summary>
    public sealed class ForestBySizeFullyCompressed : DisjointSetsContractTests<UnionFindForest<LinkBySize, FullCompression>>
    {
        protected override UnionFindForest<LinkBySize, FullCompression> Create(int count) => new(count);
    }

    /// <summary>The forest under rank with no compression.</summary>
    public sealed class ForestByRankUncompressed : DisjointSetsContractTests<UnionFindForest<LinkByRank, NoCompression>>
    {
        protected override UnionFindForest<LinkByRank, NoCompression> Create(int count) => new(count);
    }

    /// <summary>The forest linked naively with no compression, the weakest pair.</summary>
    public sealed class ForestNaiveUncompressed : DisjointSetsContractTests<UnionFindForest<LinkNaively, NoCompression>>
    {
        protected override UnionFindForest<LinkNaively, NoCompression> Create(int count) => new(count);
    }

    /// <summary>Size and full compression in one array, each root holding its negated size.</summary>
    public sealed class SignedSizes : DisjointSetsContractTests<SignedSizeForest>
    {
        protected override SignedSizeForest Create(int count) => new(count);
    }

    /// <summary>Every element labelled with its set.</summary>
    public sealed class QuickFindLabels : DisjointSetsContractTests<QuickFind>
    {
        protected override QuickFind Create(int count) => new(count);
    }

    /// <summary>The hard-coded rank-and-compression forest.</summary>
    public sealed class Dedicated : DisjointSetsContractTests<DisjointSet>
    {
        protected override DisjointSet Create(int count) => new(count);
    }
}
