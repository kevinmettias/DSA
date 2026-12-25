using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transformations.LinearMaps.Spectra;

// A symmetric matrix only stretches space along axes at right angles to one another. Jacobi's method
// (1846) turns the coordinates towards those axes, one pair at a time: each turn clears the pair's entry off
// the diagonal, always by the angle of at most 45 degrees, which makes the sweeps converge, and the product
// of the turns is the axes. An eigenvalue moves by at most the size of what is left off the diagonal, so
// equal eigenvalues cost no accuracy.
/// <summary>The eigenvalues of a real symmetric matrix and the axes that belong to them.</summary>
public sealed class SymmetricEigenbasis
{
    private const int MostSweeps = 100;

    // Entries this much smaller than the largest are left: a tenth of what rounding does to it.
    private const double Negligible = Binary64.MachineEpsilon / 20;

    // How far from symmetric a matrix may be, in units of its largest entry, to be taken as symmetric.
    private const double SymmetryTolerance = 1e-9;

    /// <summary>The eigenvalues, the least first, each as often as it occurs.</summary>
    public IReadOnlyList<double> Values { get; }

    /// <summary>The axes, of length 1 and at right angles, in the order of the values: axis k in column k.</summary>
    public double[,] Axes { get; }

    private SymmetricEigenbasis(double[] values, double[,] axes) => (Values, Axes) = (values, axes);

    /// <summary>Finds the eigenvalues and axes of a matrix.</summary>
    /// <param name="matrix">The symmetric matrix, which is left as it is.</param>
    /// <returns>Its eigenvalues and axes.</returns>
    /// <exception cref="ArgumentException">The matrix is not square, finite and symmetric.</exception>
    public static SymmetricEigenbasis Of(double[,] matrix)
    {
        var size = Vectors.SideOf(matrix);
        var work = (double[,])matrix.Clone();
        var axes = new double[size, size];

        for (var index = 0; index < size; index++)
        {
            axes[index, index] = 1;
        }

        Diagonalize(work, axes, RequireSymmetric(matrix));
        int[] order = [.. Enumerable.Range(0, size).OrderBy(index => work[index, index])];
        var ordered = new double[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                ordered[row, column] = axes[row, order[column]];
            }
        }

        return new([.. order.Select(index => work[index, index])], ordered);
    }

    /// <summary>Finds the eigenvalues and axes of a matrix given by its rows.</summary>
    /// <param name="rows">The rows of the symmetric matrix.</param>
    /// <returns>Its eigenvalues and axes.</returns>
    /// <exception cref="ArgumentException">The matrix is not square, finite and symmetric.</exception>
    public static SymmetricEigenbasis Of(IReadOnlyList<double[]> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);

        if (rows.Any(row => row.Length != rows.Count))
        {
            throw new ArgumentException("The matrix must be square.", nameof(rows));
        }

        var matrix = new double[rows.Count, rows.Count];

        for (var row = 0; row < rows.Count; row++)
        {
            for (var column = 0; column < rows.Count; column++)
            {
                matrix[row, column] = rows[row][column];
            }
        }

        return Of(matrix);
    }

    /// <summary>Copies one axis out.</summary>
    /// <param name="index">Which one, in the order of <see cref="Values"/>.</param>
    /// <returns>The axis, a vector of length 1.</returns>
    public double[] Axis(Index index) => Vectors.ColumnOf(Axes, index.GetOffset(Values.Count));

    private static double RequireSymmetric(double[,] matrix)
    {
        var largest = 0.0;
        var skew = 0.0;

        for (var row = 0; row < matrix.GetLength(0); row++)
        {
            for (var column = 0; column < matrix.GetLength(1); column++)
            {
                largest = Math.Max(largest, Math.Abs(matrix[row, column]));
                skew = Math.Max(skew, Math.Abs(matrix[row, column] - matrix[column, row]));
            }
        }

        if (!double.IsFinite(largest) || !(skew <= SymmetryTolerance * largest))
        {
            throw new ArgumentException("The matrix must be finite and symmetric.", nameof(matrix));
        }

        return largest;
    }

    private static void Diagonalize(double[,] work, double[,] axes, double largest)
    {
        for (var sweep = 0; Sweep(work, axes, Negligible * largest); sweep++)
        {
            if (sweep == MostSweeps)
            {
                throw new InvalidOperationException("The rotations did not converge.");
            }
        }
    }

    private static bool Sweep(double[,] work, double[,] axes, double negligible)
    {
        var hasTurned = false;

        for (var first = 0; first < work.GetLength(0); first++)
        {
            for (var second = first + 1; second < work.GetLength(0); second++)
            {
                if (Math.Abs(work[first, second]) > negligible)
                {
                    Turn(work, axes, first, second);
                    hasTurned = true;
                }
            }
        }

        return hasTurned;
    }

    private static void Turn(double[,] work, double[,] axes, int first, int second)
    {
        var coupling = work[first, second];
        var ratio = (work[second, second] - work[first, first]) / (2 * coupling);
        var tangent = (ratio < 0 ? -1 : 1) / (Math.Abs(ratio) + double.Hypot(ratio, 1));
        var cosine = 1 / double.Hypot(tangent, 1);
        var sine = tangent * cosine;

        for (var index = 0; index < work.GetLength(0); index++)
        {
            (axes[index, first], axes[index, second]) = Turned(axes[index, first], axes[index, second], cosine, sine);

            if (index != first && index != second)
            {
                var (toFirst, toSecond) = Turned(work[index, first], work[index, second], cosine, sine);
                (work[index, first], work[first, index]) = (toFirst, toFirst);
                (work[index, second], work[second, index]) = (toSecond, toSecond);
            }
        }

        work[first, first] -= tangent * coupling;
        work[second, second] += tangent * coupling;
        (work[first, second], work[second, first]) = (0, 0);
    }

    private static (double First, double Second) Turned(double first, double second, double cosine, double sine) =>
        ((cosine * first) - (sine * second), (sine * first) + (cosine * second));
}
