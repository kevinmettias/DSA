namespace DSAExperimentation.Domain.Mathematics.Topology.Approximation;

/// <summary>Finite positive-semidefinite cone and trace-one semidefinite-program witnesses.</summary>
public static class SemidefiniteProgramming
{
    /// <summary>Checks whether a real symmetric matrix is positive semidefinite via all principal minors.</summary>
    /// <param name="matrix">A square symmetric matrix of size at most four.</param>
    /// <returns>True when every principal minor is nonnegative.</returns>
    public static bool IsPositiveSemidefinite(double[][] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = matrix.Length;
        if (size == 0 || size > 4 || matrix.Any(row => row.Length != size))
        {
            throw new ArgumentException("Matrix must be nonempty, square and at most 4x4.", nameof(matrix));
        }

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                if (Math.Abs(matrix[row][column] - matrix[column][row]) > 1e-9)
                {
                    return false;
                }
            }
        }

        for (var mask = 1; mask < (1 << size); mask++)
        {
            var indices = Enumerable.Range(0, size).Where(index => ((mask >> index) & 1) == 1).ToArray();
            var minor = indices.Select(row => indices.Select(column => matrix[row][column]).ToArray()).ToArray();
            if (Determinant(minor) < -1e-8)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Maximizes Tr(CX) over 2x2 PSD matrices X with Tr(X)=1.</summary>
    /// <param name="cost">The 2x2 symmetric cost matrix C.</param>
    /// <returns>The optimal value, the largest eigenvalue of C.</returns>
    public static double MaxLinearTraceOne(double[][] cost)
    {
        ArgumentNullException.ThrowIfNull(cost);
        if (cost.Length != 2 || cost[0].Length != 2 || cost[1].Length != 2)
        {
            throw new ArgumentException("This witness supports 2x2 symmetric cost matrices.", nameof(cost));
        }

        if (Math.Abs(cost[0][1] - cost[1][0]) > 1e-9)
        {
            throw new ArgumentException("The cost matrix must be symmetric.", nameof(cost));
        }

        var trace = cost[0][0] + cost[1][1];
        var spread = Math.Sqrt(Math.Pow(cost[0][0] - cost[1][1], 2) + (4 * cost[0][1] * cost[0][1]));
        return 0.5 * (trace + spread);
    }

    private static double Determinant(double[][] matrix)
    {
        var size = matrix.Length;
        var copy = matrix.Select(row => row.ToArray()).ToArray();
        var determinant = 1.0;
        for (var column = 0; column < size; column++)
        {
            var pivotRow = column;
            var pivotMagnitude = Math.Abs(copy[column][column]);
            for (var row = column + 1; row < size; row++)
            {
                var magnitude = Math.Abs(copy[row][column]);
                if (magnitude > pivotMagnitude)
                {
                    pivotMagnitude = magnitude;
                    pivotRow = row;
                }
            }

            if (pivotMagnitude < 1e-12)
            {
                return 0;
            }

            if (pivotRow != column)
            {
                (copy[column], copy[pivotRow]) = (copy[pivotRow], copy[column]);
                determinant = -determinant;
            }

            var pivot = copy[column][column];
            determinant *= pivot;
            for (var row = column + 1; row < size; row++)
            {
                var factor = copy[row][column] / pivot;
                for (var inner = column; inner < size; inner++)
                {
                    copy[row][inner] -= factor * copy[column][inner];
                }
            }
        }

        return determinant;
    }
}
