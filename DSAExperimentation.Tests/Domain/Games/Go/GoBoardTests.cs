using DSAExperimentation.Domain.Games.Go;

namespace DSAExperimentation.Tests.Domain.Games.Go;

// Boards drawn as Go diagrams, X for Black and O for White: groups and their liberties, groups
// without liberties leaving the board, area scoring that gives an empty region to the one color it
// touches, and boards equal by content.
public sealed partial class GoBoardTests
{
    [Fact]
    public void LibertiesOf_ACornerStoneAndAGroup_CountTheEmptyPointsTouching()
    {
        var board = Diagram("X....", ".....", "..OO.", ".....", ".....");

        Assert.Equal(2, board.LibertiesOf(0));
        Assert.Equal(6, board.LibertiesOf(12));
        Assert.Equal([12, 13], board.GroupOf(12));
    }

    [Fact]
    public void WithoutDeadGroups_RemovesOnlyTheColorsGroupsWithoutLiberties()
    {
        // White's corner stone on 0 has no liberty; its stone on 24 has two.
        var cleared = Diagram("OX...", "X....", ".....", ".....", "....O").WithoutDeadGroups(GoStone.White);

        Assert.Equal([GoStone.Empty, GoStone.White], new[] { cleared.StoneAt(0), cleared.StoneAt(24) });
    }

    [Fact]
    public void WithoutDeadGroups_NoneDead_ReturnsTheSameBoard()
    {
        var board = Diagram("OX...", "X....", ".....", ".....", "....O");

        Assert.Same(board, board.WithoutDeadGroups(GoStone.Black));
    }

    [Fact]
    public void AreaScore_GivesAnEmptyRegionToTheOneColorItTouches()
    {
        Assert.Equal((9, 0), Diagram("X..", "XX.", "...").AreaScore());
        Assert.Equal((3, 3), Diagram("X.O", "X.O", "X.O").AreaScore());
        Assert.Equal((0, 0), new GoBoard(3).AreaScore());
    }

    [Fact]
    public void Equals_IsByContent()
    {
        Assert.Equal(Diagram("X..", "...", "..O"), new GoBoard(3).With(0, GoStone.Black).With(8, GoStone.White));
        Assert.NotEqual(Diagram("X..", "...", "..O"), Diagram("O..", "...", "..X"));
        Assert.Equal(Diagram("X..", "...", "..O").GetHashCode(), Diagram("X..", "...", "..O").GetHashCode());
    }

    [Fact]
    public void Constructor_AZeroSide_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => new GoBoard(0));

    internal static GoBoard Diagram(params string[] rows)
    {
        var board = new GoBoard(rows.Length);

        for (var point = 0; point < board.PointCount; point++)
        {
            var mark = rows[point / rows.Length][point % rows.Length];
            board = mark switch
            {
                'X' => board.With(point, GoStone.Black),
                'O' => board.With(point, GoStone.White),
                _ => board,
            };
        }

        return board;
    }
}
