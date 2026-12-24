using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.Hex;
using DSAExperimentation.Algorithms.Search.GameSearch.Threats;
using DSAExperimentation.Domain.Games.Hex;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Threats;

// Ending the lines at a proof leaves a won-or-lost game's values as they were and reaches fewer positions.
public sealed partial class ProvedGameTests
{
    private const int Win = 1;
    private const int Kept = 8;

    [Fact]
    public void Value_TakeAwayEndedByWinsAtOnce_IsTheGames()
    {
        var game = new TakeAwayGame(3);
        var proved = new ProvedGame<TakeAwayGame, WinAtOnce<TakeAwayGame, int, int>, int, int>(game, new(game), Win);

        for (var pile = 0; pile <= 20; pile++)
        {
            Assert.Equal(
                Negamax.Value<TakeAwayGame, int, int>(game, pile),
                Negamax.Value<ProvedGame<TakeAwayGame, WinAtOnce<TakeAwayGame, int, int>, int, int>, int, int>(proved, pile));
        }
    }

    [Fact]
    public void Value_EveryHexOpeningOn3x3_IsTheGamesFromFewerPositions()
    {
        var game = new HexGame(new HexBoard(3));
        var (whole, ended) = (new long[1], new long[1]);

        for (var opening = 0; opening < game.MoveCount(default); opening++)
        {
            var state = game.Next(default, opening);
            var expected = Negamax.Value<CountingGame<HexGame, HexPosition, int>, HexPosition, int>(new(game, whole), state);
            var found = Negamax.Value<
                ProvedGame<CountingGame<HexGame, HexPosition, int>, WinByConnection, HexPosition, int>, HexPosition, int>(
                new(new(game, ended), new(3, Kept), Win), state);

            Assert.Equal(expected, found);
        }

        Assert.True(ended[0] * 10 < whole[0], $"{ended[0]} against {whole[0]}");
    }
}
