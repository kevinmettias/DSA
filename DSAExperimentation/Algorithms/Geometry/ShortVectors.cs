namespace DSAExperimentation.Algorithms.Geometry;

// Finds a lattice's vectors of one length (Fincke and Pohst, 1985). The lattice is given by its Gram
// matrix, the products of its basis vectors, whole numbers here so that lengths are exact. Completing the
// square one coordinate at a time writes the squared length as a sum of squares, each bounding the next
// coordinate once the later ones are fixed, so the search visits few points outside the ball. Rounding only
// decides how far to look, always a little further than needed; whether a vector has the length is settled
// in whole numbers.
/// <summary>Finds the vectors of a given length in a lattice.</summary>
public static class ShortVectors
{
    // Enough room for the rounding of a few dozen steps in the bounds.
    private const double Slack = 1e-6;

    /// <summary>Lists the vectors whose squared length is a given number.</summary>
    /// <param name="gram">The products of the basis vectors, symmetric and positive definite.</param>
    /// <param name="squaredLength">The squared length, 0 or more.</param>
    /// <returns>Each vector by its coordinates in the basis; both a vector and its negative are listed.</returns>
    /// <exception cref="ArgumentException">The matrix is not that of a basis.</exception>
    public static List<int[]> OfSquaredLength(long[,] gram, long squaredLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(squaredLength);
        var found = new List<int[]>();
        var squares = CompletedSquares(gram);
        Search(new(gram, squares, squaredLength, found), new int[gram.GetLength(0)], gram.GetLength(0) - 1, squaredLength);

        return found;
    }

    /// <summary>Multiplies two vectors of a lattice.</summary>
    /// <param name="gram">The products of the basis vectors.</param>
    /// <param name="left">One vector's coordinates.</param>
    /// <param name="right">The other's.</param>
    /// <returns>Their product.</returns>
    public static long Product(long[,] gram, ReadOnlySpan<int> left, ReadOnlySpan<int> right)
    {
        var product = 0L;

        for (var row = 0; row < left.Length; row++)
        {
            for (var column = 0; column < right.Length && left[row] != 0; column++)
            {
                product += left[row] * gram[row, column] * right[column];
            }
        }

        return product;
    }

    private static void Search(Target target, int[] vector, int coordinate, double left)
    {
        if (coordinate < 0)
        {
            if (Product(target.Gram, vector, vector) == target.SquaredLength)
            {
                target.Found.Add([.. vector]);
            }

            return;
        }

        var center = 0.0;

        for (var later = coordinate + 1; later < vector.Length; later++)
        {
            center -= target.Squares[coordinate, later] * vector[later];
        }

        var reach = Math.Sqrt(Math.Max(0, left) / target.Squares[coordinate, coordinate]) + Slack;

        for (var value = (int)Math.Ceiling(center - reach); value <= center + reach; value++)
        {
            vector[coordinate] = value;
            Search(target, vector, coordinate - 1, left - (target.Squares[coordinate, coordinate] * (value - center) * (value - center)));
        }

        vector[coordinate] = 0;
    }

    // The matrix as a sum of squares: entry (i, i) times the square of x_i plus the entries (i, j) times x_j.
    private static double[,] CompletedSquares(long[,] gram)
    {
        var size = gram.GetLength(0);
        var squares = new double[size, size];
        Array.Copy(gram, squares, gram.Length);

        for (var pivot = 0; pivot < size; pivot++)
        {
            if (gram.GetLength(1) != size || squares[pivot, pivot] <= Slack)
            {
                throw new ArgumentException("The matrix must be square and positive definite.", nameof(gram));
            }

            for (var row = pivot + 1; row < size; row++)
            {
                for (var column = row; column < size; column++)
                {
                    squares[row, column] -= squares[pivot, row] * squares[pivot, column] / squares[pivot, pivot];
                }
            }

            for (var column = pivot + 1; column < size; column++)
            {
                squares[pivot, column] /= squares[pivot, pivot];
            }
        }

        return squares;
    }

    private sealed record Target(long[,] Gram, double[,] Squares, long SquaredLength, List<int[]> Found);
}
