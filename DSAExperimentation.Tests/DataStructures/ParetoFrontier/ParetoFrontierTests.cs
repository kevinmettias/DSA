using DSAExperimentation.DataStructures.ParetoFrontier;
using DSAExperimentation.Tests.DataStructures.ParetoFrontier.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.ParetoFrontier;

// The frontier's hand cases, pinning the individual members' edges: admission, domination, equality,
// removal and what removal does not restore. The differential over random insertions lives beside
// these, in ParetoFrontierDifferentialTests.
public sealed partial class ParetoFrontierTests
{
    [Fact]
    public void TryAdd_ANonDominatedCandidate_EntersTheFrontier()
    {
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBothOrder>();

        Assert.True(frontier.TryAdd((1, 5)));
        Assert.True(frontier.TryAdd((2, 3)));
        Assert.Equal(2, frontier.Count);
    }

    [Fact]
    public void TryAdd_ACandidateADominatedResidentRulesOut_IsRefused()
    {
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBothOrder>();
        frontier.TryAdd((1, 5));

        Assert.False(frontier.TryAdd((3, 6)));
        Assert.Equal(1, frontier.Count);
    }

    [Fact]
    public void TryAdd_ADominantCandidate_RemovesEveryResidentItDominates()
    {
        var frontier = FrontierWith((1, 5), (2, 3));

        Assert.True(frontier.TryAdd((1, 3)));
        Assert.Equal(1, frontier.Count);
        Assert.Equal([(1, 3)], frontier.Candidates);
    }

    [Fact]
    public void TryAdd_AnEqualCandidate_ChangesNothing()
    {
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBothOrder>();
        frontier.TryAdd((2, 2));

        Assert.False(frontier.TryAdd((2, 2)));
        Assert.Equal(1, frontier.Count);
    }

    [Fact]
    public void TryRemove_ADominatedResident_DoesNotResurrectIt()
    {
        var frontier = FrontierWith((1, 5), (2, 3), (1, 3));

        Assert.True(frontier.TryRemove((1, 3)));
        Assert.Equal(0, frontier.Count);
        Assert.False(frontier.HasCandidate((1, 5)));
        Assert.False(frontier.HasCandidate((2, 3)));
    }

    [Fact]
    public void TryRemove_ACandidateNotHeld_ChangesNothing()
    {
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBothOrder>();

        Assert.False(frontier.TryRemove((1, 1)));
        Assert.False(frontier.HasCandidate((1, 1)));
    }

    private static ParetoFrontier<(int X, int Y), MinimizeBothOrder> FrontierWith(params (int X, int Y)[] candidates)
    {
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBothOrder>();

        foreach (var candidate in candidates)
        {
            frontier.TryAdd(candidate);
        }

        return frontier;
    }
}
