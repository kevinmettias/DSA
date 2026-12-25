using System.Numerics;
using DSAExperimentation.Algorithms.Search.GameSearch.Minesweeper;
using DSAExperimentation.Domain.Games.Minesweeper;
using DSAExperimentation.Values.Numbers.Integers.Binomials;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Minesweeper;

// With the mine total, every layout is counted. A corner 1 on a 4x4 board with two mines in all puts
// one mine among its three neighbors and the other among the twelve cells no number touches: 3 x 12 =
// 36 layouts, each neighbor mined in 12 (1/3) and each untouched cell in 3 (1/12). The total decides
// untouched cells when none of it is left for them or all of them are needed, a total no layout has
// is reported, an untouched expert board has C(480, 99) layouts with C(479, 98) on each cell, and on
// random small boards, at the true total and one either side, the counts are those found by trying
// every layout of that many mines on the hidden cells. Forty separate 1s along a line, each between
// two hidden cells, make forty independent pairs: 2^40 layouts, each cell mined in 2^39, counted at
// once because each pair is searched alone, where searching them together would try 2^40 placements.
public sealed partial class MineLayoutsTests
{
    private const int RandomBoards = 300;
    private const int SeparatePairs = 40;

    // Decimal places a probability must match: a double's rounding, not the counts', is all that differs.
    private const int Digits = 12;

    // 1x4: a revealed 1 on the left, which proves its one neighbor mined, and two more hidden cells.
    private static readonly bool[] LeftOneRevealed = [true, false, false, false];
    private static readonly int[] LeftOneClues = [1, 0, 0, 0];

    [Fact]
    public void TryCount_ACornerOneAmongUntouchedCells_WeighsTheFrontierAndTheRest()
    {
        var layouts = CornerOneLayouts();

        Assert.Equal<(BigInteger, BigInteger, BigInteger, BigInteger, BigInteger)>(
            (36, 12, 12, 3, 0),
            (layouts.Count, layouts.WithMineAt(1), layouts.WithMineAt(5), layouts.WithMineAt(15), layouts.WithMineAt(0)));
    }

    [Theory]
    [InlineData(4, 1.0 / 3)]
    [InlineData(10, 1.0 / 12)]
    public void Probability_ACornerOneAmongUntouchedCells_IsEachCellsShare(int cell, double chance) =>
        Assert.Equal(chance, CornerOneLayouts().Probability(cell), Digits);

    [Theory]
    [InlineData(1, CellCertainty.Safe)]
    [InlineData(3, CellCertainty.Mine)]
    public void TryInfer_TheMineTotal_DecidesCellsNoNumberTouches(int mines, CellCertainty untouched)
    {
        Assert.True(MinesweeperInference.TryInfer(MinesweeperInferenceTests.Classic(1, 4), LeftOneRevealed, LeftOneClues, mines, out var certainty));
        Assert.Equal([CellCertainty.Safe, CellCertainty.Mine, untouched, untouched], certainty);
    }

    // The 1 needs a mine, so none in all is too few; three hidden cells cannot hold four.
    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void TryCount_AMineTotalNoLayoutHas_IsReported(int mines)
    {
        Assert.False(MinesweeperInference.TryCount(MinesweeperInferenceTests.Classic(1, 4), LeftOneRevealed, LeftOneClues, mines, out var layouts));
        Assert.Equal(BigInteger.Zero, layouts.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void TryInfer_AMineTotalNoLayoutHas_LeavesEveryCellUndetermined(int mines)
    {
        Assert.False(MinesweeperInference.TryInfer(MinesweeperInferenceTests.Classic(1, 4), LeftOneRevealed, LeftOneClues, mines, out var certainty));
        Assert.All(certainty, cell => Assert.Equal(CellCertainty.Undetermined, cell));
    }

    [Fact]
    public void TryCount_AnUntouchedExpertBoard_CountsEveryLayout()
    {
        var expert = MinesweeperLevel.Expert;
        var cells = expert.Rows * expert.Columns;

        Assert.True(MinesweeperInference.TryCount(MinesweeperInferenceTests.Classic(expert.Rows, expert.Columns), new bool[cells], new int[cells], expert.Mines, out var layouts));
        Assert.Equal(
            (BinomialRow.Exact(cells)[expert.Mines], BinomialRow.Exact(cells - 1)[expert.Mines - 1]),
            (layouts.Count, layouts.WithMineAt(cells - 1)));
        Assert.Equal(expert.Density, layouts.Probability(0), Digits);
    }

    [Fact]
    public void TryCount_ManySeparatePairs_CountsEachPairAlone()
    {
        // 1 x 120: a revealed 1 at every third cell from the second, so hidden cells 3j and 3j + 2 are
        // the j-th 1's two neighbors and no other number's; one mine per pair, forty in all.
        var cells = 3 * SeparatePairs;
        var revealed = Enumerable.Range(0, cells).Select(cell => cell % 3 == 1).ToArray();
        var clues = revealed.Select(isRevealed => isRevealed ? 1 : 0).ToArray();

        Assert.True(MinesweeperInference.TryCount(MinesweeperInferenceTests.Classic(1, cells), revealed, clues, SeparatePairs, out var layouts));
        Assert.Equal((BigInteger.Pow(2, SeparatePairs), BigInteger.Pow(2, SeparatePairs - 1)), (layouts.Count, layouts.WithMineAt(0)));
    }

    [Fact]
    public void TryCount_RandomBoards_AgreeWithEveryLayout()
    {
        var random = new Random(2001);

        for (var trial = 0; trial < RandomBoards; trial++)
        {
            var rows = random.Next(1, 5);
            var columns = random.Next(1, 5);
            var board = MinesweeperInferenceTests.Classic(rows, columns);
            var cells = rows * columns;
            var mines = Enumerable.Range(0, cells).Select(_ => random.Next(4) == 0).ToArray();
            var revealed = Enumerable.Range(0, cells).Select(cell => !mines[cell] && random.Next(2) == 0).ToArray();
            var clues = Enumerable.Range(0, cells).Select(cell => board.MinesAround(mines, cell)).ToArray();
            var total = Math.Max(0, mines.Count(mine => mine) + random.Next(-1, 2));
            var (count, withMine) = ByEveryLayout(board, revealed, clues, total);

            Assert.Equal(!count.IsZero, MinesweeperInference.TryCount(board, revealed, clues, total, out var layouts));
            Assert.Equal(count, layouts.Count);
            Assert.Equal(withMine, Enumerable.Range(0, cells).Select(layouts.WithMineAt));
        }
    }

    // 4x4 with two mines in all, only the top-left corner revealed, showing 1.
    private static MineLayouts CornerOneLayouts()
    {
        var revealed = new bool[16];
        revealed[0] = true;
        var clues = new int[16];
        clues[0] = 1;

        Assert.True(MinesweeperInference.TryCount(MinesweeperInferenceTests.Classic(4, 4), revealed, clues, mines: 2, out var layouts));
        return layouts;
    }

    // Every layout of the given number of mines on the hidden cells, kept when it agrees with every
    // revealed number: how many there are, and how many mine each cell.
    private static (BigInteger Count, BigInteger[] WithMine) ByEveryLayout(MinesweeperBoard board, bool[] revealed, int[] clues, int total)
    {
        var hidden = Enumerable.Range(0, revealed.Length).Where(cell => !revealed[cell]).ToArray();
        var withMine = new BigInteger[revealed.Length];
        var count = BigInteger.Zero;

        for (var layout = 0; layout < 1 << hidden.Length; layout++)
        {
            var mines = new bool[revealed.Length];

            for (var index = 0; index < hidden.Length; index++)
            {
                mines[hidden[index]] = ((layout >> index) & 1) != 0;
            }

            var agrees = Enumerable.Range(0, revealed.Length).All(cell => !revealed[cell] || board.MinesAround(mines, cell) == clues[cell]);

            if (agrees && BitOperations.PopCount((uint)layout) == total)
            {
                count++;

                foreach (var cell in hidden.Where(cell => mines[cell]))
                {
                    withMine[cell]++;
                }
            }
        }

        return (count, withMine);
    }
}
