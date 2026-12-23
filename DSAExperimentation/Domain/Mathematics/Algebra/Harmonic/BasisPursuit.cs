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
            var square = new double[rows][];
            for (var row = 0; row < rows; row++)
            {
                square[row] = subset.Select(column => matrix[row][column]).ToArray();
            }

            var solution = SolveSquare(square, measurements);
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

    private static double[]? SolveSquare(double[][] matrix, IReadOnlyList<double> right)
    {
        var size = matrix.Length;
        var augmented = new double[size][];
        for (var row = 0; row < size; row++)
        {
            augmented[row] = new double[size + 1];
            Array.Copy(matrix[row], augmented[row], size);
            augmented[row][size] = right[row];
        }

        for (var column = 0; column < size; column++)
        {
            var pivotRow = column;
            var pivotMagnitude = Math.Abs(augmented[column][column]);
            for (var row = column + 1; row < size; row++)
            {
                var magnitude = Math.Abs(augmented[row][column]);
                if (magnitude > pivotMagnitude)
                {
                    pivotMagnitude = magnitude;
                    pivotRow = row;
                }
            }

            if (pivotMagnitude < 1e-12)
            {
                return null;
            }

            (augmented[column], augmented[pivotRow]) = (augmented[pivotRow], augmented[column]);
            var pivot = augmented[column][column];
            for (var inner = column; inner <= size; inner++)
            {
                augmented[column][inner] /= pivot;
            }

            for (var row = 0; row < size; row++)
            {
                if (row == column)
                {
                    continue;
                }

                var factor = augmented[row][column];
                for (var inner = column; inner <= size; inner++)
                {
                    augmented[row][inner] -= factor * augmented[column][inner];
                }
            }
        }

        var result = new double[size];
        for (var index = 0; index < size; index++)
        {
            result[index] = augmented[index][size];
        }

        return result;
    }
}
