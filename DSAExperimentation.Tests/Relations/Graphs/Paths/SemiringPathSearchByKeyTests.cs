using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Paths;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Tests.Relations.Graphs.Fixtures;
using IntEdges = DSAExperimentation.Relations.Graphs.ListEdges<int, int>;
using StringEdges = DSAExperimentation.Relations.Graphs.ListEdges<string, int>;
using IntGraph = DSAExperimentation.Relations.Graphs.Adjacency.WeightedAdjacencyArray<int>;

namespace DSAExperimentation.Tests.Relations.Graphs.Paths;

// The semiring search's frontier as a strategy surface (program S, S2): written once against
// IIndexedPriorityQueue and a keying, it runs over a dense universe with IndexedHeap, as before, and keyed
// by the vertices themselves with ComposedIndexedHeap on hashed maps, for vertices with no dense numbering.
// On random graphs, the same graph read with string vertices finds, under min-plus and max-min, exactly the
// values the dense search finds; a frontier that already holds a key is refused. The dense frontier form
// (S7) runs keyed by the universe's index over a ComposedIndexedHeap on stamped dense maps, with the same
// frontier and a stamped best-value map reused for every graph, and finds the same values again; it too
// refuses a frontier that already holds a key.
public sealed partial class SemiringPathSearchByKeyTests
{
    private const int VertexCount = 25;
    private const int EdgeCount = 70;
    private const int MaxWeight = 20;
    private const int Graphs = 40;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void KeyedByStringVertices_FindsWhatTheDenseSearchFinds_UnderMinPlus() =>
        AssertAgrees<MinPlus<int>>();

    [Fact]
    public void KeyedByStringVertices_FindsWhatTheDenseSearchFinds_UnderMaxMin() =>
        AssertAgrees<MaxMin<int>>();

    [Fact]
    public void DenseKeyedOverStampedMaps_FindsWhatTheClosedDenseSearchFinds_UnderMinPlus() =>
        AssertDenseFrontierAgrees<MinPlus<int>>();

    [Fact]
    public void DenseKeyedOverStampedMaps_FindsWhatTheClosedDenseSearchFinds_UnderMaxMin() =>
        AssertDenseFrontierAgrees<MaxMin<int>>();

    [Fact]
    public void AFrontierHoldingAKey_IsRefused()
    {
        // A key the search would never push itself, so only the emptiness check can refuse the frontier.
        var frontier = Frontier<MinPlus<int>>();
        frontier.Push("v1", 0);

        Assert.Throws<ArgumentException>(() =>
            SemiringPathSearch.FromSourceByKey<MinPlus<int>, NamedGraph, string, StringEdges, int, ComposedIndexedHeap<string, int, SemiringOrder<MinPlus<int>, int>, BinaryHeapIndex, GrowableIndexedBuffer<(string Key, int Priority)>, HashVertexMap<string, int>, HoleSift>, HashVertexMap<string, int>>(
                new NamedGraph([[], []]), "v0", frontier, new HashVertexMap<string, int>()));
    }

    [Fact]
    public void ADenseFrontierHoldingAKey_IsRefused()
    {
        // The graph has no edges, so the search would never push the held key itself.
        var frontier = new ComposedIndexedHeap<int, int, SemiringOrder<MinPlus<int>, int>, BinaryHeapIndex, GrowableIndexedBuffer<(int Key, int Priority)>, HashVertexMap<int, int>, HoleSift>(
            default, new(), new());
        frontier.Push(1, 0);
        var edgeless = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        Assert.Throws<ArgumentException>(() =>
            SemiringPathSearch.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int,
                ComposedIndexedHeap<int, int, SemiringOrder<MinPlus<int>, int>, BinaryHeapIndex, GrowableIndexedBuffer<(int Key, int Priority)>, HashVertexMap<int, int>, HoleSift>,
                HashVertexMap<int, int>>(new IntGraph(edgeless), Universe, 0, frontier, new HashVertexMap<int, int>()));
    }

    private static void AssertAgrees<TSemiring>()
        where TSemiring : struct, ISelectiveSemiring<int>
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < Graphs; graph++)
        {
            var adjacency = RandomGraph(random);
            var source = random.Next(VertexCount);
            var dense = SemiringPathSearch.FromSource<TSemiring, IntGraph, ArrayVertices<int>, int, IntEdges, int>(new IntGraph(adjacency), Universe, source);
            var keyed = new HashVertexMap<string, int>();

            SemiringPathSearch.FromSourceByKey<TSemiring, NamedGraph, string, StringEdges, int, ComposedIndexedHeap<string, int, SemiringOrder<TSemiring, int>, BinaryHeapIndex, GrowableIndexedBuffer<(string Key, int Priority)>, HashVertexMap<string, int>, HoleSift>, HashVertexMap<string, int>>(
                new NamedGraph(adjacency), Name(source), Frontier<TSemiring>(), keyed);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(dense.TryGetValue(vertex, out var expected), keyed.TryGetValue(Name(vertex), out var actual));
                Assert.Equal(expected, actual);
            }
        }
    }

    private static void AssertDenseFrontierAgrees<TSemiring>()
        where TSemiring : struct, ISelectiveSemiring<int>
    {
        var random = new Random(Seed + 1);
        var frontier = new ComposedIndexedHeap<int, int, SemiringOrder<TSemiring, int>, BinaryHeapIndex, GrowableIndexedBuffer<(int Key, int Priority)>,
            StampedDenseVertexMap<int, int, ArrayVertices<int>>, SwapSift>(
            default, new(), new(Universe));
        var best = new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe);

        for (var graph = 0; graph < Graphs; graph++)
        {
            var adjacency = RandomGraph(random);
            var source = random.Next(VertexCount);
            var closed = SemiringPathSearch.FromSource<TSemiring, IntGraph, ArrayVertices<int>, int, IntEdges, int>(new IntGraph(adjacency), Universe, source);
            best.Clear();

            SemiringPathSearch.FromSource<TSemiring, IntGraph, ArrayVertices<int>, int, IntEdges, int,
                ComposedIndexedHeap<int, int, SemiringOrder<TSemiring, int>, BinaryHeapIndex, GrowableIndexedBuffer<(int Key, int Priority)>,
                    StampedDenseVertexMap<int, int, ArrayVertices<int>>, SwapSift>,
                StampedDenseVertexMap<int, int, ArrayVertices<int>>>(new IntGraph(adjacency), Universe, source, frontier, best);

            Assert.Equal(0, frontier.Count);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(closed.TryGetValue(vertex, out var expected), best.TryGetValue(vertex, out var actual));
                Assert.Equal(expected, actual);
            }
        }
    }

    private static ComposedIndexedHeap<string, int, SemiringOrder<TSemiring, int>, BinaryHeapIndex, GrowableIndexedBuffer<(string Key, int Priority)>, HashVertexMap<string, int>, HoleSift> Frontier<TSemiring>()
        where TSemiring : struct, ISelectiveSemiring<int> =>
        new(default, new(), new());

    private static string Name(int vertex) => $"v{vertex}";

    private static List<(int Weight, int Target)>[] RandomGraph(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int, int)>()).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(1, MaxWeight), random.Next(VertexCount)));
        }

        return adjacency;
    }


    // The same adjacency read with string vertices, so no dense numbering is available to the search.
    private readonly struct NamedGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<string, StringEdges, int>
    {
        public StringEdges Successors(string vertex) =>
            new([.. adjacency[int.Parse(vertex[1..])].Select(edge => (edge.Weight, Name(edge.Target)))]);
    }
}
