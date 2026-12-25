using DSAExperimentation.Algorithms.Graphs.Paths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;
using StampedBest = DSAExperimentation.DataStructures.Graphs.Properties.StampedDenseVertexMap<
    int, int, DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.ArrayVertices<int>>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Paths;

// The semiring search's workspace overload (round 9, I3): one indexed heap sized for the universe and one
// stamped map, allocated once, serve a search from every vertex - the map cleared in O(1) between them -
// and each search's values are the allocating overload's. The heap is a fixed bound, so once warm the
// searches allocate nothing. A search that throws (a checked sum the type cannot hold) leaves the
// workspace unspecified, and clearing both pieces makes it serve again. A frontier that holds keys, or
// is too small for the universe, is refused.
public sealed class SemiringPathSearchWorkspaceTests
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
        var graph = new IntGraph(RandomGraph(new Random(Seed)));
        var frontier = new IndexedHeap<int, SemiringOrder<MinPlus<int>, int>>(VertexCount);
        var best = new StampedBest(Universe);

        for (var source = 0; source < VertexCount; source++)
        {
            best.Clear();
            Search<MinPlus<int>>(graph, source, frontier, best);

            var expected = SemiringPathSearch.FromSource<MinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(graph, Universe, source);

            Assert.Equal(0, frontier.Count);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(expected.TryGetValue(vertex, out var want), best.TryGetValue(vertex, out var got));
                Assert.Equal(want, got);
            }
        }
    }

    [Fact]
    public void OnceWarm_SearchesAllocateNothing()
    {
        var graph = new IntGraph(RandomGraph(new Random(Seed)));
        var frontier = new IndexedHeap<int, SemiringOrder<MinPlus<int>, int>>(VertexCount);
        var best = new StampedBest(Universe);
        Search<MinPlus<int>>(graph, 0, frontier, best);

        // The least of three warmed batches: the best observed steady state, not a proof of none (ARCHITECTURE
        // 21.5). An allocation in every run fails it; one that recurs only now and then can hide in the least
        // batch. Batching absorbs one-off noise seen in the parallel suite, plausibly a tiered-JIT recompilation.
        var least = long.MaxValue;

        for (var batch = 0; batch < MeasuredBatches; batch++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();

            for (var source = 0; source < VertexCount; source++)
            {
                best.Clear();
                Search<MinPlus<int>>(graph, source, frontier, best);
            }

            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
        }

        Assert.True(least < AllocationAllowanceBytes);
    }

    // 0 to 1 and 0 to 2 near the maximum, then 2 to 3 at ten: the checked sum throws mid-search, with
    // vertex 1 left on the heap. Cleared, the same workspace answers the next search exactly.
    [Fact]
    public void AWorkspaceASearchThrewIn_ServesAgainOnceCleared()
    {
        var universe = new ArrayVertices<int>([0, 1, 2, 3]);
        var overflowing = new IntGraph([[(int.MaxValue - 1, 1), (int.MaxValue - 2, 2)], [], [(10, 3)], []]);
        var safe = new IntGraph([[(1, 1)], [(2, 2)], [(3, 3)], []]);
        var frontier = new IndexedHeap<int, SemiringOrder<CheckedMinPlus<int>, int>>(universe.Count);
        var best = new StampedBest(universe);

        Assert.Throws<OverflowException>(() =>
            SemiringPathSearch.FromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int, StampedBest>(
                overflowing, universe, 0, frontier, best));
        Assert.Equal(1, frontier.Count);

        frontier.Clear();
        best.Clear();
        SemiringPathSearch.FromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int, StampedBest>(
            safe, universe, 0, frontier, best);

        Assert.Equal([0, 1, 3, 6], Enumerable.Range(0, 4).Select(vertex => best.TryGetValue(vertex, out var value) ? value : -1));
        Assert.Equal(0, frontier.Count);
    }

    [Fact]
    public void AFrontierThatHoldsKeysOrIsTooSmall_IsRefused()
    {
        var graph = new IntGraph(RandomGraph(new Random(Seed)));
        var holding = new IndexedHeap<int, SemiringOrder<MinPlus<int>, int>>(VertexCount);
        holding.Push(0, 0);

        Assert.Throws<ArgumentException>(() => Search<MinPlus<int>>(graph, 0, holding, new StampedBest(Universe)));
        Assert.Throws<ArgumentException>(() =>
            Search<MinPlus<int>>(graph, 0, new IndexedHeap<int, SemiringOrder<MinPlus<int>, int>>(VertexCount - 1), new StampedBest(Universe)));
    }

    private static void Search<TSemiring>(IntGraph graph, int source, IndexedHeap<int, SemiringOrder<TSemiring, int>> frontier, StampedBest best)
        where TSemiring : struct, ISelectiveSemiring<int>
        => SemiringPathSearch.FromSource<TSemiring, IntGraph, ArrayVertices<int>, int, IntEdges, int, StampedBest>(
            graph, Universe, source, frontier, best);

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
