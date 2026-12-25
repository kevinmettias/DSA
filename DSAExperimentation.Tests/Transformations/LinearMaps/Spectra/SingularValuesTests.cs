using DSAExperimentation.Transformations.LinearMaps.Spectra;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Spectra;

public sealed class SingularValuesTests
{
    [Fact]
    public void Values_OfASmallMatrixAreTheOnesFoundByHand()
    {
        // AA' = [[9, 12], [12, 41]], whose eigenvalues are 45 and 5.
        var values = SingularValues.Of(new double[,] { { 3, 0 }, { 4, 5 } }).Values;

        Assert.Equal(Math.Sqrt(45), values[0], 12);
        Assert.Equal(Math.Sqrt(5), values[1], 12);
    }

    // Läuchli's matrix: its columns' products are 1 and 1 + e², which rounding makes equal, so that the small stretch is
    // lost to any method that squares.
    [Fact]
    public void Values_KeepAStretchThatSquaringWouldLose()
    {
        const double Small = 1e-9;
        var values = SingularValues.Of(new[,] { { 1, 1 }, { Small, 0 }, { 0, Small } }).Values;

        Assert.Equal(Math.Sqrt(2), values[0], 12);
        Assert.Equal(1, values[1] / Small, 6);
    }

    [Theory]
    [InlineData(4, 4)]
    [InlineData(12, 5)]
    [InlineData(5, 12)]
    [InlineData(1, 6)]
    public void Of_TakesTheMatrixApartIntoTurnsAndStretches(int rows, int columns)
    {
        var matrix = Random(rows, columns, rows + (10 * columns));
        var singular = SingularValues.Of(matrix);

        AssertOrthonormalColumns(singular.Left);
        AssertOrthonormalColumns(singular.Right);
        Assert.Equal(singular.Values.OrderDescending(), singular.Values);
        Assert.True(Distance(matrix, singular.Nearest(int.MaxValue)) <= 12 * Roundoff);
        Assert.Equal(Math.Min(rows, columns), singular.Rank);
    }

    // The condition numbers of Hilbert's matrices, as every table of them has them.
    [Theory]
    [InlineData(3, 524.0567775860627)]
    [InlineData(4, 15513.738738929662)]
    [InlineData(5, 476607.2502425855)]
    public void Condition_OfHilbertsMatrices(int size, double condition) =>
        Assert.Equal(1, SingularValues.Of(Hilbert(size)).Condition / condition, 8);

    // The products of a tall and a wide matrix have the rank of the narrow place between them.
    [Theory]
    [InlineData(1.0)]
    [InlineData(1e-170)]
    [InlineData(1e170)]
    public void Rank_CountsTheIndependentColumns(double unit)
    {
        var matrix = Product(Random(9, 3, 1), Random(3, 7, 2));
        var singular = SingularValues.Of(Tabulate(9, 7, (row, column) => unit * matrix[row, column]));

        Assert.Equal(3, singular.Rank);
        Assert.True(singular.Condition > 1e14);
        Assert.Equal(0, SingularValues.Of(new double[3, 2]).Rank);
    }

    // No matrix of the rank is nearer, and the distance is the first stretch left out (Eckart and Young, 1936).
    [Fact]
    public void Nearest_IsAsFarAsTheFirstStretchLeftOut()
    {
        var matrix = Random(8, 6, 11);
        var singular = SingularValues.Of(matrix);
        var nearest = singular.Nearest(2);
        var left = SingularValues.Of(Tabulate(8, 6, (row, column) => matrix[row, column] - nearest[row, column]));

        Assert.Equal(singular.Values[2], left.Values[0], 12);
        Assert.Equal(2, SingularValues.Of(nearest).Rank);
    }

    // Of the many best answers when columns depend on one another, the one with nothing along a vector sent to 0.
    [Fact]
    public void SolveLeastSquares_GivesTheShortestOfTheBestAnswers()
    {
        var singular = SingularValues.Of(new double[,] { { 1, 1 }, { 1, 1 }, { 1, 1 } });
        var solution = singular.SolveLeastSquares([1, 2, 6]);

        Assert.Equal(1.5, solution[0], 12);
        Assert.Equal(1.5, solution[1], 12);
        Assert.Equal([0.0, 0.0], SingularValues.Of(new double[3, 2]).SolveLeastSquares([1, 2, 6]));
    }

    [Fact]
    public void Of_RefusesAnEmptyMatrixAndOneThatIsNotFinite()
    {
        Assert.Throws<ArgumentException>(() => SingularValues.Of(new double[0, 3]));
        Assert.Throws<ArgumentException>(() => SingularValues.Of(new[,] { { double.PositiveInfinity } }));
    }
}
