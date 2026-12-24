using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Game;

// Every value of the scaled game is the factor times the game's, for a game scored at its end and for one
// scored as it goes, and a factor that would turn the scores round or flatten them is refused.
public sealed partial class ScaledGameTests
{
    private const int Factor = 7;

    [Fact]
    public void Value_AGameScoredAtItsEnd_IsTheFactorTimesTheGames()
    {
        var game = new TakeAwayGame(3);

        for (var pile = 0; pile <= 12; pile++)
        {
            Assert.Equal(
                Factor * Negamax.Value<TakeAwayGame, int, int>(game, pile),
                Negamax.Value<ScaledGame<TakeAwayGame, int, int>, int, int>(new(game, Factor), pile));
        }
    }

    [Fact]
    public void Value_AGameScoredAsItGoes_IsTheFactorTimesTheGames()
    {
        // 1, 5, 233, 7: taking the 1 leaves 233 to be won, 1 + 233 against 5 + 7.
        var game = new EndPickGame([1, 5, 233, 7]);

        Assert.Equal(222, Negamax.Value<EndPickGame, (int, int), int>(game, (0, 3)));
        Assert.Equal(
            Factor * 222,
            Negamax.Value<ScaledGame<EndPickGame, (int, int), int>, (int, int), int>(new(game, Factor), (0, 3)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_AFactorNotAboveZero_Throws(int factor) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ScaledGame<TakeAwayGame, int, int>(new(3), factor));

    [Fact]
    public void Factor_ByDefault_IsOne()
    {
        var scaled = default(ScaledGame<TakeAwayGame, int, int>);

        Assert.Equal(1, scaled.Factor);
        Assert.Equal(default(TakeAwayGame).ValueWhenOver(0), scaled.ValueWhenOver(0));
        Assert.NotEqual(0, scaled.ValueWhenOver(0));
    }
}
