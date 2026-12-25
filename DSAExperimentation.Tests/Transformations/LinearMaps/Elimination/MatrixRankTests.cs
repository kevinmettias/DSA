using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// Rank does not change when a matrix is multiplied by a nonzero number, whatever its size.
public sealed class MatrixRankTests
{
    [Theory]
    [InlineData(1e-200)]
    [InlineData(1e-13)]
    [InlineData(1.0)]
    [InlineData(1e13)]
    [InlineData(1e200)]
    public void Of_IsUnchangedByScaling(double scale)
    {
        // Row three is 0.1 of row one plus 0.2 of row two, inexactly in binary.
        double[][] dependent = [[1, 2, 3], [4, 5, 6], [0.9, 1.2, 1.5]];
        double[][] independent = [[1, 2, 3], [4, 5, 6], [7, 8, 10]];

        Assert.Equal(2, MatrixRank.Of(Scaled(dependent, scale)));
        Assert.Equal(3, MatrixRank.Of(Scaled(independent, scale)));
    }

    // The second row is i times the first, which no real number is: over the reals the two rows are independent.
    [Fact]
    public void Of_ComplexRows_CountsThoseIndependentOverTheComplexNumbers()
    {
        var i = Complex.ImaginaryOne;

        Assert.Equal(1, MatrixRank.Of([[Complex.One, i], [i, -1.0]]));
        Assert.Equal(2, MatrixRank.Of([[Complex.One, i], [i, 1.0]]));
        Assert.Equal(1, MatrixRank.Of([[Complex.One, 2.0, i], [new(1, 1), new(2, 2), new(-1, 1)]]));
        Assert.Equal(0, MatrixRank.Of(new Complex[0][]));
    }

    [Fact]
    public void Of_CountsIndependentRowsOfRectangularMatrices()
    {
        Assert.Equal(0, MatrixRank.Of(Array.Empty<double[]>()));
        Assert.Equal(0, MatrixRank.Of([[0, 0], [0, 0]]));
        Assert.Equal(1, MatrixRank.Of([[1, 2, 3], [2, 4, 6]]));
        Assert.Equal(2, MatrixRank.Of([[1, 0], [0, 1], [1, 1]]));
        Assert.Throws<ArgumentException>(() => MatrixRank.Of([[1, 2], [3]]));
    }

    private static double[][] Scaled(double[][] matrix, double scale) =>
        [.. matrix.Select(row => row.Select(entry => entry * scale).ToArray())];
}
