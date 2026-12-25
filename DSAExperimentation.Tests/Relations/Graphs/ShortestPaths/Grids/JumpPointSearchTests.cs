using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths.Grids;

public sealed class JumpPointSearchTests
{
    private const int Seed = 20261225;
    private const int Trials = 300;

    [Fact]
    public void Distance_EveryBoardOfThreeByThree_IsTheFewestSteps()
    {
        const int Boards = 1 << 9;

        for (var board = 0; board < Boards; board++)
        {
            var isOpen = new bool[3, 3];

            foreach (var (row, col) in FloodedBoard.CellsOf(isOpen))
            {
                isOpen[row, col] = ((board >> ((3 * row) + col)) & 1) == 1;
            }

            AssertDistances(isOpen);
        }
    }

    [Fact]
    public void Distance_RandomBoards_IsTheFewestSteps()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trials; trial++)
        {
            AssertDistances(FloodedBoard.Random(random, random.Next(1, 9), random.Next(1, 9), openShare: 0.7));
        }
    }

    [Fact]
    public void Distance_StepsThatAreNotTheFourOrthogonal_AreRefused()
    {
        var grid = new Grid(new[,] { { true, true }, { true, true } }, GridDirections.Octilinear);

        Assert.Throws<ArgumentException>(() => JumpPointSearch.Distance(grid, new(0, 0), new(1, 1)));
    }

    // On an open board a run goes on to the edge unless it passes the target's row or column, so few cells are ever entered.
    [Fact]
    public void JumpPoints_AnOpenBoard_StopOnlyWhereATurnCouldBeNeeded()
    {
        var grid = new Grid(rows: 9, cols: 9);
        var points = new JumpPoints(grid, new(6, 7));

        var fromStart = Listed(points.Successors(new(new(2, 3), null)));

        Assert.Contains((new GridCell(6, 3), 4), fromStart);
        Assert.All(fromStart, run => Assert.Equal(run.Steps, Math.Abs(run.Cell.Row - 2) + Math.Abs(run.Cell.Col - 3)));
        Assert.InRange(fromStart.Count, 1, 4);
        Assert.Contains((new GridCell(6, 7), 4), Listed(points.Successors(new(new(6, 3), GridStep.Down))));
    }

    private static List<(GridCell Cell, int Steps)> Listed(ListEdges<ArrivedCell, int> runs) =>
        [.. Enumerable.Range(0, runs.Count).Select(runs.Get).Select(run => (run.Target.Cell, run.Data))];

    private static void AssertDistances(bool[,] isOpen)
    {
        var grid = new Grid(isOpen);

        foreach (var start in FloodedBoard.CellsOf(isOpen))
        {
            var expected = FloodedBoard.StepsFrom(isOpen, start);

            foreach (var target in FloodedBoard.CellsOf(isOpen))
            {
                Assert.Equal(expected[target.Row, target.Col], JumpPointSearch.Distance(grid, start, target));
            }
        }
    }
}
