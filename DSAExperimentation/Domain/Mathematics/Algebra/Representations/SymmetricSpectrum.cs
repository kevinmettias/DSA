namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Jacobi's method. Each rotation is orthogonal and clears one off-diagonal pair, and it always takes the
// angle of at most 45 degrees, which makes the sweeps converge. An eigenvalue then moves by at most the
// size of what is left off the diagonal, so equal eigenvalues cost no accuracy. The roots of the
// characteristic polynomial do not have that property: a root repeated k times keeps 1/k of the digits.
/// <summary>The eigenvalues of a real symmetric matrix.</summary>
public static class SymmetricSpectrum
{
    private const double SymmetryTolerance = 1e-9;
    private const double RelativeResidue = 1e-17;
    private const int MaximumSweeps = 100;

    /// <summary>Computes every eigenvalue, repeated by multiplicity.</summary>
    /// <param name="matrix">The rows of a finite symmetric matrix.</param>
    /// <returns>The eigenvalues in ascending order.</returns>
    public static double[] Of(IReadOnlyList<double[]> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var work = matrix.Select(row => (double[])row.Clone()).ToArray();
        var largest = LargestEntry(work);
        RequireSymmetric(work, largest);
        var negligible = RelativeResidue * largest;

        for (var sweep = 0; Sweep(work, negligible); sweep++)
        {
            if (sweep == MaximumSweeps)
            {
                throw new InvalidOperationException("The rotations did not converge.");
            }
        }

        return [.. work.Select((row, index) => row[index]).Order()];
    }

    private static double LargestEntry(double[][] matrix)
    {
        var largest = 0.0;

        foreach (var row in matrix)
        {
            if (row.Length != matrix.Length)
            {
                throw new ArgumentException("The matrix must be square.", nameof(matrix));
            }

            foreach (var entry in row)
            {
                if (!double.IsFinite(entry))
                {
                    throw new ArgumentException("Every entry must be finite.", nameof(matrix));
                }

                largest = Math.Max(largest, Math.Abs(entry));
            }
        }

        return largest;
    }

    private static void RequireSymmetric(double[][] matrix, double largest)
    {
        for (var row = 0; row < matrix.Length; row++)
        {
            for (var column = 0; column < row; column++)
            {
                if (Math.Abs(matrix[row][column] - matrix[column][row]) > SymmetryTolerance * largest)
                {
                    throw new ArgumentException("The matrix must be symmetric.", nameof(matrix));
                }
            }
        }
    }

    private static bool Sweep(double[][] work, double negligible)
    {
        var rotated = false;

        for (var first = 0; first < work.Length; first++)
        {
            for (var second = first + 1; second < work.Length; second++)
            {
                if (Math.Abs(work[first][second]) > negligible)
                {
                    Rotate(work, first, second);
                    rotated = true;
                }
            }
        }

        return rotated;
    }

    private static void Rotate(double[][] work, int first, int second)
    {
        var coupling = work[first][second];
        var ratio = (work[second][second] - work[first][first]) / (2 * coupling);
        var tangent = (ratio < 0 ? -1 : 1) / (Math.Abs(ratio) + double.Hypot(ratio, 1));
        var cosine = 1 / double.Hypot(tangent, 1);
        var sine = tangent * cosine;

        for (var index = 0; index < work.Length; index++)
        {
            if (index == first || index == second)
            {
                continue;
            }

            var firstValue = work[index][first];
            var secondValue = work[index][second];
            work[index][first] = work[first][index] = (cosine * firstValue) - (sine * secondValue);
            work[index][second] = work[second][index] = (sine * firstValue) + (cosine * secondValue);
        }

        work[first][first] -= tangent * coupling;
        work[second][second] += tangent * coupling;
        work[first][second] = work[second][first] = 0;
    }
}
