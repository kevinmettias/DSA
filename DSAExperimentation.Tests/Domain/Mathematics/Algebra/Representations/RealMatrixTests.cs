using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed partial class RealMatrixTests
{
    private static readonly double[,] TwoByThree = { { 1, 2, 3 }, { 4, 5, 6 } };
    private static readonly double[,] ThreeByTwo = { { 1, 0 }, { -1, 2 }, { 0, 3 } };

    [Fact]
    public void Tabulate_WritesRowsByColumns() =>
        Assert.Equal(TwoByThree, RealMatrix.Tabulate(2, 3, (row, column) => (3 * row) + column + 1));

    [Fact]
    public void Product_ComposesRectangularMatrices()
    {
        Assert.Equal(new double[,] { { -1, 13 }, { -1, 28 } }, RealMatrix.Product(TwoByThree, ThreeByTwo));
        Assert.Equal(new double[,] { { 1, 2, 3 }, { 7, 8, 9 }, { 12, 15, 18 } }, RealMatrix.Product(ThreeByTwo, TwoByThree));
    }

    [Fact]
    public void Product_DifferentInnerSizes_Throws() =>
        Assert.Throws<ArgumentException>(() => RealMatrix.Product(TwoByThree, TwoByThree));

    [Fact]
    public void Transpose_SwapsRowsAndColumns() =>
        Assert.Equal(new double[,] { { 1, 4 }, { 2, 5 }, { 3, 6 } }, RealMatrix.Transpose(TwoByThree));

    [Fact]
    public void AreClose_AsksForOneShapeAndEveryEntryWithinTheTolerance()
    {
        Assert.True(RealMatrix.AreClose(new double[,] { { 1, 2 } }, new double[,] { { 1.05, 1.95 } }, 0.1));
        Assert.False(RealMatrix.AreClose(new double[,] { { 1, 2 } }, new double[,] { { 1, 2.2 } }, 0.1));
        Assert.False(RealMatrix.AreClose(new double[,] { { 1, 2 } }, new double[,] { { 1 }, { 2 } }, 0.1));
        Assert.False(RealMatrix.AreClose(new double[,] { { 1, 2 } }, new double[,] { { 1, 2 }, { 0, 0 } }, 0.1));
        Assert.False(RealMatrix.AreClose(new double[,] { { 1, 2 } }, new double[,] { { 1, 2, 0 } }, 0.1));
    }
}
