using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.Quarto;

namespace DSAExperimentation.Tests.Domain.Games.PositionalGames.InARow.Quarto;

// The opening is a choice of piece, then a move is a placement and a choice; a placement that makes a
// winning line ends the game at once; and two small games solved by negamax are lost by the player
// who chooses the opening piece, as a separate Python program found: 2x2 with two and with three
// attributes. (The Python program finds 3x3 with three attributes lost too, too slow for a unit
// test.) Classic Quarto is a draw (Goossens, 1998), far beyond one.
public sealed partial class QuartoGameTests
{
    private const int Loss = -1;

    [Fact]
    public void MoveCount_AtTheOpening_IsAChoiceOfEveryPiece() =>
        Assert.Equal(16, default(QuartoGame<ClassicQuarto>).MoveCount(QuartoPosition.Start));

    [Fact]
    public void Next_TheOpeningChoice_PutsThePieceInTheOpponentsHand()
    {
        var game = default(QuartoGame<ClassicQuarto>);
        var next = game.Next(QuartoPosition.Start, 5);

        Assert.Equal(new QuartoPosition(0, 0, 5, 1UL << 5), next);
        Assert.Equal(16 * 15, game.MoveCount(next));
    }

    [Fact]
    public void Next_APlacement_PutsThePieceDownAndChoosesFromThePiecesLeft()
    {
        // Piece 5 in hand: move 1 * 15 + 2 places it on cell 1 and chooses the third piece left, 2.
        var game = default(QuartoGame<ClassicQuarto>);
        var next = game.Next(new QuartoPosition(0, 0, 5, 1UL << 5), (1 * 15) + 2);

        Assert.Equal(new QuartoPosition(QuartoRules<ClassicQuarto>.Place(0, 1, 5), 1UL << 1, 2, (1UL << 5) | (1UL << 2)), next);
    }

    [Fact]
    public void Next_AWinningPlacement_EndsTheGameLostForTheOpponent()
    {
        var next = default(QuartoGame<ClassicQuarto>).Next(ThreeSharingBitOneAndTheFourthInHand(), 0);

        Assert.Equal(-1, next.InHand);
        Assert.Equal(0, default(QuartoGame<ClassicQuarto>).MoveCount(next));
        Assert.Equal(Loss, default(QuartoGame<ClassicQuarto>).ValueWhenOver(next));
    }

    // The top row's first three cells hold pieces with attribute bit 1, and the piece in hand has it
    // too, so placing it on cell 3, the first empty cell, completes the row.
    private static QuartoPosition ThreeSharingBitOneAndTheFourthInHand()
    {
        var board = QuartoRules<ClassicQuarto>.Place(QuartoRules<ClassicQuarto>.Place(QuartoRules<ClassicQuarto>.Place(0, 0, 0b0001), 1, 0b0011), 2, 0b0101);
        return new QuartoPosition(board, 0b0111, 0b1111, (1UL << 0b0001) | (1UL << 0b0011) | (1UL << 0b0101) | (1UL << 0b1111));
    }

    [Fact]
    public void ValueWhenOver_WithoutAWinningLine_IsADraw()
    {
        // Two pieces that agree on nothing, side by side: no line wins, so a game ended there, its
        // pieces run out, is drawn.
        var game = default(QuartoGame<ClassicQuarto>);
        var board = QuartoRules<ClassicQuarto>.Place(QuartoRules<ClassicQuarto>.Place(0, 0, 0b0000), 1, 0b1111);

        Assert.Equal(0, game.ValueWhenOver(new QuartoPosition(board, 0b0011, -1, (1UL << 0b0000) | (1UL << 0b1111))));
    }

    [Fact]
    public void Value_SmallGames_AreLostByTheOpeningChooser()
    {
        Assert.Equal(Loss, Negamax.Value<QuartoGame<TwoByTwoTwoAttributes>, QuartoPosition, int>(default, QuartoPosition.Start));
        Assert.Equal(Loss, Negamax.Value<QuartoGame<TwoByTwoThreeAttributes>, QuartoPosition, int>(default, QuartoPosition.Start));
    }

    private readonly struct TwoByTwoTwoAttributes : IQuartoShape
    {
        public static int Columns => 2;

        public static int Rows => 2;

        public static int InARow => 2;

        public static int Attributes => 2;
    }

    private readonly struct TwoByTwoThreeAttributes : IQuartoShape
    {
        public static int Columns => 2;

        public static int Rows => 2;

        public static int InARow => 2;

        public static int Attributes => 3;
    }
}
