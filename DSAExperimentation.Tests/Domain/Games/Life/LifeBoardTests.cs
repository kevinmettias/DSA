using System.Collections.Immutable;
using DSAExperimentation.Domain.Games.Life;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Games.Life;

// Life as its patterns behave: LC 289's first example on a bounded board, a block that stays, a
// blinker of period two, and a glider that crosses an 8x8 torus one cell diagonally every four
// generations and so returns after 32, not before. A single live cell under B1/S grows into its
// neighborhood, four cells under von Neumann's and eight under Moore's. Random boards, bounded and
// toroidal, are held to a reference that counts neighbors with its own index arithmetic.
public sealed partial class LifeBoardTests
{
    private const int GliderSide = 8;
    private const int GliderLap = 4 * GliderSide;
    private const int RandomBoards = 100;

    [Fact]
    public void Step_LeetCodeExample_IsItsNextGeneration()
    {
        var board = new LifeBoard<ConwayLife>(new GridRegion(4, 3, wraps: false), GridDirections.Octilinear);
        bool[] cells = Cells("010", "001", "111", "000");

        Assert.Equal(Cells("000", "101", "011", "010"), board.After(cells, 1));
    }

    [Fact]
    public void After_BlockAndBlinker_StayAndOscillate()
    {
        var board = new LifeBoard<ConwayLife>(new GridRegion(5, 5, wraps: false), GridDirections.Octilinear);
        var block = Cells("00000", "01100", "01100", "00000", "00000");
        var blinker = Cells("00000", "00000", "01110", "00000", "00000");

        Assert.Equal(block, board.After(block, 7));
        Assert.Equal(Cells("00000", "00100", "00100", "00100", "00000"), board.After(blinker, 1));
        Assert.Equal(blinker, board.After(blinker, 2));
    }

    [Fact]
    public void After_GliderOnATorus_ReturnsAfterALapAndNotBefore()
    {
        var board = new LifeBoard<ConwayLife>(new GridRegion(GliderSide, GliderSide, wraps: true), GridDirections.Octilinear);
        var glider = Cells("01000000", "00100000", "11100000", "00000000", "00000000", "00000000", "00000000", "00000000");
        var moved = Cells("00000000", "00100000", "00010000", "01110000", "00000000", "00000000", "00000000", "00000000");

        Assert.Equal(moved, board.After(glider, 4));
        Assert.Equal(glider, board.After(glider, GliderLap));
        Assert.All(Enumerable.Range(1, GliderLap - 1), generation => Assert.NotEqual(glider, board.After(glider, generation)));
    }

    [Fact]
    public void Step_SeedOnOne_GrowsIntoItsNeighborhood()
    {
        var region = new GridRegion(3, 3, wraps: false);
        var single = Cells("000", "010", "000");

        Assert.Equal(Cells("010", "101", "010"), new LifeBoard<BornOnOne>(region, GridDirections.Orthogonal).After(single, 1));
        Assert.Equal(Cells("111", "101", "111"), new LifeBoard<BornOnOne>(region, GridDirections.Octilinear).After(single, 1));
    }

    [Fact]
    public void Step_SeedOnOneOnTheHexagonalGrid_GrowsIntoItsSixNeighbors()
    {
        // A 3x3 rhombus in axial coordinates, r as rows: the center touches the cells left and right
        // of it, above and below it, up and right, and down and left.
        var board = new LifeBoard<BornOnOne>(new GridRegion(3, 3, wraps: false), HexDirections.AxialNeighbors);

        Assert.Equal(Cells("011", "101", "110"), board.After(Cells("000", "010", "000"), 1));
    }

    [Fact]
    public void Constructor_MoreThanEightNeighbors_Throws() =>
        Assert.Throws<ArgumentException>(() => new LifeBoard<ConwayLife>(new GridRegion(5, 5, wraps: false), GridDirections.WithinChebyshev(2)));

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void Step_RandomBoards_AgreeWithAReferenceCount(bool wraps, bool vonNeumann)
    {
        var random = new Random(wraps ? 289 : 1970);
        var neighborhood = vonNeumann ? GridDirections.Orthogonal : GridDirections.Octilinear;

        for (var trial = 0; trial < RandomBoards; trial++)
        {
            var rows = random.Next(1, 7);
            var columns = random.Next(1, 7);
            var cells = Enumerable.Range(0, rows * columns).Select(_ => random.Next(2) == 1).ToArray();
            var board = new LifeBoard<HighLife>(new GridRegion(rows, columns, wraps), neighborhood);

            Assert.Equal(Reference(cells, rows, columns, wraps, neighborhood), board.After(cells, 1));
        }
    }

    // HighLife's rule read from the definition: count each step's cell, wrapping or skipping, then
    // born on 3 or 6 and surviving on 2 or 3.
    private static bool[] Reference(bool[] cells, int rows, int columns, bool wraps, ImmutableArray<GridStep> neighborhood)
    {
        var next = new bool[cells.Length];

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var live = 0;

                foreach (var step in neighborhood)
                {
                    var r = row + step.DeltaRow;
                    var c = column + step.DeltaCol;
                    var offTheBoard = r < 0 || r >= rows || c < 0 || c >= columns;

                    if (wraps)
                    {
                        (r, c) = (((r % rows) + rows) % rows, ((c % columns) + columns) % columns);
                    }
                    else if (offTheBoard)
                    {
                        continue;
                    }

                    live += cells[(r * columns) + c] ? 1 : 0;
                }

                var alive = cells[(row * columns) + column];
                next[(row * columns) + column] = alive ? live is 2 or 3 : live is 3 or 6;
            }
        }

        return next;
    }

    private static bool[] Cells(params string[] rows) => [.. rows.SelectMany(row => row.Select(cell => cell == '1'))];

    // Seeds' cousin B1/S: born on one live neighbor, never surviving.
    private readonly struct BornOnOne : ILifeLikeRule
    {
        public static string Rulestring => "B1/S";
    }
}
