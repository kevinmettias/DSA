using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// Tarjan under bounded execution (C2's second consumer). With room enough, on random directed graphs, it
// numbers every vertex's component exactly as the recursive form drains them, under either frame cursor,
// and leaves both stacks and the on-stack set empty. Which stack runs out is reported, and they run out
// apart: a chain needs as many of each, but a hub with back edges keeps the component stack growing while
// the frames stay two deep. With stacks too small, every component written before the run stopped is a
// whole component of the graph. Over fixed buffers, dense maps and a dense sink a run allocates nothing.
public sealed class TarjanBoundedTests
{
    private const int Seed = 2026;
    private const int Graphs = 300;
    private const int MostVertices = 14;
    private const int Room = 64;
    private const int LargeGraph = 2000;
    private const int AllocationAllowance = 1024;

    [Fact]
    public void RandomGraphs_WithRoom_NumberComponentsAsTheRecursiveFormDrainsThem()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Graphs; trial++)
        {
            var (successors, universe) = RandomGraph(random);
            var expected = ComponentOf(StronglyConnectedComponents.TarjanDense<IntSuccessors, IndexVertices, int, ListChildren<int>>(successors, universe), universe.Count);

            AssertNumbersComponents<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(successors, universe, expected);
            AssertNumbersComponents<MaterializedFrameCursor<int, IntSuccessors, ListChildren<int>>>(successors, universe, expected);
        }
    }

    [Theory]
    [InlineData(2, Room, RunOutcome.FramesExhausted)]
    [InlineData(Room, 2, RunOutcome.WorkStackExhausted)]
    public void AChain_ReportsWhichStackRanOut(int frameCapacity, int componentCapacity, RunOutcome outcome)
    {
        var chain = new IntSuccessors([[1], [2], [3], []]);

        var run = Run<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(chain, new IndexVertices(4), frameCapacity, componentCapacity, out _, out _);

        Assert.Equal((outcome, 0), (run.Outcome, run.State));
    }

    // Vertex 0 with three children that each point back to it: one component of four. The frames never
    // hold more than two (0 and the child being walked), while all four wait on the component stack.
    [Fact]
    public void AHubWithBackEdges_OutgrowsTheComponentStackWhileTheFramesStayTwoDeep()
    {
        var hub = new IntSuccessors([[1, 2, 3], [0], [0], [0]]);

        var tight = Run<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(hub, new IndexVertices(4), 2, 3, out _, out _);
        var enough = Run<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(hub, new IndexVertices(4), 2, 4, out _, out _);

        Assert.Equal(RunOutcome.WorkStackExhausted, tight.Outcome);
        Assert.Equal((RunOutcome.Completed, 1), (enough.Outcome, enough.State));
    }

    [Fact]
    public void RandomGraphs_WithTooLittleRoom_WriteOnlyWholeComponents()
    {
        var random = new Random(Seed);
        var stopped = 0;

        for (var trial = 0; trial < Graphs; trial++)
        {
            var (successors, universe) = RandomGraph(random);
            var whole = StronglyConnectedComponents.TarjanDense<IntSuccessors, IndexVertices, int, ListChildren<int>>(successors, universe)
                .Select(component => component.Order().ToArray()).ToList();

            var run = Run<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(
                successors, universe, random.Next(1, 4), random.Next(1, 4), out var written, out _);
            stopped += run.Outcome == RunOutcome.Completed ? 0 : 1;

            var components = Enumerable.Range(0, universe.Count)
                .Where(vertex => written.TryGetValue(vertex, out _))
                .GroupBy(vertex => { _ = written.TryGetValue(vertex, out var number); return number; })
                .ToList();

            Assert.Equal(run.State, components.Count);
            Assert.All(components, component => Assert.Contains(whole, scc => scc.SequenceEqual(component.Order())));
        }

        Assert.True(stopped > Graphs / 2);
    }

    [Fact]
    public void OverFixedBuffersAndDenseMaps_ARunAllocatesNothing()
    {
        var random = new Random(Seed);
        var adjacency = Enumerable.Range(0, LargeGraph).Select(_ => new List<int> { random.Next(LargeGraph), random.Next(LargeGraph) }).ToArray();
        var successors = new IntSuccessors(adjacency);
        var universe = new IndexVertices(LargeGraph);

        // The least of three warmed runs: the best observed steady state, not a proof of none (ARCHITECTURE
        // 21.5). An allocation in every run fails it; one that recurs only now and then can hide in the least
        // run. Taking the least absorbs one-off noise seen in the parallel suite, plausibly a tiered-JIT
        // recompilation.
        _ = FixedRun(successors, universe, out _);
        var least = Enumerable.Range(0, 3).Min(measured =>
        {
            _ = FixedRun(successors, universe, out var allocated);
            return allocated;
        });

        Assert.InRange(least, 0, AllocationAllowance);
    }

    // A run whose every resource is made beforehand - dense maps, fixed buffers, a dense sink - with the
    // bytes allocated during the run alone.
    private static BoundedRun<int> FixedRun(IntSuccessors successors, IndexVertices universe, out long allocated)
    {
        var maps = new TarjanMaps<int, DenseVertexMap<int, int, IndexVertices>, DenseVertexMap<int, int, IndexVertices>, DenseVertexSet<int, IndexVertices>>(
            new(universe), new(universe), new(universe));
        var frames = new BoundedStack<WalkFrame<int, IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>,
            FixedIndexedBuffer<WalkFrame<int, IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>>>(
            new(new WalkFrame<int, IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>[universe.Count]), universe.Count);
        var componentStack = new BoundedStack<int, FixedIndexedBuffer<int>>(new(new int[universe.Count]), universe.Count);
        var sink = new DenseVertexMap<int, int, IndexVertices>(universe);

        var before = GC.GetAllocatedBytesForCurrentThread();
        var run = StronglyConnectedComponents.TarjanBounded<IntSuccessors, IndexVertices, int, ListChildren<int>, IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>,
            DenseVertexMap<int, int, IndexVertices>, DenseVertexMap<int, int, IndexVertices>, DenseVertexSet<int, IndexVertices>,
            FixedIndexedBuffer<WalkFrame<int, IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>>, FixedIndexedBuffer<int>, DenseVertexMap<int, int, IndexVertices>>(
            successors, universe, maps, frames, componentStack, sink);
        allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(RunOutcome.Completed, run.Outcome);
        return run;
    }

    private static void AssertNumbersComponents<TCursor>(IntSuccessors successors, IndexVertices universe, int[] expected)
        where TCursor : struct, IFrameCursor<TCursor, int, IntSuccessors, ListChildren<int>>
    {
        var run = Run<TCursor>(successors, universe, Room, Room, out var written, out var leftovers);

        Assert.Equal(RunOutcome.Completed, run.Outcome);
        Assert.Equal(expected.Max() + 1, run.State);
        Assert.All(Enumerable.Range(0, universe.Count), vertex =>
        {
            Assert.True(written.TryGetValue(vertex, out var number));
            Assert.Equal(expected[vertex], number);
        });
        Assert.Equal((0, 0, false), leftovers);
    }

    // A run over fresh dense maps and stacks of the given capacities; written holds each vertex's
    // component number, leftovers what the run left in the frames, the component stack and the on-stack set.
    private static BoundedRun<int> Run<TCursor>(
        IntSuccessors successors, IndexVertices universe, int frameCapacity, int componentCapacity,
        out HashVertexMap<int, int> written, out (int Frames, int Components, bool OnStack) leftovers)
        where TCursor : struct, IFrameCursor<TCursor, int, IntSuccessors, ListChildren<int>>
    {
        var maps = new TarjanMaps<int, DenseVertexMap<int, int, IndexVertices>, DenseVertexMap<int, int, IndexVertices>, DenseVertexSet<int, IndexVertices>>(
            new(universe), new(universe), new(universe));
        var frames = new BoundedStack<WalkFrame<int, TCursor>, GrowableIndexedBuffer<WalkFrame<int, TCursor>>>(new(), frameCapacity);
        var componentStack = new BoundedStack<int, GrowableIndexedBuffer<int>>(new(), componentCapacity);
        written = new HashVertexMap<int, int>();

        var run = StronglyConnectedComponents.TarjanBounded<IntSuccessors, IndexVertices, int, ListChildren<int>, TCursor,
            DenseVertexMap<int, int, IndexVertices>, DenseVertexMap<int, int, IndexVertices>, DenseVertexSet<int, IndexVertices>,
            GrowableIndexedBuffer<WalkFrame<int, TCursor>>, GrowableIndexedBuffer<int>, HashVertexMap<int, int>>(
            successors, universe, maps, frames, componentStack, written);

        var onStack = Enumerable.Range(0, universe.Count).Any(maps.OnStack.Contains);
        leftovers = (frames.Count, componentStack.Count, onStack);
        return run;
    }

    // Each vertex's component's position in the recursive form's drain order.
    private static int[] ComponentOf(List<List<int>> components, int vertexCount)
    {
        var componentOf = new int[vertexCount];

        for (var component = 0; component < components.Count; component++)
        {
            foreach (var vertex in components[component])
            {
                componentOf[vertex] = component;
            }
        }

        return componentOf;
    }

    private static (IntSuccessors, IndexVertices) RandomGraph(Random random)
    {
        var vertices = random.Next(1, MostVertices + 1);
        var adjacency = Enumerable.Range(0, vertices).Select(_ => new List<int>()).ToArray();

        for (var edge = random.Next(vertices * 2); edge > 0; edge--)
        {
            adjacency[random.Next(vertices)].Add(random.Next(vertices));
        }

        return (new IntSuccessors(adjacency), new IndexVertices(vertices));
    }

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }

    private readonly struct IndexVertices(int count) : IDenseVertices<int>
    {
        public int Count => count;

        public int VertexAt(int index) => index;

        public int IndexOf(int vertex) => vertex;
    }
}
