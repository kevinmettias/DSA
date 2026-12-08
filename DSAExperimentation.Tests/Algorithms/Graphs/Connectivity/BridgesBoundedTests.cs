using DSAExperimentation.Algorithms.Graphs.Connectivity;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Cursors;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// Bridges and articulation points under bounded execution (C2's third consumer). With room enough, on
// random undirected multigraphs - parallel edges and self-loops included, so the parent-edge skip and the
// root rule are exercised - it finds exactly the recursive form's bridges and articulation points under
// either frame cursor and leaves the stack empty. With too few frames it stops with FramesExhausted, and
// what it wrote is a subset of the full answer: every bridge and articulation point it reports is true.
// A path needs as many frames as it has vertices.
public sealed class BridgesBoundedTests
{
    private const int Seed = 2026;
    private const int Graphs = 300;
    private const int MostVertices = 12;
    private const int Room = 64;

    [Fact]
    public void RandomMultigraphs_WithRoom_FindWhatTheRecursiveFormFinds()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Graphs; trial++)
        {
            var (successors, universe) = RandomMultigraph(random);
            var (expectedBridges, expectedPoints) = BridgesAndArticulationPoints.FindDense<IntSuccessors, IndexVertices, int, ListChildren<int>>(successors, universe);

            AssertFinds<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(successors, universe, expectedBridges, expectedPoints);
            AssertFinds<MaterializedFrameCursor<int, IntSuccessors, ListChildren<int>>>(successors, universe, expectedBridges, expectedPoints);
        }
    }

    [Fact]
    public void RandomMultigraphs_WithTooFewFrames_ReportOnlyTrueBridgesAndArticulationPoints()
    {
        var random = new Random(Seed);
        var stopped = 0;

        for (var trial = 0; trial < Graphs; trial++)
        {
            var (successors, universe) = RandomMultigraph(random);
            var (fullBridges, fullPoints) = BridgesAndArticulationPoints.FindDense<IntSuccessors, IndexVertices, int, ListChildren<int>>(successors, universe);

            var outcome = Run<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(
                successors, universe, random.Next(1, 4), out var bridges, out var points, out _);
            stopped += outcome == RunOutcome.Completed ? 0 : 1;

            Assert.Subset(fullBridges.ToHashSet(), bridges.ToHashSet());
            Assert.Subset(fullPoints.ToHashSet(), points.ToHashSet());
        }

        Assert.True(stopped > Graphs / 2);
    }

    [Theory]
    [InlineData(3, RunOutcome.FramesExhausted)]
    [InlineData(4, RunOutcome.Completed)]
    public void APath_NeedsAFramePerVertex(int frames, RunOutcome outcome)
    {
        var path = new IntSuccessors([[1], [0, 2], [1, 3], [2]]);

        Assert.Equal(outcome, Run<IndexedFrameCursor<int, IntSuccessors, ListChildren<int>>>(path, new IndexVertices(4), frames, out _, out _, out _));
    }

    private static void AssertFinds<TCursor>(IntSuccessors successors, IndexVertices universe, List<(int A, int B)> expectedBridges, List<int> expectedPoints)
        where TCursor : struct, IFrameCursor<TCursor, int, IntSuccessors, ListChildren<int>>
    {
        var outcome = Run<TCursor>(successors, universe, Room, out var bridges, out var points, out var leftover);

        Assert.Equal(RunOutcome.Completed, outcome);
        Assert.Equal(expectedBridges.ToHashSet(), bridges.ToHashSet());
        Assert.Equal(expectedPoints.ToHashSet(), points.ToHashSet());
        Assert.Equal(0, leftover);
    }

    // A run over fresh dense maps and a stack of the given capacity; the sets found are read back as lists.
    private static RunOutcome Run<TCursor>(
        IntSuccessors successors, IndexVertices universe, int frameCapacity,
        out List<(int A, int B)> bridges, out List<int> points, out int leftover)
        where TCursor : struct, IFrameCursor<TCursor, int, IntSuccessors, ListChildren<int>>
    {
        var maps = new LowLinkMaps<int, DenseVertexMap<int, int, IndexVertices>, DenseVertexMap<int, int, IndexVertices>>(new(universe), new(universe));
        var frames = new BoundedStack<LowLinkFrame<int, TCursor>, GrowableIndexedBuffer<LowLinkFrame<int, TCursor>>>(new(), frameCapacity);
        var bridgeSet = new HashVertexSet<(int A, int B)>();
        var pointSet = new HashVertexSet<int>();

        var outcome = BridgesAndArticulationPoints.FindBounded<IntSuccessors, IndexVertices, int, ListChildren<int>, TCursor,
            DenseVertexMap<int, int, IndexVertices>, DenseVertexMap<int, int, IndexVertices>,
            GrowableIndexedBuffer<LowLinkFrame<int, TCursor>>, HashVertexSet<(int A, int B)>, HashVertexSet<int>>(
            successors, universe, maps, frames, bridgeSet, pointSet);

        var vertices = Enumerable.Range(0, universe.Count).ToList();
        bridges = [.. vertices.SelectMany(a => vertices.Select(b => (a, b))).Where(edge => bridgeSet.Contains(edge))];
        points = [.. vertices.Where(pointSet.Contains)];
        leftover = frames.Count;
        return outcome;
    }

    // A random undirected multigraph: each edge stored from both ends, parallel edges and self-loops allowed.
    private static (IntSuccessors, IndexVertices) RandomMultigraph(Random random)
    {
        var vertices = random.Next(1, MostVertices + 1);
        var adjacency = Enumerable.Range(0, vertices).Select(_ => new List<int>()).ToArray();

        for (var edge = random.Next(vertices * 2); edge > 0; edge--)
        {
            var (a, b) = (random.Next(vertices), random.Next(vertices));
            adjacency[a].Add(b);

            if (a != b)
            {
                adjacency[b].Add(a);
            }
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
