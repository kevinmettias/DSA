using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

// The decrease-key frontier experiment (program S; ARCHITECTURE 21.10): Dijkstra by decrease-key over one seeded graph, sparse and dense, with every
// dense-key implementation of IIndexedPriorityQueue as its frontier - the binary IndexedHeap (the baseline), the
// general tree heap over the binary shape, so the injection's cost is a row of its own, and over 4-ary and 16-ary
// shapes, and the scanned queue, the textbook O(V^2) frontier. The graph and the algorithm are fixed; only the frontier
// changes. The experiment has no generic contract suite of its own; its harness tests hold every frontier to the
// binary indexed heap's answer, so its configurations are admitted to the benchmark alone.
/// <summary>The decrease-key frontier family's configurations and their frontier strategies.</summary>
[Family(typeof(DecreaseKeyFrontierConfigurations.IDecreaseKeyFrontierStrategy<>), Benchmark = "DecreaseKeyFrontierBenchmarks")]
public static class DecreaseKeyFrontierConfigurations
{
    private const string NoLawSuite = "the decrease-key frontier experiment has no generic law suite; its harness tests hold every frontier to the binary indexed heap's answer";
    private const int FourAry = 4;
    private const int SixteenAry = 16;

    /// <summary>A decrease-key frontier strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IDecreaseKeyFrontierStrategy<TSelf>
        where TSelf : struct, IDecreaseKeyFrontierStrategy<TSelf>
    {
        /// <summary>Runs Dijkstra over the graph with this frontier and sums the reached distances.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="graph">The weighted graph's compressed runs.</param>
        /// <param name="vertexCount">How many vertices the graph has.</param>
        /// <returns>The sum of every reached vertex's distance.</returns>
        static abstract long Total(TSelf strategy, CompressedWeightedGraph<int> graph, int vertexCount);
    }

    /// <summary>The dedicated binary indexed heap frontier, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("BinaryIndexedHeap", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static BinaryIndexedHeapStrategy BinaryIndexedHeap() => default;

    /// <summary>The general tree heap over the binary shape frontier.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("TreeHeapBinary", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static TreeHeapBinaryStrategy TreeHeapBinary() => default;

    /// <summary>The general tree heap over the 4-ary shape frontier.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("TreeHeapFourAry", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static TreeHeapFourAryStrategy TreeHeapFourAry() => default;

    /// <summary>The general tree heap over the 16-ary shape frontier.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("TreeHeapSixteenAry", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static TreeHeapSixteenAryStrategy TreeHeapSixteenAry() => default;

    /// <summary>The scanned queue frontier.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Scan", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ScanStrategy Scan() => default;

    /// <summary>The dedicated binary indexed heap strategy.</summary>
    public readonly struct BinaryIndexedHeapStrategy : IDecreaseKeyFrontierStrategy<BinaryIndexedHeapStrategy>
    {
        /// <inheritdoc/>
        public static long Total(BinaryIndexedHeapStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            DistanceTotal(graph, vertexCount, new IndexedHeap<int, MinHeapOrder<int>>(vertexCount));
    }

    /// <summary>The tree heap over the binary shape strategy.</summary>
    public readonly struct TreeHeapBinaryStrategy : IDecreaseKeyFrontierStrategy<TreeHeapBinaryStrategy>
    {
        /// <inheritdoc/>
        public static long Total(TreeHeapBinaryStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            DistanceTotal(graph, vertexCount, Composed<BinaryHeapIndex>(vertexCount, default));
    }

    /// <summary>The tree heap over the 4-ary shape strategy.</summary>
    public readonly struct TreeHeapFourAryStrategy : IDecreaseKeyFrontierStrategy<TreeHeapFourAryStrategy>
    {
        /// <inheritdoc/>
        public static long Total(TreeHeapFourAryStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            DistanceTotal(graph, vertexCount, Composed<DaryHeapIndex>(vertexCount, new(FourAry)));
    }

    /// <summary>The tree heap over the 16-ary shape strategy.</summary>
    public readonly struct TreeHeapSixteenAryStrategy : IDecreaseKeyFrontierStrategy<TreeHeapSixteenAryStrategy>
    {
        /// <inheritdoc/>
        public static long Total(TreeHeapSixteenAryStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            DistanceTotal(graph, vertexCount, Composed<DaryHeapIndex>(vertexCount, new(SixteenAry)));
    }

    /// <summary>The scanned queue strategy.</summary>
    public readonly struct ScanStrategy : IDecreaseKeyFrontierStrategy<ScanStrategy>
    {
        /// <inheritdoc/>
        public static long Total(ScanStrategy strategy, CompressedWeightedGraph<int> graph, int vertexCount) =>
            DistanceTotal(graph, vertexCount, new ScanIndexedQueue<int, int, MinHeapOrder<int>, FixedIndexedBuffer<(int Key, int Priority)>, DenseVertexMap<int, int, DenseRangeVertices>>(
                new(new (int, int)[vertexCount]), new(new(vertexCount))));
    }

    private static ComposedIndexedHeap<int, int, MinHeapOrder<int>, TTree, FixedIndexedBuffer<(int Key, int Priority)>, DenseVertexMap<int, int, DenseRangeVertices>, SwapSift>
        Composed<TTree>(int keys, TTree tree)
        where TTree : struct, ICompleteTreeIndex =>
        new(tree, new(new (int, int)[keys]), new(new(keys)));

    // Dijkstra from vertex 0 with the given frontier, every reached vertex's distance summed.
    private static long DistanceTotal<TFrontier>(CompressedWeightedGraph<int> graph, int vertexCount, TFrontier frontier)
        where TFrontier : class, IIndexedPriorityQueue<int, int, MinHeapOrder<int>>
    {
        var distances = ShortestPath.DijkstraByDecreaseKey<CompressedWeightedSuccessors<int>, DenseRangeVertices, int, CompressedWeightedEdges<int>, int, TFrontier>(
            new(graph), new(vertexCount), 0, frontier);
        var total = 0L;

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            if (distances.TryGetValue(vertex, out var distance))
            {
                total += distance;
            }
        }

        return total;
    }
}
