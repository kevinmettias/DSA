using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>A tiny basis-pursuit solver minimizing the L1 norm over measurement constraints.</summary>
public static class BasisPursuit
{
    /// <summary>Solves min ||x||_1 subject to A x = y by enumerating basic solutions.</summary>
    /// <param name="matrix">The measurement rows A, with rows no more than columns.</param>
    /// <param name="measurements">The measurement vector y.</param>
    /// <returns>A minimum-L1 solution.</returns>
    public static double[] Solve(IReadOnlyList<double[]> matrix, IReadOnlyList<double> measurements)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(measurements);
        var rows = matrix.Count;
        if (rows == 0 || measurements.Count != rows)
        {
            throw new ArgumentException("The measurement matrix and vector have incompatible dimensions.");
        }

        var columns = matrix[0].Length;
        if (columns < rows || matrix.Any(row => row.Length != columns))
        {
            throw new ArgumentException("The matrix must have at least as many columns as rows.");
        }

        double[]? best = null;
        var bestNorm = double.PositiveInfinity;
        foreach (var subset in Combinations(columns, rows))
        {
            var solution = LinearSystem.Solve(
                RealMatrix.Tabulate(rows, rows, (row, column) => matrix[row][subset[column]]), measurements);
            if (solution is null)
            {
                continue;
            }

            var candidate = new double[columns];
            for (var index = 0; index < rows; index++)
            {
                candidate[subset[index]] = solution[index];
            }

            var norm = candidate.Sum(Math.Abs);
            if (norm < bestNorm - 1e-12)
            {
                bestNorm = norm;
                best = candidate;
            }
        }

        return best ?? throw new InvalidOperationException("No basic solution satisfies the measurements.");
    }

    private static IEnumerable<int[]> Combinations(int total, int choose)
    {
        var current = new int[choose];
        return Enumerate(0, 0);

        IEnumerable<int[]> Enumerate(int start, int depth)
        {
            if (depth == choose)
            {
                yield return current.ToArray();
                yield break;
            }

            for (var index = start; index <= total - (choose - depth); index++)
            {
                current[depth] = index;
                foreach (var combination in Enumerate(index + 1, depth + 1))
                {
                    yield return combination;
                }
            }
        }
    }
}
