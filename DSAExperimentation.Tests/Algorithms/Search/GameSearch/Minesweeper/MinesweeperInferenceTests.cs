using DSAExperimentation.Algorithms.Search.GameSearch.Minesweeper;
using DSAExperimentation.Domain.Games.Minesweeper;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Minesweeper;

// The patterns players learn: 1-2-1 along an edge proves the two outer cells mined and the middle one
// safe, and a lone 1 between two cells proves neither. A cell no number touches stays undetermined,
// numbers that cannot all hold are reported, and on random small boards every certainty agrees with
// trying every placement of mines on the hidden cells.
public sealed partial class MinesweeperInferenceTests
{
    private const int RandomBoards = 300;

    [Fact]
    public void TryInfer_OneTwoOne_ProvesTheOuterCellsMinedAndTheMiddleSafe()
    {
        // Top row hidden, bottom row revealed showing 1 2 1.
        var board = Classic(2, 3);
        bool[] revealed = [false, false, false, true, true, true];
        int[] clues = [0, 0, 0, 1, 2, 1];

        Assert.True(MinesweeperInference.TryInfer(board, revealed, clues, out var certainty));
        Assert.Equal(
            [CellCertainty.Mine, CellCertainty.Safe, CellCertainty.Mine, CellCertainty.Safe, CellCertainty.Safe, CellCertainty.Safe],
            certainty);
    }

    [Fact]
    public void TryInfer_ALoneOneBetweenTwoCells_ProvesNeither()
    {
        var board = Classic(1, 3);
        bool[] revealed = [false, true, false];

        Assert.True(MinesweeperInference.TryInfer(board, revealed, [0, 1, 0], out var certainty));
        Assert.Equal([CellCertainty.Undetermined, CellCertainty.Safe, CellCertainty.Undetermined], certainty);
    }

    [Fact]
    public void TryInfer_ACellNoNumberTouches_StaysUndetermined()
    {
        var board = Classic(1, 4);
        bool[] revealed = [true, false, false, false];

        Assert.True(MinesweeperInference.TryInfer(board, revealed, [0, 0, 0, 0], out var certainty));
        Assert.Equal([CellCertainty.Safe, CellCertainty.Safe, CellCertainty.Undetermined, CellCertainty.Undetermined], certainty);
    }

    [Fact]
    public void TryInfer_NumbersThatCannotAllHold_AreReported()
    {
        var board = Classic(1, 3);
        bool[] revealed = [true, false, true];

        Assert.False(MinesweeperInference.TryInfer(board, revealed, [1, 0, 0], out var certainty));
        Assert.All(certainty, cell => Assert.Equal(CellCertainty.Undetermined, cell));
    }

    [Fact]
    public void TryInfer_RandomBoards_AgreeWithEveryPlacement()
    {
        var random = new Random(2000);

        for (var trial = 0; trial < RandomBoards; trial++)
        {
            var rows = random.Next(1, 5);
            var columns = random.Next(1, 5);
            var board = Classic(rows, columns);
            var cells = rows * columns;
            var mines = Enumerable.Range(0, cells).Select(_ => random.Next(4) == 0).ToArray();
            var revealed = Enumerable.Range(0, cells).Select(cell => !mines[cell] && random.Next(2) == 0).ToArray();
            var clues = Enumerable.Range(0, cells).Select(cell => board.MinesAround(mines, cell)).ToArray();

            Assert.True(MinesweeperInference.TryInfer(board, revealed, clues, out var certainty));
            Assert.Equal(ByEveryPlacement(board, revealed, clues), certainty);
        }
    }

    // Every placement of mines on the hidden cells, kept when it agrees with every revealed number.
    private static CellCertainty[] ByEveryPlacement(MinesweeperBoard board, bool[] revealed, int[] clues)
    {
        var hidden = Enumerable.Range(0, revealed.Length).Where(cell => !revealed[cell]).ToArray();
        var seenMine = new bool[revealed.Length];
        var seenSafe = new bool[revealed.Length];

        for (var placement = 0; placement < 1 << hidden.Length; placement++)
        {
            var mines = new bool[revealed.Length];

            for (var index = 0; index < hidden.Length; index++)
            {
                mines[hidden[index]] = ((placement >> index) & 1) != 0;
            }

            if (Enumerable.Range(0, revealed.Length).Any(cell => revealed[cell] && board.MinesAround(mines, cell) != clues[cell]))
            {
                continue;
            }

            foreach (var cell in hidden)
            {
                seenMine[cell] |= mines[cell];
                seenSafe[cell] |= !mines[cell];
            }
        }

        return
        [
            .. Enumerable.Range(0, revealed.Length).Select(cell =>
                revealed[cell] || !seenMine[cell] ? CellCertainty.Safe
                : !seenSafe[cell] ? CellCertainty.Mine
                : CellCertainty.Undetermined),
        ];
    }

    internal static MinesweeperBoard Classic(int rows, int columns) =>
        new(new GridRegion(rows, columns, wraps: false), GridDirections.Octilinear);
}
