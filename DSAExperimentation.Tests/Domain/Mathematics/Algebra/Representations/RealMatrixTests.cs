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

    // The second and third need a row swap, and the last cancels exactly.
    [Fact]
    public void Determinant_KnownValues()
    {
        Assert.Equal(1, RealMatrix.Determinant(new double[0, 0]));
        Assert.Equal(-6, RealMatrix.Determinant(new double[,] { { 0, 2 }, { 3, 0 } }), 12);
        Assert.Equal(-3, RealMatrix.Determinant(new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 10 } }), 9);
        Assert.Equal(24, RealMatrix.Determinant(new double[,] { { 0, 0, 2 }, { 3, 0, 0 }, { 0, 4, 0 } }), 12);
        Assert.Equal(0, RealMatrix.Determinant(new double[,] { { 1, 2 }, { 2, 4 } }));
        Assert.Throws<ArgumentException>(() => RealMatrix.Determinant(new double[2, 3]));
    }

    [Fact]
    public void Determinant_OfAProduct_IsTheProductAndTheArgumentIsLeftAlone()
    {
        double[,] left = { { 2, -1, 0 }, { 1, 3, 5 }, { 4, 0, -2 } };
        double[,] right = { { 0, 1, 1 }, { -3, 2, 1 }, { 1, 1, 4 } };

        Assert.Equal(
            RealMatrix.Determinant(left) * RealMatrix.Determinant(right), RealMatrix.Determinant(RealMatrix.Product(left, right)), 9);
        Assert.Equal(new double[,] { { 0, 1, 1 }, { -3, 2, 1 }, { 1, 1, 4 } }, right);
    }
}
