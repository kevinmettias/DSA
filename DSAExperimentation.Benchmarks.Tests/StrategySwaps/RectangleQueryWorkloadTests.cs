using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The rectangle workload: a square matrix, one step per cell, and every rectangle inside the matrix and ordered.
public sealed partial class RectangleQueryWorkloadTests
{
    private const int Side = 9;

    [Fact]
    public void Build_TheMatrixIsSquare() => Assert.All(RectangleQueryWorkload.Build(Side).Matrix, row => Assert.Equal(Side, row.Length));

    [Fact]
    public void Build_OneStepPerCell() => Assert.Equal((Side * Side, Side * Side), (RectangleQueryWorkload.Build(Side).Deltas.Length, RectangleQueryWorkload.Build(Side).Rectangles.Length));

    [Fact]
    public void Build_EveryRectangleIsOrderedInsideTheMatrix() =>
        Assert.All(RectangleQueryWorkload.Build(Side).Rectangles, rectangle => Assert.True(IsOrderedInside(rectangle)));

    private static bool IsOrderedInside((int Top, int Left, int Bottom, int Right) rectangle) =>
        rectangle.Top >= 0 && rectangle.Left >= 0 && rectangle.Top <= rectangle.Bottom && rectangle.Left <= rectangle.Right && rectangle.Bottom < Side && rectangle.Right < Side;
}
