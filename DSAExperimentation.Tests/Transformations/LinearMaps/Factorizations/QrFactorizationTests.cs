using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Factorizations;

public sealed class QrFactorizationTests
{
    // Longley (1967), from NIST's Statistical Reference Datasets: employment, then the deflator, the national product,
    // the unemployed, the armed forces, the population and the year. The predictors nearly depend on one another.
    private static readonly double[][] Longley =
    [
        [60323, 83.0, 234289, 2356, 1590, 107608, 1947],
        [61122, 88.5, 259426, 2325, 1456, 108632, 1948],
        [60171, 88.2, 258054, 3682, 1616, 109773, 1949],
        [61187, 89.5, 284599, 3351, 1650, 110929, 1950],
        [63221, 96.2, 328975, 2099, 3099, 112075, 1951],
        [63639, 98.1, 346999, 1932, 3594, 113270, 1952],
        [64989, 99.0, 365385, 1870, 3547, 115094, 1953],
        [63761, 100.0, 363112, 3578, 3350, 116219, 1954],
        [66019, 101.2, 397469, 2904, 3048, 117388, 1955],
        [67857, 104.6, 419180, 2822, 2857, 118734, 1956],
        [68169, 108.4, 442769, 2936, 2798, 120445, 1957],
        [66513, 110.8, 444546, 4681, 2637, 121950, 1958],
        [68655, 112.6, 482704, 3813, 2552, 123366, 1959],
        [69564, 114.2, 502601, 3931, 2514, 125368, 1960],
        [69331, 115.7, 518173, 4806, 2572, 127852, 1961],
        [70551, 116.9, 554894, 4007, 2827, 130081, 1962],
    ];

    private static readonly double[] CertifiedCoefficients =
    [
        -3482258.63459582, 15.0618722713733, -0.0358191792925910, -2.02022980381683, -1.03322686717359, -0.0511041056535807, 1829.15146461355,
    ];

    private const double CertifiedStandardDeviation = 304.854073561965;

    [Fact]
    public void SolveLeastSquares_ReproducesTheCertifiedValuesOfLongleysData()
    {
        var matrix = Tabulate(Longley.Length, 7, (row, column) => column == 0 ? 1 : Longley[row][column]);
        var coefficients = QrFactorization.Of(matrix).SolveLeastSquares([.. Longley.Select(row => row[0])], out var misfit);

        Assert.All(coefficients.Zip(CertifiedCoefficients), pair => Assert.Equal(1, pair.First / pair.Second, 6));
        Assert.Equal(1, misfit / Math.Sqrt(Longley.Length - 7) / CertifiedStandardDeviation, 9);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(6, 6)]
    [InlineData(20, 7)]
    public void Orthonormal_TimesUpperIsTheMatrix(int rows, int columns)
    {
        var matrix = Random(rows, columns, rows);
        var factorization = QrFactorization.Of(matrix);
        var upper = factorization.Upper();

        AssertOrthonormalColumns(factorization.Orthonormal());
        Assert.True(Distance(matrix, Product(factorization.Orthonormal(), upper)) <= rows * Roundoff);
        Assert.All(Enumerable.Range(0, columns).SelectMany(row => Enumerable.Range(0, row).Select(column => upper[row, column])), entry => Assert.Equal(0, entry));
    }

    // Mirrored onto the axis it all but lies on, a column would leave a difference of two equal numbers.
    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void Orthonormal_TimesUpperIsTheMatrixWhereAColumnAllButLiesOnTheAxis(double along)
    {
        double[,] matrix = { { along, 2 }, { 1e-9, 3 }, { 2e-9, 4 } };
        var factorization = QrFactorization.Of(matrix);

        AssertOrthonormalColumns(factorization.Orthonormal());
        Assert.True(Distance(matrix, Product(factorization.Orthonormal(), factorization.Upper())) <= 4 * Roundoff);
    }

    // What is left over stands at right angles to every column, which is what makes the fit the best one.
    [Fact]
    public void SolveLeastSquares_LeavesAMisfitAtRightAnglesToEveryColumn()
    {
        var matrix = Random(30, 5, 9);
        var right = Enumerable.Range(0, 30).Select(row => Math.Sin(row * row)).ToArray();
        var solution = QrFactorization.Of(matrix).SolveLeastSquares(right, out var misfit);
        double[] left = [.. right.Zip(Product(matrix, solution), (value, fitted) => value - fitted)];

        Assert.All(Product(Transposed(matrix), left), along => Assert.Equal(0, along, 12));
        Assert.Equal(misfit, Math.Sqrt(left.Sum(value => value * value)), 12);
    }

    [Fact]
    public void HasIndependentColumns_IsFalseForAColumnMadeOfOthers()
    {
        var matrix = Random(9, 3, 5);

        for (var row = 0; row < 9; row++)
        {
            matrix[row, 2] = (0.1 * matrix[row, 0]) - (0.7 * matrix[row, 1]);
        }

        var factorization = QrFactorization.Of(matrix);

        Assert.False(factorization.HasIndependentColumns);
        Assert.Throws<InvalidOperationException>(() => factorization.SolveLeastSquares(new double[9], out _));
        Assert.False(QrFactorization.Of(new double[3, 2]).HasIndependentColumns);
    }

    [Theory]
    [InlineData(1e-200)]
    [InlineData(1e200)]
    public void SolveLeastSquares_DoesNotDependOnTheUnit(double unit)
    {
        var matrix = Tabulate(3, 2, (row, column) => unit * (column == 0 ? 1 : row));
        var line = QrFactorization.Of(matrix).SolveLeastSquares([unit, 3 * unit, 5 * unit], out _);

        Assert.Equal(1, line[0], 12);
        Assert.Equal(2, line[1], 12);
    }

    [Fact]
    public void Of_RefusesFewerRowsThanColumns() => Assert.Throws<ArgumentException>(() => QrFactorization.Of(new double[2, 3]));
}
