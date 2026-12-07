using DSAExperimentation.Domain.Games.Life;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Games.Life;

// Range 1 on Moore's box without the middle is Conway's Life: random boards, bounded and toroidal, step
// as LifeBoard steps them, and range 1 on the diamond under B2..2 and S1..2 steps as LifeBoard does
// under B2/S12 on von Neumann's four. A lone cell counts itself only when the rule counts the middle; a
// dying cell is neither counted as live nor born, and a lone cell under a three-state rule dies through
// its dying state while its neighbors are born and theirs after. Bosco's rule on a torus and on a
// bounded board, and a four-state diamond rule on a torus, keep the live counts a separate Python
// program found generation by generation, from boards both draw with the same linear congruential
// generator; and so, on Z^n, do Bays's three-dimensional Lives 4555 on a torus and 5766 on a bounded
// cube, a three-state diamond rule of range 2 on a torus of three unequal sides, a range-3 rule on a
// line, and a diamond rule on a four-dimensional torus. Under 5766 a 2x2x2 block is still: each of its
// cells has 7 live neighbors, within 5 to 7, and no cell outside touches 6.
public sealed partial class LargerThanLifeBoardTests
{
    private const int RandomBoards = 50;
    private const int Generations = 8;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void After_RangeOneBoxWithoutTheMiddle_IsConwaysLife(bool wraps)
    {
        var region = new GridRegion(9, 11, wraps);

        AssertSteppedAlike(
            new LargerThanLifeBoard(region, LargerThanLifeRule.Parse("R1,C0,M0,S2..3,B3..3,NM")),
            new LifeBoard<ConwayLife>(region, GridDirections.Octilinear),
            new Random(1996));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void After_RangeOneDiamondWithoutTheMiddle_IsTheVonNeumannLifeLikeRule(bool wraps)
    {
        var region = new GridRegion(8, 7, wraps);

        AssertSteppedAlike(
            new LargerThanLifeBoard(region, LargerThanLifeRule.Parse("R1,C0,M0,S1..2,B2..2,NN")),
            new LifeBoard<BirthTwoSurvivalOneTwo>(region, GridDirections.Orthogonal),
            new Random(1949));
    }

    [Theory]
    [InlineData("R1,C0,M1,S1..1,B9..9,NM", 1)]
    [InlineData("R1,C0,M0,S1..1,B9..9,NM", 0)]
    public void After_ALoneCell_CountsItselfOnlyWithTheMiddle(string rulestring, int center)
    {
        var board = new LargerThanLifeBoard(new GridRegion(3, 3, wraps: false), LargerThanLifeRule.Parse(rulestring));

        Assert.Equal(center, board.After([0, 0, 0, 0, 1, 0, 0, 0, 0], 1)[4]);
    }

    [Fact]
    public void After_ADyingCell_IsNeitherCountedNorBorn()
    {
        // 1x3 under R1,C3,M0,S1..8,B1..1,NM: the dying cell on the left sees one live cell, which would
        // bring a dead cell to life, but it only dies; the live cell in the middle counts no live
        // neighbor, so it starts to die; the dead cell on the right sees one and is born.
        var board = new LargerThanLifeBoard(new GridRegion(1, 3, wraps: false), LargerThanLifeRule.Parse("R1,C3,M0,S1..8,B1..1,NM"));

        Assert.Equal([0, 2, 1], board.After([2, 1, 0], 1));
    }

    [Fact]
    public void After_ALoneCellUnderAThreeStateRule_DiesThroughItsDyingState()
    {
        var board = new LargerThanLifeBoard(new GridRegion(5, 5, wraps: false), LargerThanLifeRule.Parse("R1,C3,M0,S1..8,B1..1,NM"));
        var cells = Rows("00000", "00000", "00100", "00000", "00000");

        Assert.Equal(Rows("00000", "01110", "01210", "01110", "00000"), board.After(cells, 1));
        Assert.Equal(Rows("10001", "01110", "01010", "01110", "10001"), board.After(cells, 2));
    }

    [Fact]
    public void After_BoscosRuleOnATorus_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [726, 52, 50, 51, 57, 69, 70, 50, 32, 0, 0, 0],
            LiveCounts(LargerThanLifeRule.BoscosRule, new Seeding(new LatticeBox([32, 32], wraps: true), Seed: 2026, Percent: 30), 12));

    [Fact]
    public void After_BoscosRuleOnABoundedBoard_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [243, 151, 125, 92, 86, 89, 84, 83, 83, 84, 89, 97],
            LiveCounts(LargerThanLifeRule.BoscosRule, new Seeding(new LatticeBox([24, 24], wraps: false), Seed: 7, Percent: 35), 12));

    [Fact]
    public void After_AFourStateDiamondRule_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [226, 103, 102, 117, 126, 129, 151, 157, 165, 164, 156, 165, 147, 163, 150],
            LiveCounts(LargerThanLifeRule.Parse("R2,C4,M0,S3..6,B4..5,NN"), new Seeding(new LatticeBox([20, 20], wraps: true), Seed: 99, Percent: 40), 15));

    [Fact]
    public void After_BaysLife4555OnATorus_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [104, 108, 103, 98, 81, 123, 75, 93, 89, 94],
            LiveCounts(LargerThanLifeRule.Parse("R1,C0,M0,S4..5,B5..5,NM"), new Seeding(new LatticeBox([8, 8, 8], wraps: true), Seed: 4555, Percent: 20), 10));

    [Fact]
    public void After_BaysLife5766OnABoundedCube_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [63, 60, 57, 45, 32, 25, 19, 15, 12, 8],
            LiveCounts(LargerThanLifeRule.Parse("R1,C0,M0,S5..7,B6..6,NM"), new Seeding(new LatticeBox([7, 7, 7], wraps: false), Seed: 5766, Percent: 25), 10));

    [Fact]
    public void After_AThreeStateDiamondInThreeDimensions_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [97, 20, 49, 43, 97, 18, 44, 39, 110, 8],
            LiveCounts(LargerThanLifeRule.Parse("R2,C3,M1,S3..9,B4..6,NN"), new Seeding(new LatticeBox([5, 6, 7], wraps: true), Seed: 23, Percent: 30), 10));

    [Fact]
    public void After_ARangeThreeRuleOnALine_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [23, 25, 26, 26, 27, 29, 29, 28, 29, 30],
            LiveCounts(LargerThanLifeRule.Parse("R3,C0,M0,S2..4,B3..3,NM"), new Seeding(new LatticeBox([64], wraps: false), Seed: 1, Percent: 40), 10));

    [Fact]
    public void After_ADiamondRuleInFourDimensions_KeepsTheLiveCountsFoundInPython() =>
        Assert.Equal(
            [34, 28, 26, 36, 17, 16, 20, 13],
            LiveCounts(LargerThanLifeRule.Parse("R1,C0,M0,S2..3,B3..3,NN"), new Seeding(new LatticeBox([3, 3, 3, 3], wraps: true), Seed: 4, Percent: 35), 8));

    [Fact]
    public void After_ACubeUnderBaysLife5766_IsStill()
    {
        var box = new LatticeBox([4, 4, 4], wraps: false);
        var board = new LargerThanLifeBoard(box, LargerThanLifeRule.Parse("R1,C0,M0,S5..7,B6..6,NM"));
        var cells = Enumerable.Range(0, box.CellCount).Select(cell => InTheMiddleCube(box.PointOf(cell)) ? 1 : 0).ToArray();

        Assert.Equal(cells, board.After(cells, 5));
    }

    // Whether a point of a 4x4x4 box lies in its middle 2x2x2 cube.
    private static bool InTheMiddleCube(LatticeVector point) =>
        Enumerable.Range(0, point.Dimensions).All(axis => point.Coordinate(axis) is 1 or 2);

    private static void AssertSteppedAlike<TRule>(LargerThanLifeBoard larger, LifeBoard<TRule> life, Random random)
        where TRule : struct, ILifeLikeRule
    {
        for (var board = 0; board < RandomBoards; board++)
        {
            var cells = Enumerable.Range(0, life.Region.CellCount).Select(_ => random.Next(2) == 1).ToArray();

            Assert.Equal(life.After(cells, Generations).Select(live => live ? 1 : 0), larger.After([.. cells.Select(live => live ? 1 : 0)], Generations));
        }
    }

    // The live cells after each generation, from a board drawn as the Python program draws it.
    private static int[] LiveCounts(LargerThanLifeRule rule, Seeding seeding, int generations)
    {
        var board = new LargerThanLifeBoard(seeding.Box, rule);
        var cells = seeding.Draw();
        var counts = new int[generations];

        for (var generation = 0; generation < generations; generation++)
        {
            cells = board.After(cells, 1);
            counts[generation] = cells.Count(LargerThanLifeRule.IsLive);
        }

        return counts;
    }

    private static int[] Rows(params string[] rows) => [.. rows.SelectMany(row => row.Select(state => state - '0'))];

    // A board drawn cell by cell, the last axis fastest, from the linear congruential generator x' = (1103515245 x
    // + 12345) mod 2^31: a cell is live when x' / 2^16 mod 100 falls below the percent.
    private readonly record struct Seeding(LatticeBox Box, int Seed, int Percent)
    {
        private const long Multiplier = 1103515245;
        private const long Increment = 12345;
        private const long Modulus = 1L << 31;
        private const int HighBits = 16;
        private const int Hundred = 100;

        public int[] Draw()
        {
            var cells = new int[Box.CellCount];
            long state = Seed;

            for (var cell = 0; cell < cells.Length; cell++)
            {
                state = ((state * Multiplier) + Increment) % Modulus;
                cells[cell] = (state >> HighBits) % Hundred < Percent ? 1 : 0;
            }

            return cells;
        }
    }

    // B2/S12 on von Neumann's four, the Life-like rule range 1's diamond writes as B2..2 and S1..2.
    private readonly struct BirthTwoSurvivalOneTwo : ILifeLikeRule
    {
        public static string Rulestring => "B2/S12";
    }
}
