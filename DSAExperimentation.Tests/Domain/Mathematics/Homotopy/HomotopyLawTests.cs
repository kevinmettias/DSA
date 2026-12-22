using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Homotopy;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Homotopy;

// Unit is contractible and Bool is a set; pi0 of a two-component graph is 2 through
// ConnectedComponents; the circle's finite 1-complex has pi1 rank E - V + components = 1 (the free
// group Z); and h-levels are ordered by truncation level.
public sealed class HomotopyLawTests
{
    [Fact]
    public void FiniteSetLevel_MatchesKnownTypes()
    {
        Assert.Equal(HLevel.Contractible, HomotopyGroups.FiniteSetLevel(1));
        Assert.Equal(HLevel.Proposition, HomotopyGroups.FiniteSetLevel(0));
        Assert.Equal(HLevel.Set, HomotopyGroups.FiniteSetLevel(2));
    }

    [Fact]
    public void Pi0Count_ReusesConnectedComponents()
    {
        var a = new TestNode("A");
        var b = new TestNode("B");
        var c = new TestNode("C");
        a.Children.Add(b);
        b.Children.Add(a);
        TestNode[] nodes = [a, b, c];

        var count = HomotopyGroups.Pi0Count<
            TestNode,
            TestTopology,
            ListChildren<TestNode>,
            BreadthFirstReduceOrder<TestNode>>(nodes);

        Assert.Equal(2, count);
    }

    [Fact]
    public void Circle_FirstHomotopyRankIsOne()
    {
        Assert.Equal(1, HomotopyGroups.FirstHomotopyRank(vertices: 1, edges: 1, components: 1));
        Assert.Equal(0, HomotopyGroups.FirstHomotopyRank(vertices: 3, edges: 2, components: 1));
        Assert.Equal(1, HomotopyGroups.FirstHomotopyRank(vertices: 3, edges: 3, components: 1));
    }

    [Fact]
    public void HLevelOrder_IsReflexiveAndTransitive()
    {
        var levels = Enum.GetValues<HLevel>();

        foreach (var left in levels)
        {
            Assert.True(HLevelOrder.LessThanOrEqual(left, left));

            foreach (var middle in levels)
            {
                foreach (var right in levels)
                {
                    if (HLevelOrder.LessThanOrEqual(left, middle)
                        && HLevelOrder.LessThanOrEqual(middle, right))
                    {
                        Assert.True(HLevelOrder.LessThanOrEqual(left, right));
                    }
                }
            }
        }
    }
}
