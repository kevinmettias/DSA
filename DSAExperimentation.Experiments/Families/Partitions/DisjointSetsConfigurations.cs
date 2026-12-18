using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Partitions;

// The disjoint sets (program S; phase 5): the reachability partition, the union-find forest under policy pairs from
// rank-and-full-compression to naive links with no compression, the array forest, quick-find and DisjointSet, each
// running DisjointSetsContractTests. Their benchmark compares a direct DisjointSet arm beside the contract arms, so
// this family declares its law configurations only.
/// <summary>The disjoint set family's configurations.</summary>
[Family(typeof(IDisjointSets), LawSuite = "DisjointSetsContractTests")]
public static class DisjointSetsConfigurations
{
    /// <summary>The components of the graph of unions.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("Reachability", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static ReachabilityPartition Reachability(int count) => new(count);

    /// <summary>The forest under rank and full compression.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("ForestByRankFullyCompressed", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static UnionFindForest<LinkByRank, FullCompression> ForestByRankFullyCompressed(int count) => new(count);

    /// <summary>The forest under size and path halving.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("ForestBySizeHalved", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static UnionFindForest<LinkBySize, PathHalving> ForestBySizeHalved(int count) => new(count);

    /// <summary>The forest under size and full compression.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("ForestBySizeFullyCompressed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static UnionFindForest<LinkBySize, FullCompression> ForestBySizeFullyCompressed(int count) => new(count);

    /// <summary>The forest under rank with no compression.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("ForestByRankUncompressed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static UnionFindForest<LinkByRank, NoCompression> ForestByRankUncompressed(int count) => new(count);

    /// <summary>The forest linked naively with no compression.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("ForestNaiveUncompressed", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified)]
    public static UnionFindForest<LinkNaively, NoCompression> ForestNaiveUncompressed(int count) => new(count);

    /// <summary>The forest in one array, its roots holding negated sizes.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("SignedSizes", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static SignedSizeForest SignedSizes(int count) => new(count);

    /// <summary>Every element labelled with its set.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("QuickFindLabels", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified)]
    public static QuickFind QuickFindLabels(int count) => new(count);

    /// <summary>The hard-coded rank-and-compression forest.</summary>
    /// <param name="count">How many elements the universe holds.</param>
    /// <returns>An empty partition.</returns>
    [Configuration("Dedicated", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static DisjointSet Dedicated(int count) => new(count);
}
