using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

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

    /// <summary>Maximizes Tr(CX) over small PSD matrices X with Tr(X)=1.</summary>
    /// <param name="cost">The symmetric cost matrix C of size at most four.</param>
    /// <returns>The optimal value, the largest eigenvalue of C.</returns>
    public static double MaxLinearTraceOne(double[][] cost)
    {
        ArgumentNullException.ThrowIfNull(cost);
        var size = cost.Length;
        if (size == 0 || size > 4 || cost.Any(row => row.Length != size))
        {
            throw new ArgumentException("This witness supports square symmetric cost matrices up to 4x4.", nameof(cost));
        }

        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                if (Math.Abs(cost[row][column] - cost[column][row]) > 1e-9)
                {
                    throw new ArgumentException("The cost matrix must be symmetric.", nameof(cost));
                }
            }
        }

        if (size == 1)
        {
            return cost[0][0];
        }

        if (size == 2)
        {
            var trace = cost[0][0] + cost[1][1];
            var spread = Math.Sqrt(Math.Pow(cost[0][0] - cost[1][1], 2) + (4 * cost[0][1] * cost[0][1]));
            return 0.5 * (trace + spread);
        }

        // Faddeev-LeVerrier characteristic polynomial for a small symmetric matrix.
        var coefficients = new double[size + 1];
        coefficients[size] = 1;
        var b = Identity(size);
        for (var k = 1; k <= size; k++)
        {
            var ab = Multiply(cost, b);
            var ck = -Trace(ab) / k;
            coefficients[size - k] = ck;
            for (var index = 0; index < size; index++)
            {
                ab[index][index] += ck;
            }

            b = ab;
        }

        var roots = PolynomialRoots.Of(coefficients);
        return roots.Max(root => root.Real);
    }

    private static double[][] Identity(int size)
    {
        var result = new double[size][];
        for (var row = 0; row < size; row++)
        {
            result[row] = new double[size];
            result[row][row] = 1;
        }

        return result;
    }

    private static double[][] Multiply(double[][] left, double[][] right)
    {
        var size = left.Length;
        var result = new double[size][];
        for (var row = 0; row < size; row++)
        {
            result[row] = new double[size];
            for (var inner = 0; inner < size; inner++)
            {
                for (var column = 0; column < size; column++)
                {
                    result[row][column] += left[row][inner] * right[inner][column];
                }
            }
        }

        return result;
    }

    private static double Trace(double[][] matrix)
    {
        var trace = 0.0;
        for (var index = 0; index < matrix.Length; index++)
        {
            trace += matrix[index][index];
        }

        return trace;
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
