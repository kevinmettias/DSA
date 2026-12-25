using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;
using DSAExperimentation.Relations.Graphs.Dominance;
using DSAExperimentation.Relations.Graphs.Reachability;
using DSAExperimentation.Relations.Orders.Schedules;

namespace DSAExperimentation.Tests.Relations.Graphs.Dominance;

// W20: dominators, dominance frontiers, reaching definitions, disk scheduling orders and deadlock
// cycle detection match hand-computed CFG and resource-allocation fixtures.
public sealed class W20CompilerOsTests
{
    [Fact]
    public void DominatorsAndFrontiers_MatchHandComputedCfg()
    {
        (int From, int To)[] edges = [(0, 1), (0, 2), (1, 3), (2, 3), (3, 4)];
        var immediate = Dominators.ImmediateDominators(5, edges);
        var frontiers = Dominators.DominanceFrontiers(5, edges);

        Assert.Equal([-1, 0, 0, 0, 3], immediate);
        Assert.Equal([3], frontiers[1]);
        Assert.Equal([3], frontiers[2]);
        Assert.Empty(frontiers[3]);

        Assert.Equal(immediate, LengauerTarjan.ImmediateDominators(5, edges));
        (int From, int To)[] loop = [(0, 1), (1, 2), (2, 3), (3, 1), (2, 4)];
        Assert.Equal(
            Dominators.ImmediateDominators(5, loop),
            LengauerTarjan.ImmediateDominators(5, loop));
        (int From, int To)[] chain = [(0, 1), (1, 2), (2, 3)];
        Assert.Equal(
            Dominators.ImmediateDominators(4, chain),
            LengauerTarjan.ImmediateDominators(4, chain));
    }

    [Fact]
    public void ReachingDefinitions_AndDeadlockDetection_Hold()
    {
        (int From, int To)[] edges = [(0, 1), (1, 2)];
        var defs = ReachingDefinitions.Analyze(3, edges, [[0], [1], []], [[], [], []]);

        Assert.Equal([0], defs[0]);
        Assert.Equal([0, 1], defs[1].Order());
        Assert.Equal([0, 1], defs[2].Order());

        Assert.True(DeadlockDetection.HasDeadlock(3, [(0, 1), (1, 2), (2, 0)]));
        Assert.False(DeadlockDetection.HasDeadlock(3, [(0, 1), (1, 2)]));
    }

    [Fact]
    public void DiskScheduling_ScanAndLookMatchExpectedOrders()
    {
        int[] requests = [40, 10, 30, 20];
        Assert.Equal([30, 40, 20, 10], DiskScheduling.Look(requests, 25, true));
        Assert.Equal([30, 40, 20, 10], DiskScheduling.Scan(requests, 25, 50, true));
        Assert.Equal([30, 40, 10, 20], DiskScheduling.CircularScan(requests, 25));
    }
}
