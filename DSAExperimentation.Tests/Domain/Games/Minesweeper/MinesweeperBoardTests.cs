using DSAExperimentation.Domain.Games.Minesweeper;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Games.Minesweeper;

// Boards drawn row by row, * for a mine: the numbers count the king's eight neighbors, a torus counts
// across its edges, revealing an empty cell opens the whole area up to the numbers around it, and a
// mine ends the game opening nothing else. The three Windows levels are presets.
public sealed partial class MinesweeperBoardTests
{
    [Fact]
    public void MinesAround_CountsTheKingsEightNeighbors()
    {
        var mines = Mines("*..", ".*.", "...");
        var board = Classic(3, 3, wraps: false);

        Assert.Equal(
            [1, 2, 1, 2, 1, 1, 1, 1, 1],
            Enumerable.Range(0, 9).Select(cell => board.MinesAround(mines, cell)));
    }

    [Fact]
    public void MinesAround_OnATorus_CountsAcrossTheEdges()
    {
        var mines = Mines("*...", "....", "....", "....");

        Assert.Equal(1, Classic(4, 4, wraps: true).MinesAround(mines, 15));
        Assert.Equal(0, Classic(4, 4, wraps: false).MinesAround(mines, 15));
    }

    [Fact]
    public void Reveal_AnEmptyCell_OpensTheAreaUpToItsNumbers()
    {
        // A column of mines walls the left column off: the cascade opens the right two columns, stops
        // at the numbers beside the mines, and leaves the left column's safe cells hidden.
        var mines = Mines(".*..", ".*..", ".*..", ".*..");
        var board = Classic(4, 4, wraps: false);
        var revealed = new bool[16];

        Assert.True(board.Reveal(mines, 3, revealed));
        Assert.Equal(Cells("..XX", "..XX", "..XX", "..XX"), revealed);
        Assert.False(board.IsCleared(mines, revealed));
    }

    [Fact]
    public void Reveal_OneMineInACorner_ClearsTheRestInOneCascade()
    {
        var mines = Mines("*..", "...", "...");
        var board = Classic(3, 3, wraps: false);
        var revealed = new bool[9];

        Assert.True(board.Reveal(mines, 8, revealed));
        Assert.Equal(Cells(".XX", "XXX", "XXX"), revealed);
        Assert.True(board.IsCleared(mines, revealed));
    }

    [Fact]
    public void Reveal_AMine_EndsTheGameAndOpensNothingElse()
    {
        var mines = Mines("*..", "...", "...");
        var revealed = new bool[9];

        Assert.False(Classic(3, 3, wraps: false).Reveal(mines, 0, revealed));
        Assert.Equal(Cells("X..", "...", "..."), revealed);
    }

    [Fact]
    public void Levels_AreWindowsBeginnerIntermediateAndExpert()
    {
        Assert.Equal(new MinesweeperLevel(9, 9, 10), MinesweeperLevel.Beginner);
        Assert.Equal(new MinesweeperLevel(16, 16, 40), MinesweeperLevel.Intermediate);
        Assert.Equal(new MinesweeperLevel(16, 30, 99), MinesweeperLevel.Expert);
        Assert.Equal(0.20625, MinesweeperLevel.Expert.Density, precision: 5);
    }

    private static MinesweeperBoard Classic(int rows, int columns, bool wraps) =>
        new(new GridRegion(rows, columns, wraps), GridDirections.Octilinear);

    private static bool[] Mines(params string[] rows) => [.. rows.SelectMany(row => row.Select(cell => cell == '*'))];

    private static bool[] Cells(params string[] rows) => [.. rows.SelectMany(row => row.Select(cell => cell == 'X'))];
}
