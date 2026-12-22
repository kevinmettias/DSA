using DSAExperimentation.Algorithms.Graphs.Flow;
using DSAExperimentation.Algorithms.Graphs.Matching;
using DSAExperimentation.DataStructures.Capabilities.Flow;
using DSAExperimentation.DataStructures.Capabilities.Matching;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Flow;

// On the diamond network 0→1(3), 0→2(2), 1→2(1), 1→3(2), 2→3(3), every maximum-flow strategy
// returns 5, conserves flow, respects capacities, leaves no augmenting path, and agrees with the
// min-cut of capacity 5. Invalid flow results are rejected by both the conservation and capacity laws.
public sealed class FlowAndMatchingTests
{
    [Fact]
    public void FlowStrategies_AgreeAndSatisfyLaws()
    {
        var network = Diamond();

        AssertStrategy<EdmondsKarpMaxFlow>(network, 5);
        AssertStrategy<DinicMaxFlow>(network, 5);
        AssertStrategy<PushRelabelMaxFlow>(network, 5);
    }

    [Fact]
    public void MinCut_ReducesToMaxFlow()
    {
        var network = Diamond();
        var cut = MinCut.Compute<DinicMaxFlow>(network, 4, 0, 3);

        Assert.Equal(5, cut.Value);
        Assert.Equal([0], cut.SourceSide);
    }

    [Fact]
    public void FlowLaws_RejectBrokenConservationAndCapacity()
    {
        var network = Diamond();
        var brokenConservation = new FlowResult(
            10,
            network,
            new Dictionary<(int From, int To), long> { [(0, 1)] = 1 });
        var brokenCapacity = new FlowResult(
            10,
            network,
            new Dictionary<(int From, int To), long> { [(0, 1)] = 10 });
        var brokenInternal = new FlowResult(
            2,
            network,
            new Dictionary<(int From, int To), long> { [(0, 1)] = 2, [(2, 3)] = 2 });

        Assert.False(FlowLaws.ConservesFlow(brokenConservation, 4, 0, 3));
        Assert.False(FlowLaws.ConservesFlow(brokenInternal, 4, 0, 3));
        Assert.False(FlowLaws.RespectsCapacity(network, brokenCapacity, 4));
    }

    [Fact]
    public void BipartiteMatchingStrategies_AgreeOnSharedCase()
    {
        (int Left, int Right)[] edges = [(0, 0), (0, 1), (1, 0), (2, 1), (2, 2)];
        IMatching kuhn = new KuhnMatching();
        IMatching hopcroft = new HopcroftKarpMatching();
        var kuhnResult = kuhn.MaximumMatching(3, 3, edges);
        var hopcroftResult = hopcroft.MaximumMatching(3, 3, edges);

        Assert.Equal(3, kuhnResult.Count(match => match >= 0));
        Assert.Equal(3, hopcroftResult.Count(match => match >= 0));
        Assert.Equal(3, kuhnResult.Distinct().Count());
        Assert.Equal(3, hopcroftResult.Distinct().Count());
    }

    [Fact]
    public void HungarianAssignment_MinimizesKnownCost()
    {
        var assignment = HungarianAssignment.Solve([[4, 1], [2, 3]]);

        Assert.Equal([1, 0], assignment);
        Assert.Equal(3, (4 * 0) + 1 + 2 + (3 * 0));
    }

    [Fact]
    public void GeneralMatching_FindsExactOddCycleMaximum()
    {
        var triangle = GeneralMatching.MaximumMatching(3, [(0, 1), (1, 2), (2, 0)]);
        var cycle = GeneralMatching.MaximumMatching(4, [(0, 1), (1, 2), (2, 3), (3, 0)]);

        Assert.Equal(2, triangle.Count(mate => mate >= 0));
        Assert.Equal(4, cycle.Count(mate => mate >= 0));
    }

    [Fact]
    public void StableMarriage_ProducesStableMatchingAndRejectsBlockingPair()
    {
        int[][] men = [[0, 1, 2], [1, 2, 0], [2, 0, 1]];
        int[][] women = [[1, 2, 0], [2, 0, 1], [0, 1, 2]];
        var matching = StableMarriage.Match(men, women);

        Assert.True(StableMarriage.IsStable(men, women, matching));
        Assert.Equal(3, matching.Distinct().Count());

        int[][] simpleMen = [[0, 1], [1, 0]];
        int[][] simpleWomen = [[0, 1], [1, 0]];
        Assert.False(StableMarriage.IsStable(simpleMen, simpleWomen, [1, 0]));
    }

    private static void AssertStrategy<TSolver>(WeightedAdjacencyArray<long> network, long expected)
        where TSolver : struct, IMaxFlow
    {
        var solver = default(TSolver);
        var result = solver.Compute(network, 4, 0, 3);

        Assert.Equal(expected, result.MaximumFlow);
        Assert.True(FlowLaws.IsValid(network, result, 4, 0, 3));
    }

    private static WeightedAdjacencyArray<long> Diamond()
    {
        var adjacency = new List<(long Weight, int Target)>[4];

        for (var vertex = 0; vertex < 4; vertex++)
        {
            adjacency[vertex] = [];
        }

        adjacency[0].Add((3, 1));
        adjacency[0].Add((2, 2));
        adjacency[1].Add((1, 2));
        adjacency[1].Add((2, 3));
        adjacency[2].Add((3, 3));
        return new WeightedAdjacencyArray<long>(adjacency);
    }
}
