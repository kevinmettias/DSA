using DSAExperimentation.Algorithms.Graphs.MinimumSpanningTrees;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The weighted graph representation matrix (program S; ARCHITECTURE 21.10): one seeded undirected weighted graph
// reached as the adjacency array of lists and as the compressed runs, under Kruskal and Prim. The algorithm and its
// answer are held constant within each pair; only how an edge is reached changes. The experiment has no generic
// contract suite of its own; its harness tests hold the pairs to one answer, so its configurations are admitted to
// the benchmark alone.
/// <summary>The weighted representation matrix's configurations and their measured cells.</summary>
[Family(typeof(WeightedRepresentationConfigurations.IWeightedRepresentationStrategy<>), Benchmark = "WeightedRepresentationBenchmarks")]
public static class WeightedRepresentationConfigurations
{
    private const string NoLawSuite = "the weighted representation matrix has no generic law suite; its harness tests hold the pairs to one answer";

    /// <summary>A cell of the weighted representation matrix.</summary>
    /// <typeparam name="TSelf">The cell type itself.</typeparam>
    public interface IWeightedRepresentationStrategy<TSelf>
        where TSelf : struct, IWeightedRepresentationStrategy<TSelf>
    {
        /// <summary>Runs the algorithm over the representation and returns the forest's total weight.</summary>
        /// <param name="strategy">The cell value.</param>
        /// <param name="adjacency">The graph as lists of weighted out-edges.</param>
        /// <param name="compressed">The graph as compressed weighted runs.</param>
        /// <param name="vertexCount">How many vertices the graph has.</param>
        /// <returns>The minimum spanning forest's total weight.</returns>
        static abstract int Total(
            TSelf strategy,
            List<(int Weight, int Target)>[] adjacency,
            CompressedWeightedGraph<int> compressed,
            int vertexCount);
    }

    /// <summary>Kruskal over the adjacency array of lists, the matrix's baseline.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("KruskalOverAdjacencyArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static KruskalOverAdjacencyArrayStrategy KruskalOverAdjacencyArray() => default;

    /// <summary>Kruskal over the compressed runs.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("KruskalOverCompressed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static KruskalOverCompressedStrategy KruskalOverCompressed() => default;

    /// <summary>Prim over the adjacency array of lists.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("PrimOverAdjacencyArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PrimOverAdjacencyArrayStrategy PrimOverAdjacencyArray() => default;

    /// <summary>Prim over the compressed runs.</summary>
    /// <returns>The cell value.</returns>
    [Configuration("PrimOverCompressed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PrimOverCompressedStrategy PrimOverCompressed() => default;

    /// <summary>Kruskal over the adjacency array of lists strategy.</summary>
    public readonly struct KruskalOverAdjacencyArrayStrategy : IWeightedRepresentationStrategy<KruskalOverAdjacencyArrayStrategy>
    {
        /// <inheritdoc/>
        public static int Total(
            KruskalOverAdjacencyArrayStrategy strategy,
            List<(int Weight, int Target)>[] adjacency,
            CompressedWeightedGraph<int> compressed,
            int vertexCount) =>
            TotalWeight(MinimumSpanningTree.KruskalDense<WeightedAdjacencyArray<int>, DenseRangeVertices, int, ListEdges<int, int>, int>(
                new(adjacency), new(vertexCount)));
    }

    /// <summary>Kruskal over the compressed runs strategy.</summary>
    public readonly struct KruskalOverCompressedStrategy : IWeightedRepresentationStrategy<KruskalOverCompressedStrategy>
    {
        /// <inheritdoc/>
        public static int Total(
            KruskalOverCompressedStrategy strategy,
            List<(int Weight, int Target)>[] adjacency,
            CompressedWeightedGraph<int> compressed,
            int vertexCount) =>
            TotalWeight(MinimumSpanningTree.KruskalDense<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int>(
                new(compressed), new(vertexCount)));
    }

    /// <summary>Prim over the adjacency array of lists strategy.</summary>
    public readonly struct PrimOverAdjacencyArrayStrategy : IWeightedRepresentationStrategy<PrimOverAdjacencyArrayStrategy>
    {
        /// <inheritdoc/>
        public static int Total(
            PrimOverAdjacencyArrayStrategy strategy,
            List<(int Weight, int Target)>[] adjacency,
            CompressedWeightedGraph<int> compressed,
            int vertexCount) =>
            TotalWeight(MinimumSpanningTree.Prim<WeightedAdjacencyArray<int>, DenseRangeVertices, int, ListEdges<int, int>, int>(
                new(adjacency), new(vertexCount)));
    }

    /// <summary>Prim over the compressed runs strategy.</summary>
    public readonly struct PrimOverCompressedStrategy : IWeightedRepresentationStrategy<PrimOverCompressedStrategy>
    {
        /// <inheritdoc/>
        public static int Total(
            PrimOverCompressedStrategy strategy,
            List<(int Weight, int Target)>[] adjacency,
            CompressedWeightedGraph<int> compressed,
            int vertexCount) =>
            TotalWeight(MinimumSpanningTree.Prim<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int>(
                new(compressed), new(vertexCount)));
    }

    private static int TotalWeight(List<(int A, int B, int Weight)> forest) => forest.Sum(edge => edge.Weight);
}
