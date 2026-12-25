using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths.Grids;

public sealed class AnyAngleSearchTests
{
    private const int Seed = 20261225;
    private const int Trials = 300;
    private const int Side = 6;
    private const double Rounding = 1e-9;

    // Between the two bounds the search promises: no shorter than the shortest path along clear lines, found by relaxing
    // every pair of cells that see each other, and no longer than the steps from cell to cell.
    [Fact]
    public void Between_RandomBoards_IsClearAndBetweenTheShortestLinesAndTheSteps()
    {
        var random = new Random(Seed);
        var (found, turned, missing) = (0, 0, 0);

        for (var trial = 0; trial < Trials; trial++)
        {
            var isOpen = FloodedBoard.Random(random, Side, Side, openShare: 0.7);
            var grid = new Grid(isOpen);
            var (start, target) = (new GridCell(random.Next(Side), random.Next(Side)), new GridCell(random.Next(Side), random.Next(Side)));
            var steps = FloodedBoard.StepsFrom(isOpen, start)[target.Row, target.Col];

            var path = AnyAngleSearch.Between(grid, start, target);

            Assert.Equal(steps is null, path is null);

            if (path is null)
            {
                missing++;
                continue;
            }

            var legs = path.Corners.Zip(path.Corners.Skip(1)).ToArray();
            Assert.Equal((start, target), (path.Corners[0], path.Corners[^1]));
            Assert.All(legs, leg => Assert.True(LineOfSight.IsClear(grid, leg.First, leg.Second)));
            Assert.Equal(legs.Sum(leg => Apart(leg.First, leg.Second)), path.Length, Rounding);
            Assert.InRange(path.Length, AlongLines(grid, isOpen, start, target) - Rounding, steps!.Value + Rounding);
            found++;
            turned += legs.Length > 1 ? 1 : 0;
        }

        Assert.InRange(missing, Trials / 10, Trials);
        Assert.InRange(turned, Trials / 10, found);
    }

    [Fact]
    public void Between_AnOpenBoard_IsOneStraightLine()
    {
        var path = AnyAngleSearch.Between(new Grid(rows: 4, cols: 5), new(0, 0), new(3, 4));

        Assert.NotNull(path);
        Assert.Equal(5, path.Length);
        Assert.Equal([new GridCell(0, 0), new GridCell(3, 4)], path.Corners);
    }

    private static double AlongLines(Grid grid, bool[,] isOpen, GridCell start, GridCell target)
    {
        GridCell[] cells = [.. FloodedBoard.CellsOf(isOpen).Where(cell => isOpen[cell.Row, cell.Col])];
        var lines = (from one in cells from other in cells where LineOfSight.IsClear(grid, one, other) select (one, other)).ToArray();
        var lengths = cells.ToDictionary(cell => cell, cell => cell == start ? 0 : double.PositiveInfinity);

        for (var isChanging = true; isChanging;)
        {
            isChanging = false;

            foreach (var (one, other) in lines)
            {
                if (lengths[one] + Apart(one, other) < lengths[other])
                {
                    lengths[other] = lengths[one] + Apart(one, other);
                    isChanging = true;
                }
            }
        }

        return lengths[target];
    }

    private static double Apart(GridCell one, GridCell other) =>
        Math.Sqrt(Math.Pow(one.Row - other.Row, 2) + Math.Pow(one.Col - other.Col, 2));
}
