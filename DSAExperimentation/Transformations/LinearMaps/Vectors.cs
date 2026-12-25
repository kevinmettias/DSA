namespace DSAExperimentation.Transformations.LinearMaps;

// The three operations on coordinate vectors that every iterative method is made of.
internal static class Vectors
{
    private const double SmallestSafeSquare = 1e-280;

    public static double Dot(ReadOnlySpan<double> left, ReadOnlySpan<double> right)
    {
        var sum = 0.0;

        for (var index = 0; index < left.Length; index++)
        {
            sum += left[index] * right[index];
        }

        return sum;
    }

    // The squares of a long or a very short vector do not fit a double when the length itself does, so it is
    // then measured in units of its largest entry.
    public static double Length(ReadOnlySpan<double> vector)
    {
        var square = Dot(vector, vector);

        if (square > SmallestSafeSquare && double.IsFinite(square))
        {
            return Math.Sqrt(square);
        }

        var largest = 0.0;

        foreach (var entry in vector)
        {
            largest = Math.Max(largest, Math.Abs(entry));
        }

        if (largest == 0 || !double.IsFinite(largest))
        {
            return largest;
        }

        square = 0;

        foreach (var entry in vector)
        {
            square += entry / largest * (entry / largest);
        }

        return largest * Math.Sqrt(square);
    }

    public static void AddMultiple(Span<double> target, double factor, ReadOnlySpan<double> vector)
    {
        for (var index = 0; index < target.Length; index++)
        {
            target[index] += factor * vector[index];
        }
    }

    public static double[] RowOf(double[,] matrix, int row)
    {
        var entries = new double[matrix.GetLength(1)];

        for (var column = 0; column < entries.Length; column++)
        {
            entries[column] = matrix[row, column];
        }

        return entries;
    }

    public static double[] ColumnOf(double[,] matrix, int column)
    {
        var entries = new double[matrix.GetLength(0)];

        for (var row = 0; row < entries.Length; row++)
        {
            entries[row] = matrix[row, column];
        }

        return entries;
    }

    public static void RequireSize(int size, int right, int solution)
    {
        if (right != size || solution != size)
        {
            throw new ArgumentException("There must be as many right-hand sides and unknowns as equations.");
        }
    }

    public static int SideOf(double[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        return matrix.GetLength(0) == matrix.GetLength(1)
            ? matrix.GetLength(0)
            : throw new ArgumentException("The matrix must be square.", nameof(matrix));
    }
}
