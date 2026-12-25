using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Algorithms.Graphs.Paths;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using IntEdges = DSAExperimentation.DataStructures.Graphs.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// The shortest-path loops' numeric limit, pinned as SemiringLawTests pins min-plus's: path sums must
// fit the weight type. Dijkstra adds unchecked, so an integer path sum past int.MaxValue wraps negative
// and is reported as a distance below every real one; within the type the answer is exact. Not a law -
// the stated limit. ShortestPath and BellmanFord keep their weights' own operators (round 9, I4); a
// caller wanting a refusal takes the semiring forms of the two algorithms, SemiringPathSearch and
// SemiringRelaxation, over CheckedMinPlus, which refuse the sum these wrap.
public sealed class ShortestPathNumericLimitTests
{
    [Fact]
    public void Dijkstra_IntegerPathSumPastTheType_WrapsNegative()
    {
        var graph = new IntGraph([[(int.MaxValue, 1)], [(1, 2)], []]);

        var distances = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(graph, 0);

        Assert.Equal(int.MaxValue, distances[1]);
        Assert.Equal(int.MinValue, distances[2]);
    }

    [Fact]
    public void Dijkstra_IntegerPathSumWithinTheType_IsExact()
    {
        var graph = new IntGraph([[(int.MaxValue - 1, 1)], [(1, 2)], []]);

        var distances = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(graph, 0);

        Assert.Equal(int.MaxValue, distances[2]);
    }

    // 0 to 1 at one less than the maximum, 1 to 2 at two: the path to 2 is one past the type.
    [Fact]
    public void CheckedSemiringForms_RefuseThePathSumsTheNumericFormsWrap()
    {
        var graph = new IntGraph([[(int.MaxValue - 1, 1)], [(2, 2)], []]);
        var universe = new ArrayVertices<int>([0, 1, 2]);

        Assert.Equal(int.MinValue, ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(graph, 0)[2]);
        Assert.True(BellmanFord.TryComputeDistances<IntGraph, ArrayVertices<int>, int, IntEdges, int>(graph, universe, 0, out var distances));
        Assert.Equal(int.MinValue, distances[2]);

        Assert.Throws<OverflowException>(() =>
            SemiringPathSearch.FromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(graph, universe, 0));
        Assert.Throws<OverflowException>(() =>
            SemiringRelaxation.FromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(graph, universe, 0, out _));
    }

    // Within the type the checked forms answer exactly what the numeric forms answer, a negative edge
    // included for the relaxation.
    [Fact]
    public void CheckedSemiringForms_WithinTheType_AnswerAsTheNumericForms()
    {
        var universe = new ArrayVertices<int>([0, 1, 2]);
        var nonNegative = new IntGraph([[(int.MaxValue - 3, 1), (5, 2)], [(2, 2)], []]);
        var negative = new IntGraph([[(3, 1), (5, 2)], [(-10, 2)], []]);

        Assert.True(SemiringPathSearch.FromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(
            nonNegative, universe, 0).TryGetValue(1, out var far));
        Assert.Equal(int.MaxValue - 3, far);

        Assert.Equal(RelaxationOutcome.Settled, SemiringRelaxation.FromSource<CheckedMinPlus<int>, IntGraph, ArrayVertices<int>, int, IntEdges, int>(
            negative, universe, 0, out var best));
        Assert.True(BellmanFord.TryComputeDistances<IntGraph, ArrayVertices<int>, int, IntEdges, int>(negative, universe, 0, out var distances));
        Assert.True(best.TryGetValue(2, out var throughNegative));
        Assert.Equal(distances[2], throughNegative);
        Assert.Equal(-7, throughNegative);
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
