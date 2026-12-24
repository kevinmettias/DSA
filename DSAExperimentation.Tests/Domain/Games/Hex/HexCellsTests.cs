using System.Numerics;
using DSAExperimentation.Domain.Games.Hex;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Games.Hex;

// The masks against the grid's own neighbors, cell by cell on every side a word holds, and each player's
// two sides against the rows and columns they are.
public sealed partial class HexCellsTests
{
    public static TheoryData<int> Sides => [.. Enumerable.Range(1, 8)];

    [Theory]
    [MemberData(nameof(Sides))]
    public void Around_EveryCell_IsTheGridsNeighbors(int side)
    {
        var cells = new HexCells(side);
        var region = new GridRegion(side, side, wraps: false);

        for (var cell = 0; cell < side * side; cell++)
        {
            var neighbors = new List<int>();
            region.AddNeighbors(cell, HexDirections.AxialNeighbors, neighbors);

            Assert.Equal(neighbors.Aggregate(0UL, (mask, neighbor) => mask | (1UL << neighbor)), cells.Around(1UL << cell));
        }
    }

    [Theory]
    [MemberData(nameof(Sides))]
    public void NearSideAndFarSide_AreTheRowsAndColumnsJoined(int side)
    {
        var cells = new HexCells(side);

        for (var cell = 0; cell < side * side; cell++)
        {
            var bit = 1UL << cell;
            Assert.Equal(cell / side == 0, (cells.NearSide(HexPlayer.Vertical) & bit) != 0);
            Assert.Equal(cell / side == side - 1, (cells.FarSide(HexPlayer.Vertical) & bit) != 0);
            Assert.Equal(cell % side == 0, (cells.NearSide(HexPlayer.Horizontal) & bit) != 0);
            Assert.Equal(cell % side == side - 1, (cells.FarSide(HexPlayer.Horizontal) & bit) != 0);
        }

        Assert.Equal(side * side, BitOperations.PopCount(cells.All));
    }

    [Fact]
    public void StonesOfAndOpponentOf_ReadThePlayersOwn()
    {
        var position = new HexPosition(0b0011, 0b0100);

        Assert.Equal(0b0011UL, HexCells.StonesOf(position, HexPlayer.Vertical));
        Assert.Equal(0b0100UL, HexCells.StonesOf(position, HexCells.OpponentOf(HexPlayer.Vertical)));
        Assert.Equal(HexPlayer.Vertical, HexCells.OpponentOf(HexPlayer.Horizontal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    public void Constructor_ASideNoWordHolds_Throws(int side) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new HexCells(side));

    [Fact]
    public void DefaultValue_IsTheBoardOfOneCell()
    {
        var cells = default(HexCells);

        Assert.Equal((1, 1UL), (cells.Side, cells.All));
        Assert.Equal(0UL, cells.Around(1));
        Assert.All([HexPlayer.Vertical, HexPlayer.Horizontal], player => Assert.Equal((1UL, 1UL), (cells.NearSide(player), cells.FarSide(player))));
        Assert.Equal(new HexCells(1), cells);
    }
}
