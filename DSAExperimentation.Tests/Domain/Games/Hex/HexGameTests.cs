using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Games.Hex;

namespace DSAExperimentation.Tests.Domain.Games.Hex;

// Negamax plays Hex out on the smallest boards and finds what Nash's strategy-stealing argument
// promises, a first-player win on every board, and on 3x3 that the center opening wins. Moves fill the
// empty cells in order, the vertical player first, and the game stops once a player has joined their
// sides.
public sealed partial class HexGameTests
{
    private const int Win = 1;
    private const int Loss = -1;
    private const int CenterOf3x3 = 4;

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Value_EmptyBoard_IsAFirstPlayerWin(int side) =>
        Assert.Equal(Win, Negamax.Value<HexGame, HexPosition, int>(new HexGame(new HexBoard(side)), default));

    [Fact]
    public void Value_AfterTheCenterOpeningOn3x3_IsLostForTheSecondPlayer()
    {
        var center = new HexPosition(1UL << CenterOf3x3, 0);

        Assert.Equal(Loss, Negamax.Value<HexGame, HexPosition, int>(new HexGame(new HexBoard(3)), center));
    }

    [Fact]
    public void Next_PlacesTheMoversStoneOnTheChosenEmptyCell()
    {
        var game = new HexGame(new HexBoard(2));
        var afterFirst = game.Next(default, 2);

        Assert.Equal(new HexPosition(0b0100, 0), afterFirst);
        Assert.Equal(HexPlayer.Horizontal, afterFirst.ToMove);
        Assert.Equal(new HexPosition(0b0100, 0b1000), game.Next(afterFirst, 2));
    }

    [Fact]
    public void MoveCount_IsTheEmptyCellsUntilAPlayerHasJoinedTheirSides()
    {
        var game = new HexGame(new HexBoard(2));

        Assert.Equal(4, game.MoveCount(default));
        Assert.Equal(2, game.MoveCount(new HexPosition(0b0001, 0b0010)));

        // The vertical player holds both cells of the left column, which touch: top joined to bottom.
        Assert.Equal(0, game.MoveCount(new HexPosition(0b0101, 0b0010)));
    }

    [Fact]
    public void GainAndValueWhenOver_AreAWinOrLossGame()
    {
        var game = new HexGame(new HexBoard(2));

        Assert.Equal(0, game.Gain(default, 0));
        Assert.Equal(Loss, game.ValueWhenOver(default));
    }

    [Fact]
    public void Next_AMovePastTheLastEmptyCell_PlacesNothing()
    {
        var game = new HexGame(new HexBoard(2));

        Assert.Equal(default, game.Next(default, game.MoveCount(default)));
    }
}
