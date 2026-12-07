using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.Reversi;

namespace DSAExperimentation.Tests.Domain.Games.Reversi;

// Reversi played out: the four opening moves, a move turning discs and handing the position over, a
// pass when the mover cannot play but the opponent can, the end when neither can, scored by the disc
// difference; and 4x4 Reversi solved by negamax, a second-player win by 11 discs to 3, as the
// literature has it and a separate Python program found.
public sealed partial class ReversiGameTests
{
    private const int SecondPlayerMargin = -8;

    private static readonly ReversiGame Small = new(new ReversiBoard(4));

    [Fact]
    public void MoveCount_AtTheStart_IsFour() => Assert.Equal(4, Small.MoveCount(Small.Start));

    [Fact]
    public void Next_PlaysTheChosenLegalCellAndTurnsWhatItCloses()
    {
        // The first legal cell is 1: it closes the opponent's 5 against the mover's 9.
        var next = Small.Next(Small.Start, 0);

        Assert.Equal(new BitboardPosition(Mask(10), Mask(1, 5, 6, 9), IsLost: false), next);
    }

    [Fact]
    public void Next_WithNoLegalCell_PassesWhileTheOpponentCanPlay()
    {
        // The mover on 1 and 2 can turn nothing, the opponent's only disc being the corner 0; the
        // opponent can play 3, closing the mover's run against its corner. So the mover's one move
        // is a pass, which hands the same discs over.
        var stuck = new BitboardPosition(Mask(1, 2), Mask(0), IsLost: false);

        Assert.Equal(1, Small.MoveCount(stuck));
        Assert.Equal(new BitboardPosition(Mask(0), Mask(1, 2), IsLost: false), Small.Next(stuck, 0));
    }

    [Fact]
    public void MoveCount_WhenNeitherCanPlay_IsZeroAndTheScoreIsTheDiscDifference()
    {
        var over = new BitboardPosition(Mask(0, 1, 2), Mask(15), IsLost: false);

        Assert.Equal(0, Small.MoveCount(over));
        Assert.Equal(2, Small.ValueWhenOver(over));
        Assert.Equal(0, Small.Gain(over, 0));
    }

    [Fact]
    public void Value_FourByFour_IsASecondPlayerWinByEight() =>
        Assert.Equal(SecondPlayerMargin, Negamax.Value<ReversiGame, BitboardPosition, int>(Small, Small.Start));

    private static ulong Mask(params int[] cells) => cells.Aggregate(0UL, (mask, cell) => mask | (1UL << cell));
}
