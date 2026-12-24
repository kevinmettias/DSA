using DSAExperimentation.Algorithms.Search.GameSearch.Threats;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Threats;

// A pile of three or fewer is taken whole; a larger one is not won at once, though it may be won.
public sealed partial class WinAtOnceTests
{
    [Theory]
    [InlineData(1, true, 0)]
    [InlineData(3, true, 2)]
    [InlineData(4, false, -1)]
    [InlineData(5, false, -1)]
    [InlineData(0, false, -1)]
    public void TryFind_APile_IsTakenWholeWhenItCanBe(int pile, bool wins, int expected)
    {
        var atOnce = new WinAtOnce<TakeAwayGame, int, int>(new(3));

        Assert.Equal(wins, atOnce.TryFind(pile, out var move));
        Assert.Equal(expected, move);
    }
}
