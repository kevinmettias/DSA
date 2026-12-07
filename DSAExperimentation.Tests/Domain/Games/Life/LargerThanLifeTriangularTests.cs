using DSAExperimentation.Domain.Games.Life;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Games.Life;

// Larger than Life on the triangular tiling, the box of range r the cells within r steps across
// vertices and the diamond those within r across edges. On a full torus each cell counts its whole
// neighborhood, so a rule surviving at exactly that count keeps the board and one a count short clears
// it: 12, 36 and 72 cells across vertices at ranges 1 to 3, and 3, 9 and 18 across edges, as a separate
// Python program found, deriving neighbors from shared corners. Live counts generation by generation
// match that program's for a vertex rule on a torus, an edge rule on a bounded grid, and a three-state
// vertex rule of range 2 counting the middle on a torus, from boards both draw with the same linear
// congruential generator.
public sealed partial class LargerThanLifeTriangularTests
{
    [Theory]
    [InlineData(1, 'M', 12)]
    [InlineData(2, 'M', 36)]
    [InlineData(3, 'M', 72)]
    [InlineData(1, 'N', 3)]
    [InlineData(2, 'N', 9)]
    [InlineData(3, 'N', 18)]
    public void After_AFullTorus_CountsEachCellsWholeNeighborhood(int range, char shape, int neighbors)
    {
        var grid = new TriangularGrid(12, 16, wraps: true);
        var full = Enumerable.Repeat(1, grid.CellCount).ToArray();
        var survivingThere = new LargerThanLifeBoard(grid, LargerThanLifeRule.Parse($"R{range},C0,M0,S{neighbors}..{neighbors},B0..0,N{shape}"));
        var survivingShort = new LargerThanLifeBoard(grid, LargerThanLifeRule.Parse($"R{range},C0,M0,S{neighbors - 1}..{neighbors - 1},B0..0,N{shape}"));

        Assert.Equal(full, survivingThere.After(full, 1));
        Assert.Equal(new int[grid.CellCount], survivingShort.After(full, 1));
    }

    [Fact]
    public void After_AVertexRuleOnATorus_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [71, 60, 61, 58, 57, 73, 56, 54, 70, 51, 67, 72],
            LiveCounts(new TriangularGrid(12, 16, wraps: true), LargerThanLifeRule.Parse("R1,C0,M0,S2..4,B4..5,NM"), seed: 3, percent: 35, generations: 12));

    [Fact]
    public void After_AnEdgeRuleOnABoundedGrid_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [65, 64, 69, 65, 67, 62, 66, 67, 63, 62, 66, 64],
            LiveCounts(new TriangularGrid(10, 12, wraps: false), LargerThanLifeRule.Parse("R1,C0,M0,S1..2,B2..2,NN"), seed: 8, percent: 40, generations: 12));

    [Fact]
    public void After_AThreeStateRuleOfRangeTwo_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [16, 34, 38, 44, 24, 45, 37, 34, 52, 12, 12, 26],
            LiveCounts(new TriangularGrid(10, 14, wraps: true), LargerThanLifeRule.Parse("R2,C3,M1,S5..12,B6..9,NM"), seed: 21, percent: 30, generations: 12));

    // The live cells after each generation, from a board drawn cell by cell from the linear
    // congruential generator x' = (1103515245 x + 12345) mod 2^31, a cell live when x' / 2^16 mod 100
    // falls below the percent.
    private static int[] LiveCounts(TriangularGrid grid, LargerThanLifeRule rule, int seed, int percent, int generations)
    {
        var board = new LargerThanLifeBoard(grid, rule);
        var cells = new int[grid.CellCount];
        long state = seed;

        for (var cell = 0; cell < cells.Length; cell++)
        {
            state = ((state * 1103515245) + 12345) % (1L << 31);
            cells[cell] = (state >> 16) % 100 < percent ? 1 : 0;
        }

        var counts = new int[generations];

        for (var generation = 0; generation < generations; generation++)
        {
            cells = board.After(cells, 1);
            counts[generation] = cells.Count(LargerThanLifeRule.IsLive);
        }

        return counts;
    }
}
