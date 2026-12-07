using DSAExperimentation.Domain.Games.Hex;

namespace DSAExperimentation.Tests.Domain.Games.Hex;

// Chains on hand-drawn 3x3 boards, rows top to bottom and V, H and . for the stones: a column joins top
// to bottom, a chain bending down and left joins too since those cells touch, and a chain bending down
// and right does not, those cells being apart on the hexagonal grid. The Hex theorem, exactly one
// winner on every full board, holds on all 512 full 3x3 boards and all 65,536 full 4x4 ones.
public sealed partial class HexBoardTests
{
    private static readonly HexBoard ThreeByThree = new(3);

    [Fact]
    public void Joins_AColumn_JoinsTopToBottom() =>
        Assert.True(ThreeByThree.Joins(Cells(".V.", ".V.", ".V."), HexPlayer.Vertical));

    [Fact]
    public void Joins_AChainBendingDownAndLeft_JoinsBecauseThoseCellsTouch() =>
        Assert.True(ThreeByThree.Joins(Cells("..V", ".V.", "V.."), HexPlayer.Vertical));

    [Fact]
    public void Joins_AChainBendingDownAndRight_DoesNotJoin() =>
        Assert.False(ThreeByThree.Joins(Cells("V..", ".V.", "..V"), HexPlayer.Vertical));

    [Fact]
    public void Joins_AHorizontalRow_JoinsLeftToRightForHorizontalOnly()
    {
        var cells = Cells("...", "HHH", "...");

        Assert.True(ThreeByThree.Joins(cells, HexPlayer.Horizontal));
        Assert.False(ThreeByThree.Joins(cells, HexPlayer.Vertical));
    }

    [Fact]
    public void Winner_WhileNeitherJoins_IsNone() =>
        Assert.Equal(HexPlayer.None, ThreeByThree.Winner(Cells("V..", "...", "..H")));

    [Fact]
    public void Joins_OneCellBoard_IsWonByItsStone()
    {
        var board = new HexBoard(1);

        Assert.True(board.Joins([HexPlayer.Vertical], HexPlayer.Vertical));
        Assert.Equal(HexPlayer.Horizontal, board.Winner([HexPlayer.Horizontal]));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void Winner_EveryFullBoard_HasExactlyOneWinner(int side)
    {
        var board = new HexBoard(side);
        var cells = new HexPlayer[board.CellCount];

        for (var coloring = 0; coloring < 1 << board.CellCount; coloring++)
        {
            for (var cell = 0; cell < cells.Length; cell++)
            {
                cells[cell] = ((coloring >> cell) & 1) != 0 ? HexPlayer.Vertical : HexPlayer.Horizontal;
            }

            Assert.NotEqual(board.Joins(cells, HexPlayer.Vertical), board.Joins(cells, HexPlayer.Horizontal));
        }
    }

    private static HexPlayer[] Cells(params string[] rows) =>
    [
        .. rows.SelectMany(row => row.Select(cell => cell switch
        {
            'V' => HexPlayer.Vertical,
            'H' => HexPlayer.Horizontal,
            _ => HexPlayer.None,
        })),
    ];
}
