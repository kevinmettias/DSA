using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The dynamic rectangle loop adds each step's delta before totalling its rectangle.
public sealed partial class RectangleQueryRunTests
{
    private static readonly int[][] Matrix = [[1, 2], [3, 4]];
    private static readonly (int Row, int Column, int Delta)[] Deltas = [(0, 0, 10), (1, 1, 5)];
    private static readonly (int Top, int Left, int Bottom, int Right)[] Rectangles = [(0, 0, 0, 0), (0, 0, 1, 1)];
    private static readonly int[] Totals = [11, 25];

    [Fact]
    public void Of_EachStep_SeesItsOwnDelta() =>
        Assert.Equal(Totals, RectangleQueryRun.Of(new MatrixScan<int, Addition<int>>(Matrix), new RectangleQueryWorkload(Matrix, Deltas, Rectangles)));
}
