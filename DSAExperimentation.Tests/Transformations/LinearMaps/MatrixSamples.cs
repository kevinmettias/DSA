namespace DSAExperimentation.Tests.Transformations.LinearMaps;

// Matrices with known answers, and the arithmetic the tests need to check an answer without the engines.
internal static class MatrixSamples
{
    // A sound answer solves a problem that differs from the one given by about this much for each row.
    public const double Roundoff = 16 * 2.220446049250313e-16;

    public static double[,] Random(int rows, int columns, int seed)
    {
        var random = new Random(seed);

        return Tabulate(rows, columns, (_, _) => (2 * random.NextDouble()) - 1);
    }

    public static double[,] Tabulate(int rows, int columns, Func<int, int, double> entry)
    {
        var matrix = new double[rows, columns];

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                matrix[row, column] = entry(row, column);
            }
        }

        return matrix;
    }

    public static double[,] Hilbert(int size) => Tabulate(size, size, (row, column) => 1.0 / (row + column + 1));

    // -u'' on a line of points, with u held at 0 past both ends: eigenvalues 2 - 2cos(k pi/(n+1)).
    public static double[,] SecondDifference(int size) =>
        Tabulate(size, size, (row, column) => Math.Abs(row - column) switch { 0 => 2.0, 1 => -1.0, _ => 0.0 });

    public static double[,] Product(double[,] left, double[,] right) =>
        Tabulate(left.GetLength(0), right.GetLength(1), (row, column) =>
            Enumerable.Range(0, right.GetLength(0)).Sum(index => left[row, index] * right[index, column]));

    public static double[] Product(double[,] matrix, IReadOnlyList<double> vector) =>
        [.. Enumerable.Range(0, matrix.GetLength(0)).Select(row => vector.Select((entry, column) => matrix[row, column] * entry).Sum())];

    public static double[,] Transposed(double[,] matrix) =>
        Tabulate(matrix.GetLength(1), matrix.GetLength(0), (row, column) => matrix[column, row]);

    public static double Largest(double[,] matrix) => matrix.Cast<double>().Max(Math.Abs);

    public static double Distance(double[,] left, double[,] right)
    {
        Assert.Equal((left.GetLength(0), left.GetLength(1)), (right.GetLength(0), right.GetLength(1)));

        return left.Cast<double>().Zip(right.Cast<double>(), (first, second) => Math.Abs(first - second)).Max();
    }

    public static double Distance(IReadOnlyList<double> left, IReadOnlyList<double> right)
    {
        Assert.Equal(left.Count, right.Count);

        return left.Zip(right, (first, second) => Math.Abs(first - second)).Max();
    }

    public static void AssertOrthonormalColumns(double[,] matrix)
    {
        var size = matrix.GetLength(1);
        var identity = Tabulate(size, size, (row, column) => row == column ? 1 : 0);

        Assert.True(Distance(identity, Product(Transposed(matrix), matrix)) <= matrix.GetLength(0) * Roundoff);
    }

    // Rosser (1951): a symmetric matrix made to be hard, with an eigenvalue twice, two that differ by 0.02,
    // one that is 0, and two of opposite sign.
    public static readonly double[,] Rosser =
    {
        { 611, 196, -192, 407, -8, -52, -49, 29 },
        { 196, 899, 113, -192, -71, -43, -8, -44 },
        { -192, 113, 899, 196, 61, 49, 8, 52 },
        { 407, -192, 196, 611, 8, 44, 59, -23 },
        { -8, -71, 61, 8, 411, -599, 208, 208 },
        { -52, -43, 49, 44, -599, 411, 208, 208 },
        { -49, -8, 8, 59, 208, 208, 99, -911 },
        { 29, -44, 52, -23, 208, 208, -911, 99 },
    };

    public static readonly double[] RosserEigenvalues =
    [
        -10 * Math.Sqrt(10405), 0, 510 - (100 * Math.Sqrt(26)), 1000, 1000, 510 + (100 * Math.Sqrt(26)), 1020, 10 * Math.Sqrt(10405),
    ];
}
