using DSAExperimentation.DataStructures.ParetoFrontier;
using DSAExperimentation.Tests.DataStructures.ParetoFrontier.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.ParetoFrontier;

// The frontier's whole contract against brute force - every candidate ever inserted, the ones no
// other dominates - over distinct candidates. Its own class, because it verifies the frontier by an
// independent computation rather than pinning named answers.
public sealed partial class ParetoFrontierDifferentialTests
{
    [Fact]
    public void RandomInsertions_AgreeWithTheBruteForceFrontier()
    {
        var random = new Random(20261205);
        var inserted = new HashSet<(int X, int Y)>();
        var frontier = new ParetoFrontier<(int X, int Y), MinimizeBothOrder>();

        for (var sample = 0; sample < 200; sample++)
        {
            var candidate = (X: random.Next(0, 6), Y: random.Next(0, 6));
            var alreadyHeld = inserted.Contains(candidate);
            var dominatedBefore = inserted.Any(resident => MinimizeBothOrder.IsDominantOver(resident, candidate));

            Assert.Equal(!alreadyHeld && !dominatedBefore, frontier.TryAdd(candidate));
            inserted.Add(candidate);

            var expected = inserted
                .Where(resident => !inserted.Any(other => MinimizeBothOrder.IsDominantOver(other, resident)))
                .ToHashSet();
            var actual = frontier.Candidates.ToHashSet();

            Assert.Equal(expected, actual);
        }
    }
}
