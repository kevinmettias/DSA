using DSAExperimentation.Algorithms.Search.GameSearch.Threats;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.TicTacToe;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Games.PositionalGames.InARow;

using Cubic = BitboardGame<FreePlacement>;

// The rows counted by Golomb and Hales's formula, against the m,n,k generator, on a torus, where rows of
// three on a board of side three are the lines of the affine plane, and on hexagons. And the game they
// make: in three dimensions the first player takes the center and wins by threats alone.
public sealed partial class LatticeLinesTests
{
    [Theory]
    [InlineData(2, 3, 8)]
    [InlineData(3, 3, 49)]
    [InlineData(3, 4, 76)]
    [InlineData(4, 3, 272)]
    [InlineData(4, 4, 520)]
    [InlineData(2, 5, 12)]
    public void OfEveryDirection_ACube_HasAsManyRowsAsTheFormula(int dimensions, int side, int rows)
    {
        Assert.Equal((Power(side + 2, dimensions) - Power(side, dimensions)) / 2, rows);
        Assert.Equal(rows, LatticeLines.OfEveryDirection(Box(dimensions, side, wraps: false), side).Count);

        static int Power(int number, int exponent) => Enumerable.Repeat(number, exponent).Aggregate(1, (product, factor) => product * factor);
    }

    [Fact]
    public void OfEveryDirection_ThePlane_IsTheMnkGames()
    {
        AssertSameSets(MnkGame<TicTacToeBoard>.Lines, LatticeLines.OfEveryDirection(new([3, 3], wraps: false), 3));
        AssertSameSets(MnkGame<ConnectFourBoard>.Lines, LatticeLines.OfEveryDirection(new([6, 7], wraps: false), 4));
        AssertSameSets(MnkGame<GomokuBoard>.Lines, LatticeLines.OfEveryDirection(new([15, 15], wraps: false), 5));
    }

    [Fact]
    public void OfEveryDirection_ATorusOfSideThree_IsTheAffinePlane()
    {
        var plane = new AffinePlaneOrder3();
        var lines = plane.Lines.Select(line => plane.Points.Where(point => plane.IsIncident(point, line)).ToArray()).ToList();

        AssertSameSets(new WinningSets(9, lines), LatticeLines.OfEveryDirection(Box(2, 3, wraps: true), 3));
    }

    [Fact]
    public void Along_ARunThatMeetsItself_IsNoRow()
    {
        Assert.Equal(0, LatticeLines.OfEveryDirection(Box(2, 3, wraps: true), 4).Count);
        Assert.Equal(1, LatticeLines.Along(new([5], wraps: true), [new LatticeVector(1)], 5).Count);
        Assert.Equal(5, LatticeLines.Along(new([5], wraps: true), [new LatticeVector(1)], 4).Count);
    }

    // On a rhombus of hexagons, side by side in axial coordinates, each of three directions has rows.
    [Fact]
    public void Along_TheHexagonsDirections_LeavesOutTheLongDiagonal()
    {
        LatticeVector[] steps = [.. HexDirections.Neighbors.Select(step => new LatticeVector(step.DeltaR, step.DeltaQ))];

        Assert.Equal(3 + 3 + 1, LatticeLines.Along(Box(2, 3, wraps: false), steps, 3).Count);
    }

    [Fact]
    public void OfEveryDirection_CubicTicTacToe_IsWonByThreatsFromTheCenter()
    {
        const int Center = 13;
        var box = Box(3, 3, wraps: false);
        var game = new Cubic(BoardMask.Full(box.CellCount), LatticeLines.OfEveryDirection(box, 3));
        var threats = new ContinuousThreats<Cubic, Cubic, WinAtOnce<Cubic, BitboardPosition, int>, BitboardPosition, int>(game, game, new(game), 4);

        foreach (var reply in Enumerable.Range(0, box.CellCount).Where(cell => cell != Center))
        {
            var position = new BitboardPosition(1UL << Center, 1UL << reply, IsLost: false);
            Assert.True(threats.TryFind(position, out _), $"The reply at {reply} is not beaten.");
        }
    }

    private static LatticeBox Box(int dimensions, int side, bool wraps) => new([.. Enumerable.Repeat(side, dimensions)], wraps);

    private static void AssertSameSets(WinningSets expected, WinningSets actual)
    {
        Assert.Equal(expected.CellCount, actual.CellCount);
        Assert.Equal(Written(expected), Written(actual));

        static IEnumerable<string> Written(WinningSets sets) =>
            Enumerable.Range(0, sets.Count).Select(set => string.Join(' ', sets.CellsOf(set).ToArray().Order())).Order(StringComparer.Ordinal);
    }
}
