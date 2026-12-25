using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;
using FixedFrontier = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps.DaryHeap<
    (int Node, int Priority), DSAExperimentation.DataStructures.Graphs.ShortestPaths.ByPriorityOrder<int, int>,
    DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.BinaryHeapIndex,
    DSAExperimentation.DataStructures.Sequences.Arrays.FixedIndexedBuffer<(int Node, int Priority)>>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// Dijkstra's workspace overload (round 8, H3): one frontier and one set of stamped maps, allocated once,
// serve a search from every vertex of a graph, cleared in O(1) between searches. Each search's distances
// equal the allocating overload's, each recorded predecessor lies on a shortest path, and a frontier that
// does not start empty is refused, as the workspace rule requires. Bounded (round 9, I3): over a frontier
// on a fixed caller array the searches allocate nothing once warm, and a bound too small refuses a push.
public sealed class ShortestPathWorkspaceTests
{
    private const int VertexCount = 30;
    private const int EdgeCount = 90;
    private const int MaxWeight = 9;
    private const int Seed = 2026;
    private const int AllocationAllowanceBytes = 1024;
    private const int MeasuredBatches = 3;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void OneWorkspace_ServesASearchFromEveryVertex()
    {
        var adjacency = RandomGraph(new Random(Seed));
        var graph = new IntGraph(adjacency);
        var frontier = new Heap<(int Node, int Priority), ByPriorityOrder<int, int>>();
        var distances = new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe);
        var settled = new StampedDenseVertexSet<int, ArrayVertices<int>>(Universe);
        var predecessors = new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe);

        for (var source = 0; source < VertexCount; source++)
        {
            distances.Clear();
            settled.Clear();
            predecessors.Clear();

            ShortestPath.Dijkstra<IntGraph, int, IntEdges, int,
                Heap<(int Node, int Priority), ByPriorityOrder<int, int>>,
                StampedDenseVertexMap<int, int, ArrayVertices<int>>,
                StampedDenseVertexSet<int, ArrayVertices<int>>,
                StampedDenseVertexMap<int, int, ArrayVertices<int>>>(graph, source, frontier, distances, settled, predecessors);

            var expected = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(graph, source);

            Assert.Equal(0, frontier.Count);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(expected.TryGetValue(vertex, out var want), distances.TryGetValue(vertex, out var got));
                Assert.Equal(want, got);

                if (vertex != source && distances.TryGetValue(vertex, out var distance))
                {
                    Assert.True(predecessors.TryGetValue(vertex, out var predecessor));
                    Assert.True(distances.TryGetValue(predecessor, out var before));
                    Assert.Contains(adjacency[predecessor], edge => edge.Target == vertex && before + edge.Weight == distance);
                }
            }
        }
    }

    // Bounded execution (round 9, I3; the ledger's G5, option (c)): a search pushes once for the source and
    // at most once per relaxation, so a fixed array of one slot per edge plus one bounds every search; with
    // the stamped maps, once warm a search from every vertex allocates nothing. A one-slot array cannot
    // hold a source's two neighbours, and the push past it is refused.
    [Fact]
    public void AFixedFrontier_BoundsTheSearches_AndAllocatesNothingOnceWarm()
    {
        var adjacency = RandomGraph(new Random(Seed));
        var graph = new IntGraph(adjacency);
        var frontier = new FixedFrontier(new BinaryHeapIndex(), new FixedIndexedBuffer<(int Node, int Priority)>(new (int, int)[EdgeCount + 1]));
        var distances = new StampedDenseVertexMap<int, int, ArrayVertices<int>>(Universe);
        var settled = new StampedDenseVertexSet<int, ArrayVertices<int>>(Universe);
        Bounded(graph, 0, frontier, distances, settled);

        // The least of three warmed batches: the best observed steady state, not a proof of none (ARCHITECTURE
        // 21.5). An allocation in every run fails it; one that recurs only now and then can hide in the least
        // batch. Batching absorbs one-off noise seen in the parallel suite, plausibly a tiered-JIT recompilation.
        var least = long.MaxValue;

        for (var batch = 0; batch < MeasuredBatches; batch++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();

            for (var source = 0; source < VertexCount; source++)
            {
                distances.Clear();
                settled.Clear();
                Bounded(graph, source, frontier, distances, settled);
            }

            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
        }

        Assert.True(least < AllocationAllowanceBytes);

        var branching = Enumerable.Range(0, VertexCount)
            .First(vertex => adjacency[vertex].Select(edge => edge.Target).Where(target => target != vertex).Distinct().Count() >= 2);
        var oneSlot = new FixedFrontier(new BinaryHeapIndex(), new FixedIndexedBuffer<(int Node, int Priority)>(new (int, int)[1]));
        distances.Clear();
        settled.Clear();

        Assert.Throws<InvalidOperationException>(() => Bounded(graph, branching, oneSlot, distances, settled));
    }

    [Fact]
    public void AFrontierThatIsNotEmpty_IsRefused()
    {
        var frontier = new Heap<(int Node, int Priority), ByPriorityOrder<int, int>>();
        frontier.Push((0, 0));

        Assert.Throws<ArgumentException>(() => ShortestPath.Dijkstra<IntGraph, int, IntEdges, int,
            Heap<(int Node, int Priority), ByPriorityOrder<int, int>>,
            HashVertexMap<int, int>, HashVertexSet<int>, DiscardingVertexSink<int, int>>(
            new IntGraph([[]]), 0, frontier, new(), new(), default));
    }

    private static void Bounded(
        IntGraph graph, int source, FixedFrontier frontier,
        StampedDenseVertexMap<int, int, ArrayVertices<int>> distances, StampedDenseVertexSet<int, ArrayVertices<int>> settled)
        => ShortestPath.Dijkstra<IntGraph, int, IntEdges, int, FixedFrontier,
            StampedDenseVertexMap<int, int, ArrayVertices<int>>, StampedDenseVertexSet<int, ArrayVertices<int>>,
            DiscardingVertexSink<int, int>>(graph, source, frontier, distances, settled, default);

    private static List<(int Weight, int Target)>[] RandomGraph(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(MaxWeight + 1), random.Next(VertexCount)));
        }

        return adjacency;
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
