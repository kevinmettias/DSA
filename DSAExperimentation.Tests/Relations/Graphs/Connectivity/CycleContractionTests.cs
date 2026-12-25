using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Connectivity;

namespace DSAExperimentation.Tests.Relations.Graphs.Connectivity;

// Contracting each cycle a walk closes against the definition, mutual reachability, and against Tarjan's pass.
public sealed partial class CycleContractionTests
{
    private const int Seed = 1970;
    private const int GraphCount = 150;
    private const int MostVertices = 12;
    private const int LongPath = 200_000;

    private static readonly Dictionary<string, Func<int, IDisjointSets>> Sets = new()
    {
        ["disjoint set"] = count => new DisjointSet(count),
        ["quick find"] = count => new QuickFind(count),
        ["signed sizes"] = count => new SignedSizeForest(count),
        ["reachability"] = count => new ReachabilityPartition(count),
    };

    public static TheoryData<string> SetNames => [.. Sets.Keys];

    [Theory]
    [MemberData(nameof(SetNames))]
    public void Of_RandomGraphs_ConnectsExactlyTheVerticesThatReachEachOther(string name)
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var count = random.Next(1, MostVertices);
            var edges = RandomEdges(random, count);
            var reaches = Reachability(count, edges);

            var sets = CycleContraction.Of<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren, IDisjointSets>(
                CompressedSuccessors.Of(count, edges), new DenseRangeVertices(count), Sets[name](count));

            for (var first = 0; first < count; first++)
            {
                for (var second = 0; second < count; second++)
                {
                    Assert.Equal(reaches[first, second] && reaches[second, first], sets.IsConnected(first, second));
                }
            }
        }
    }

    [Fact]
    public void Of_RandomGraphs_GivesTheComponentsTarjansPassGives()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var count = random.Next(1, MostVertices);
            var successors = CompressedSuccessors.Of(count, RandomEdges(random, count));
            var vertices = new DenseRangeVertices(count);

            var contracted = CycleContraction.Of<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren>(successors, vertices);
            var tarjan = StronglyConnectedComponents.TarjanDense<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren>(
                successors, vertices);

            Assert.Equal(tarjan.Count, PartitionReadings.SetCount(contracted));
            Assert.All(tarjan, component => Assert.All(component, member => Assert.True(contracted.IsConnected(component[0], member))));
        }
    }

    // One long cycle, then the same path left open: the walk keeps its own frames, so neither overflows the stack.
    [Fact]
    public void Of_APathTooLongForTheCallStack_IsOneComponentOnlyWhenItCloses()
    {
        (int From, int To)[] path = [.. Enumerable.Range(0, LongPath - 1).Select(vertex => (vertex, vertex + 1))];

        Assert.Equal(LongPath, ComponentCount(LongPath, path));
        Assert.Equal(1, ComponentCount(LongPath, [.. path, (LongPath - 1, 0)]));
    }

    private static int ComponentCount(int count, (int From, int To)[] edges) =>
        PartitionReadings.SetCount(CycleContraction.Of<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren>(
            CompressedSuccessors.Of(count, edges), new DenseRangeVertices(count)));

    private static (int From, int To)[] RandomEdges(Random random, int count) =>
        [.. Enumerable.Range(0, random.Next((2 * count) + 1)).Select(_ => (random.Next(count), random.Next(count)))];

    // Which vertices each reaches, itself included, by Warshall's rule.
    private static bool[,] Reachability(int count, (int From, int To)[] edges)
    {
        var reaches = new bool[count, count];

        for (var vertex = 0; vertex < count; vertex++)
        {
            reaches[vertex, vertex] = true;
        }

        foreach (var (from, to) in edges)
        {
            reaches[from, to] = true;
        }

        for (var through = 0; through < count; through++)
        {
            for (var from = 0; from < count; from++)
            {
                for (var to = 0; to < count; to++)
                {
                    reaches[from, to] |= reaches[from, through] && reaches[through, to];
                }
            }
        }

        return reaches;
    }
}
