using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Capabilities.Frontiers;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Frontiers;

// The frontier's laws over IParetoFrontier (program S), run by every arm under both objectives minimized: a seeded
// stream of points, with repeats, answers each offer exactly as a brute-force skyline of the points offered so far,
// with the count checked after every offer; an equal point and a dominated one are refused.
public abstract class ParetoFrontierContractTests<TFrontier>
    where TFrontier : IParetoFrontier<(int X, int Y)>
{
    private const int Offers = 600;
    private const int Coordinates = 40;
    private const int Seed = 3333;

    [Fact]
    public void TryAdd_ASeededStream_AnswersAsTheBruteForceSkyline()
    {
        var frontier = Create();
        var skyline = new List<(int X, int Y)>();
        var random = new Random(Seed);

        for (var offer = 0; offer < Offers; offer++)
        {
            var point = (random.Next(Coordinates), random.Next(Coordinates));
            var admitted = !skyline.Exists(held => held == point || MinimizeBothOrder.IsDominantOver(held, point));
            Assert.Equal(admitted, frontier.TryAdd(point));
            Admit(skyline, point, admitted);
            Assert.Equal(skyline.Count, frontier.Count);
        }

        Assert.All(skyline, point => Assert.True(frontier.HasCandidate(point)));
    }

    [Fact]
    public void TryAdd_AnEqualPoint_IsRefused()
    {
        var frontier = Create();
        frontier.TryAdd((3, 3));

        Assert.False(frontier.TryAdd((3, 3)));
    }

    [Fact]
    public void HasCandidate_ADroppedPoint_IsFalse()
    {
        var frontier = Create();
        frontier.TryAdd((5, 5));

        frontier.TryAdd((4, 5));

        Assert.False(frontier.HasCandidate((5, 5)));
    }

    protected abstract TFrontier Create();

    private static void Admit(List<(int X, int Y)> skyline, (int X, int Y) point, bool admitted)
    {
        if (admitted)
        {
            skyline.RemoveAll(held => MinimizeBothOrder.IsDominantOver(point, held));
            skyline.Add(point);
        }
    }
}
