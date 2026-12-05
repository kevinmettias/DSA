using DSAExperimentation.DataStructures.ParetoFrontier;

namespace DSAExperimentation.Tests.DataStructures.ParetoFrontier;

// The frontier's whole contract against brute force - every candidate ever inserted, the ones no
// other dominates - over distinct candidates, so the hand cases below only pin the individual
// members' edges: admission, domination, equality, removal and what removal does not restore.
// responsibility: allow one record's tests: the frontier's hand cases and the brute-force differential belong to the same landing and read together.
public sealed partial class ParetoFrontierTests
{
    [Fact]
    public void TryAdd_ANonDominatedCandidate_EntersTheFrontier()
    {
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBoth>();

        Assert.True(frontier.TryAdd((1, 5)));
        Assert.True(frontier.TryAdd((2, 3)));
        Assert.Equal(2, frontier.Count);
    }

    [Fact]
    public void TryAdd_ACandidateADominatedResidentRulesOut_IsRefused()
    {
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBoth>();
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
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBoth>();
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
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBoth>();

        Assert.False(frontier.TryRemove((1, 1)));
        Assert.False(frontier.HasCandidate((1, 1)));
    }

    [Fact]
    public void RandomInsertions_AgreeWithTheBruteForceFrontier()
    {
        var random = new Random(20261205);
        var inserted = new HashSet<(int X, int Y)>();
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBoth>();

        for (var sample = 0; sample < 200; sample++)
        {
            var candidate = (X: random.Next(0, 6), Y: random.Next(0, 6));
            var alreadyHeld = inserted.Contains(candidate);
            var dominatedBefore = inserted.Any(resident => IsDominantOver(resident, candidate));

            Assert.Equal(!alreadyHeld && !dominatedBefore, frontier.TryAdd(candidate));
            inserted.Add(candidate);

            var expected = inserted
                .Where(resident => !inserted.Any(other => IsDominantOver(other, resident)))
                .ToHashSet();
            var actual = frontier.Candidates.ToHashSet();

            Assert.Equal(expected, actual);
        }
    }

    private static ParetoFrontier<(int X, int Y), MinimizeBoth> FrontierWith(params (int X, int Y)[] candidates)
    {
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBoth>();

        foreach (var candidate in candidates)
        {
            frontier.TryAdd(candidate);
        }

        return frontier;
    }

    private static bool IsDominantOver((int X, int Y) first, (int X, int Y) second) =>
        first.X <= second.X && first.Y <= second.Y && (first.X < second.X || first.Y < second.Y);

    // The skyline's usual order: every objective minimized, dominance strict in at least one.
    private readonly struct MinimizeBoth : IParetoOrder<(int X, int Y)>
    {
        public static bool IsDominantOver((int X, int Y) first, (int X, int Y) second) =>
            ParetoFrontierTests.IsDominantOver(first, second);
    }
}
