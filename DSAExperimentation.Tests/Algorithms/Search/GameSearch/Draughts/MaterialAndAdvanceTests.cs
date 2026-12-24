using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.Draughts;
using DSAExperimentation.Domain.Games.Draughts;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Draughts;

// The estimate on pieces counted by hand, for either player to move, and a shot only a search with it
// sees: one man given up for two.
public sealed partial class MaterialAndAdvanceTests
{
    [Fact]
    public void Evaluate_TheStart_IsEven()
    {
        Assert.Equal(0, default(MaterialAndAdvance<EnglishDraughts>).Evaluate(DraughtsRules<EnglishDraughts>.Start));
        Assert.Equal(0, default(MaterialAndAdvance<InternationalDraughts>).Evaluate(DraughtsRules<InternationalDraughts>.Start));
    }

    [Fact]
    public void Evaluate_PiecesCountedByHand_IsTheirDifferenceForThePlayerToMove()
    {
        // English: the first player's man on 9 is two rows up and its king on 30 counts no rows; the
        // second's man on 21, on row five, is two rows from its own side.
        var position = new DraughtsPosition(Bit(9), Bit(30), Bit(21), 0, FirstToMove: true);

        Assert.Equal((100 + 6 + 150) - (100 + 6), default(MaterialAndAdvance<EnglishDraughts>).Evaluate(position));
        Assert.Equal(-150, default(MaterialAndAdvance<EnglishDraughts>).Evaluate(position with { FirstToMove = false }));
    }

    [Fact]
    public void Evaluate_AFlyingKing_IsWorthMoreThanAStepping()
    {
        var kings = new DraughtsPosition(0, Bit(4), 0, 0, FirstToMove: true);

        Assert.Equal(150, default(MaterialAndAdvance<EnglishDraughts>).Evaluate(kings));
        Assert.Equal(300, default(MaterialAndAdvance<InternationalDraughts>).Evaluate(kings));
    }

    // The first player's men stand on 4, 8 and 9, the second's on 16, 17 and 31. Playing 8 to 13 gives a
    // man up: 17 must take it and land on 8, and 4 then jumps 8 and 16 to end on 20. One man for two
    // leaves men on rows 2 and 5 against one still at home.
    [Fact]
    public void BestMove_AShotOfTwoForOne_IsFoundAtItsDepth()
    {
        var position = new DraughtsPosition(Bit(4) | Bit(8) | Bit(9), 0, Bit(16) | Bit(17) | Bit(31), 0, FirstToMove: true);
        var (move, value) = Best(position, 3);

        Assert.Equal((200 + 21) - 100, value);
        Assert.Equal(Bit(4) | Bit(9) | Bit(13), DraughtsRules<EnglishDraughts>.Moves(position)[move].FirstMen);
        Assert.Equal(0, Best(position, 1).Value);
    }

    private static (int Move, int Value) Best(DraughtsPosition position, int depth) => AlphaBeta.BestMove<
        ScaledGame<DraughtsGame<EnglishDraughts>, DraughtsPosition, int>, MaterialAndAdvance<EnglishDraughts>,
        MoveNumberOrder<DraughtsPosition>, DraughtsPosition, int>(
        new(default, MaterialAndAdvance<EnglishDraughts>.WinStakes), default, default, position, depth);

    private static ulong Bit(int square) => 1UL << square;
}
