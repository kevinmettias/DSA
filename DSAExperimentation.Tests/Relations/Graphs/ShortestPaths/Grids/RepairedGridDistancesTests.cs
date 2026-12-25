using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Graphs.ShortestPaths.Grids;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths.Grids;

public sealed class RepairedGridDistancesTests
{
    private const int Seed = 20261225;
    private const int Trials = 200;
    private const int Changes = 40;
    private const int Side = 32;

    [Fact]
    public void From_WhileCellsAreBlockedAndOpenedAndTheWalkerMoves_IsTheFewestSteps()
    {
        var random = new Random(Seed);
        var (reached, cutOff) = (0, 0);

        for (var trial = 0; trial < Trials; trial++)
        {
            var isOpen = FloodedBoard.Random(random, random.Next(1, 8), random.Next(1, 8), openShare: 0.7);
            var target = AnyCell(random, isOpen);
            var distances = new RepairedGridDistances(isOpen, target);

            for (var change = 0; change < Changes; change++)
            {
                for (var cells = random.Next(3); cells > 0; cells--)
                {
                    Toggle(isOpen, distances, AnyCell(random, isOpen));
                }

                var walker = AnyCell(random, isOpen);
                var expected = FloodedBoard.StepsFrom(isOpen, target)[walker.Row, walker.Col];

                Assert.Equal(expected, distances.From(walker));
                (reached, cutOff) = expected is null ? (reached, cutOff + 1) : (reached + 1, cutOff);
            }
        }

        Assert.InRange(reached, Trials, Trials * Changes);
        Assert.InRange(cutOff, Trials, Trials * Changes);
    }

    [Fact]
    public void CellsSettled_AChangeBesideTheWalker_IsFarFewerThanStartingAgain()
    {
        var isOpen = FloodedBoard.Random(new(Seed), Side, Side, openShare: 1);
        var (target, walker, ahead) = (new GridCell(0, 0), new GridCell(Side - 1, Side - 1), new GridCell(Side - 2, Side - 1));
        var distances = new RepairedGridDistances(isOpen, target);

        Assert.Equal(2 * (Side - 1), distances.From(walker));
        var first = distances.CellsSettled;
        distances.Block(ahead);
        Assert.Equal(2 * (Side - 1), distances.From(walker));

        Assert.InRange(first, 2 * (Side - 1), Side * Side);
        Assert.InRange(distances.CellsSettled - first, 0, Side / 4);
    }

    // On an open board only the cells on the way have both a short way back and a short way on.
    [Fact]
    public void CellsSettled_AWalkerNearTheTarget_IsOnlyTheWayBetween()
    {
        var distances = new RepairedGridDistances(FloodedBoard.Random(new(Seed), Side, Side, openShare: 1), new(Side / 2, Side / 2));

        Assert.Equal(4, distances.From(new(Side / 2, (Side / 2) + 4)));
        Assert.InRange(distances.CellsSettled, 4, 5);
    }

    [Fact]
    public void Constructor_CopiesTheBoard()
    {
        var isOpen = new[,] { { true, true, true } };
        var distances = new RepairedGridDistances(isOpen, new(0, 0));
        isOpen[0, 1] = false;

        Assert.Equal(2, distances.From(new(0, 2)));
    }

    [Fact]
    public void From_ACellOffTheBoard_IsRefused()
    {
        var distances = new RepairedGridDistances(new[,] { { true } }, new(0, 0));

        Assert.Throws<ArgumentOutOfRangeException>(() => distances.From(new(0, 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => distances.Block(new(-1, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RepairedGridDistances(new[,] { { true } }, new(1, 0)));
    }

    private static void Toggle(bool[,] isOpen, RepairedGridDistances distances, GridCell cell)
    {
        isOpen[cell.Row, cell.Col] ^= true;

        if (isOpen[cell.Row, cell.Col])
        {
            distances.Open(cell);
        }
        else
        {
            distances.Block(cell);
        }
    }

    private static GridCell AnyCell(Random random, bool[,] isOpen) =>
        new(random.Next(isOpen.GetLength(0)), random.Next(isOpen.GetLength(1)));
}
