namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// The dense real matrix as this library holds it, a double[,] of rows by columns, with the operations its consumers
// share: writing a closed-form entry out as a matrix, and composing two linear maps.
/// <summary>Dense real matrices held as rows by columns.</summary>
public static class RealMatrix
{
    private const string DifferentInnerSizes = "The left matrix's columns and the right matrix's rows differ in number.";
    private const string NotSquare = "Only a square matrix has a determinant.";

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

    // Elimination with the largest entry of each column as its pivot. A row swap changes the sign, and adding a multiple of
    // one row to another changes nothing, so the pivots' product is the determinant up to the swaps.
    /// <summary>Computes the determinant, the factor by which the map scales signed volume.</summary>
    /// <param name="matrix">A square matrix.</param>
    /// <returns>Its determinant; 1 when it has no rows.</returns>
    /// <exception cref="ArgumentException">The matrix is not square.</exception>
    public static double Determinant(double[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = matrix.GetLength(0);

        if (matrix.GetLength(1) != size)
        {
            throw new ArgumentException(NotSquare, nameof(matrix));
        }

        var work = (double[,])matrix.Clone();
        var determinant = 1.0;

        for (var pivot = 0; pivot < size; pivot++)
        {
            var largest = Enumerable.Range(pivot, size - pivot).MaxBy(row => Math.Abs(work[row, pivot]));

            if (work[largest, pivot] == 0)
            {
                return 0;
            }

            determinant *= largest == pivot ? work[pivot, pivot] : -work[largest, pivot];
            Eliminate(work, pivot, largest);
        }

        return determinant;
    }

    // Swaps the chosen row into place and clears the pivot's column beneath it.
    private static void Eliminate(double[,] work, int pivot, int chosen)
    {
        var size = work.GetLength(0);

        for (var column = pivot; column < size; column++)
        {
            (work[pivot, column], work[chosen, column]) = (work[chosen, column], work[pivot, column]);
        }

        for (var row = pivot + 1; row < size; row++)
        {
            var factor = work[row, pivot] / work[pivot, pivot];

            for (var column = pivot; column < size; column++)
            {
                work[row, column] -= factor * work[pivot, column];
            }
        }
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
