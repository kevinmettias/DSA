using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// The construction step AllPairsShortestPaths' Floyd-Warshall walk starts from: the V-by-V grid
// carrying zero on the diagonal, the "still unreached" sentinel elsewhere, and each graph's own
// direct edges in its row. Pinned on the same sample graph the walk's own tests use (A-[1]->B,
// A-[4]->C, B-[2]->C, B-[5]->D, C-[1]->D), so a missing seed fails under the name of the step that
// made it, before any refinement the walk itself owns can hide it. The enumeration and universe
// entry points share that matrix construction through the dense universe contract.
public sealed partial class DenseDistanceMatrixTests
{
    [Fact]
    public void BuildInitialMatrix_SeedsZeroOnTheDiagonalEachDirectEdgeAndTheSentinelElsewhere()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var vertices = new List<WeightedNode> { a, b, c, d };
        var index = new Dictionary<WeightedNode, int> { [a] = 0, [b] = 1, [c] = 2, [d] = 3 };

        var matrix = DenseDistanceMatrix.BuildInitialMatrix<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            WeightedNode, ListEdges<WeightedNode, int>, int, ArrayVertices<WeightedNode>>(
            default, new ArrayVertices<WeightedNode>([.. vertices]));

        // Every vertex's own cell, not a sampled pair: the zero the walk's first refinement
        // step relies on has to hold for all four rows.
        Assert.All(vertices, vertex => Assert.Equal(0, matrix[index[vertex], index[vertex]]));

        Assert.Equal(1, matrix[index[a], index[b]]);
        Assert.Equal(4, matrix[index[a], index[c]]);
        Assert.Equal(2, matrix[index[b], index[c]]);
        Assert.Equal(5, matrix[index[b], index[d]]);
        Assert.Equal(1, matrix[index[c], index[d]]);

        // Nothing reaches A, and D reaches nothing, so both cells keep the "still unreached"
        // sentinel rather than a zero that would read as a free hop.
        Assert.Equal(int.MaxValue, matrix[index[b], index[a]]);
        Assert.Equal(int.MaxValue, matrix[index[d], index[a]]);
    }

    [Fact]
    public void TryComputeDistances_ListAndUniverseOverloads_AgreeOnEveryDistance()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var vertices = new List<WeightedNode> { a, b, c, d };

        Assert.True(AllPairsShortestPaths.TryComputeDistances<
            WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(vertices, out var byList));
        Assert.True(AllPairsShortestPaths.TryComputeDistances<
            ArrayVertices<WeightedNode>, WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            new ArrayVertices<WeightedNode>([.. vertices]), out var byUniverse));

        Assert.Equal(byUniverse, byList);
    }

    [Fact]
    public void TryComputeDistances_ListOverload_IgnoresEdgesLeavingTheEnumeration()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var vertices = new List<WeightedNode> { a, b, c };

        Assert.True(AllPairsShortestPaths.TryComputeDistances<
            WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(vertices, out var byList));
        Assert.True(AllPairsShortestPaths.TryComputeDistances<
            ArrayVertices<WeightedNode>, WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            new ArrayVertices<WeightedNode>([.. vertices]), out var byUniverse));

        Assert.Equal(byUniverse, byList);
        Assert.DoesNotContain(byList.Keys, pair => pair.From == d || pair.To == d);
    }
}
