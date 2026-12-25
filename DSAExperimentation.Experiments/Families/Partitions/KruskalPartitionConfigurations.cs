using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Connectivity;
using DSAExperimentation.Relations.Graphs.MinimumSpanningTrees;

namespace DSAExperimentation.Experiments.Families.Partitions;

// The Kruskal partition experiment (program S; phase 5): Kruskal over one compressed weighted graph with its
// partition a strategy - the hard-coded DisjointSet (the baseline), the union-find forest under size and halving and
// under naive linking with no compression, the forest in one array with its roots holding signed sizes, quick-find
// and the reachability partition. The experiment has no generic contract suite of its own; its harness tests hold the
// arms to one another, so its configurations are admitted to the benchmark alone.
/// <summary>The Kruskal partition family's configurations and their forest strategies.</summary>
[Family(typeof(KruskalPartitionConfigurations.IKruskalPartitionStrategy<>), Benchmark = "KruskalPartitionBenchmarks")]
public static class KruskalPartitionConfigurations
{
    private const string NoLawSuite = "the Kruskal partition experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A Kruskal partition strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IKruskalPartitionStrategy<TSelf>
        where TSelf : struct, IKruskalPartitionStrategy<TSelf>
    {
        /// <summary>Runs Kruskal over the graph with this partition.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="graph">The weighted graph's compressed runs.</param>
        /// <param name="vertexCount">How many vertices the graph has.</param>
        /// <returns>The minimum spanning forest's edges.</returns>
        static abstract List<(int A, int B, int Weight)> Forest(TSelf strategy, CompressedWeightedGraph<int> graph, int vertexCount);
    }

    /// <summary>The hard-coded DisjointSet, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("StandardDisjointSet", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static StandardDisjointSetStrategy StandardDisjointSet() => default;

    /// <summary>The forest under size and path halving.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ForestBySizeHalved", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ForestBySizeHalvedStrategy ForestBySizeHalved() => default;

    /// <summary>The forest linked naively with no compression.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ForestNaiveUncompressed", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ForestNaiveUncompressedStrategy ForestNaiveUncompressed() => default;

    /// <summary>The forest in one array, its roots holding signed sizes.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("SignedSizes", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static SignedSizesStrategy SignedSizes() => default;

    /// <summary>Every element labelled with its set.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("QuickFindLabels", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static QuickFindLabelsStrategy QuickFindLabels() => default;

    /// <summary>The reachability partition over a growing graph.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Reachability", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ReachabilityStrategy Reachability() => default;

    /// <summary>The standard DisjointSet strategy.</summary>
    public readonly struct StandardDisjointSetStrategy : IKruskalPartitionStrategy<StandardDisjointSetStrategy>
    {
        /// <inheritdoc/>
        public static List<(int A, int B, int Weight)> Forest(StandardDisjointSetStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int>(
                new(graph), new(vertexCount));
    }

    /// <summary>The forest-by-size-halved strategy.</summary>
    public readonly struct ForestBySizeHalvedStrategy : IKruskalPartitionStrategy<ForestBySizeHalvedStrategy>
    {
        /// <inheritdoc/>
        public static List<(int A, int B, int Weight)> Forest(ForestBySizeHalvedStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, UnionFindForest<LinkBySize, PathHalving>>(
                new(graph), new(vertexCount), new UnionFindForest<LinkBySize, PathHalving>(vertexCount));
    }

    /// <summary>The naive forest strategy.</summary>
    public readonly struct ForestNaiveUncompressedStrategy : IKruskalPartitionStrategy<ForestNaiveUncompressedStrategy>
    {
        /// <inheritdoc/>
        public static List<(int A, int B, int Weight)> Forest(ForestNaiveUncompressedStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, UnionFindForest<LinkNaively, NoCompression>>(
                new(graph), new(vertexCount), new UnionFindForest<LinkNaively, NoCompression>(vertexCount));
    }

    /// <summary>The signed-sizes forest strategy.</summary>
    public readonly struct SignedSizesStrategy : IKruskalPartitionStrategy<SignedSizesStrategy>
    {
        /// <inheritdoc/>
        public static List<(int A, int B, int Weight)> Forest(SignedSizesStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, SignedSizeForest>(
                new(graph), new(vertexCount), new SignedSizeForest(vertexCount));
    }

    /// <summary>The quick-find strategy.</summary>
    public readonly struct QuickFindLabelsStrategy : IKruskalPartitionStrategy<QuickFindLabelsStrategy>
    {
        /// <inheritdoc/>
        public static List<(int A, int B, int Weight)> Forest(QuickFindLabelsStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, QuickFind>(
                new(graph), new(vertexCount), new QuickFind(vertexCount));
    }

    /// <summary>The reachability strategy.</summary>
    public readonly struct ReachabilityStrategy : IKruskalPartitionStrategy<ReachabilityStrategy>
    {
        /// <inheritdoc/>
        public static List<(int A, int B, int Weight)> Forest(ReachabilityStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, ReachabilityPartition>(
                new(graph), new(vertexCount), new ReachabilityPartition(vertexCount));
    }
}
