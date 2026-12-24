namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// The dense real matrix as this library holds it, a double[,] of rows by columns, with the operations its consumers
// share: writing a closed-form entry out as a matrix, and composing two linear maps.
/// <summary>Dense real matrices held as rows by columns.</summary>
public static class RealMatrix
{
    private const string DifferentInnerSizes = "The left matrix's columns and the right matrix's rows differ in number.";

    /// <summary>Writes a closed-form entry out as a matrix.</summary>
    /// <param name="rows">How many rows it has.</param>
    /// <param name="columns">How many columns it has.</param>
    /// <param name="entry">The entry at a row and a column.</param>
    /// <returns>The matrix.</returns>
    public static double[,] Tabulate(int rows, int columns, Func<int, int, double> entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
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

    /// <summary>Multiplies two matrices.</summary>
    /// <param name="left">The left factor, which acts second.</param>
    /// <param name="right">The right factor, which acts first.</param>
    /// <returns>The product.</returns>
    /// <exception cref="ArgumentException">The inner sizes differ.</exception>
    public static double[,] Product(double[,] left, double[,] right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var inner = right.GetLength(0);

        if (left.GetLength(1) != inner)
        {
            throw new ArgumentException(DifferentInnerSizes, nameof(right));
        }

        var product = new double[left.GetLength(0), right.GetLength(1)];

        for (var row = 0; row < product.GetLength(0); row++)
        {
            for (var middle = 0; middle < inner; middle++)
            {
                for (var column = 0; column < product.GetLength(1); column++)
                {
                    product[row, column] += left[row, middle] * right[middle, column];
                }
            }
        }

        return product;
    }

    /// <summary>Swaps a matrix's rows and columns.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <returns>Its transpose.</returns>
    public static double[,] Transpose(double[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        return Tabulate(matrix.GetLength(1), matrix.GetLength(0), (row, column) => matrix[column, row]);
    }

    /// <summary>Tells whether two matrices have the same shape and agree entry by entry.</summary>
    /// <param name="left">The first matrix.</param>
    /// <param name="right">The second matrix.</param>
    /// <param name="tolerance">How far apart two entries may be.</param>
    /// <returns><see langword="true"/> when every pair of entries is within the tolerance.</returns>
    public static bool AreClose(double[,] left, double[,] right, double tolerance)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return left.GetLength(0) == right.GetLength(0)
            && left.GetLength(1) == right.GetLength(1)
            && left.Cast<double>().Zip(right.Cast<double>()).All(pair => Math.Abs(pair.First - pair.Second) <= tolerance);
    }
}
