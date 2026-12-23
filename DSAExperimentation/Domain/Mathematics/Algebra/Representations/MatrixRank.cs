namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The rank of a real matrix computed by Gaussian elimination.</summary>
public static class MatrixRank
{
    /// <summary>Computes the numeric rank of a rectangular matrix.</summary>
    /// <param name="matrix">The rows of the matrix.</param>
    /// <returns>The number of independent rows.</returns>
    public static int Of(IReadOnlyList<double[]> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Count == 0)
        {
            return 0;
        }

        var columns = matrix[0].Length;
        if (matrix.Any(row => row.Length != columns))
        {
            throw new ArgumentException("Matrix rows must have equal length.", nameof(matrix));
        }

        var copy = matrix.Select(row => row.ToArray()).ToArray();
        var rank = 0;
        for (var column = 0; column < columns && rank < copy.Length; column++)
        {
            var pivotRow = rank;
            var pivotMagnitude = Math.Abs(copy[rank][column]);
            for (var row = rank + 1; row < copy.Length; row++)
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
                continue;
            }

            (copy[rank], copy[pivotRow]) = (copy[pivotRow], copy[rank]);
            var pivot = copy[rank][column];
            for (var row = rank + 1; row < copy.Length; row++)
            {
                var factor = copy[row][column] / pivot;
                if (Math.Abs(factor) < 1e-15)
                {
                    continue;
                }

                for (var inner = column; inner < columns; inner++)
                {
                    copy[row][inner] -= factor * copy[rank][inner];
                }
            }

            rank++;
        }

        return rank;
    }
}
