namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite adversary matrices and spectral-norm query witnesses.</summary>
public static class AdversaryMethod
{
    /// <summary>Builds the adversary relation matrix for OR distinguishing 0^n from all other inputs.</summary>
    /// <param name="inputBits">The input width, between 1 and 10.</param>
    /// <returns>The symmetric square adversary matrix.</returns>
    public static double[][] OrAdversaryMatrix(int inputBits)
    {
        if (inputBits < 1 || inputBits > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(inputBits));
        }

        var size = 1 << inputBits;
        var matrix = new double[size][];
        for (var row = 0; row < size; row++)
        {
            matrix[row] = new double[size];
        }

        for (var other = 1; other < size; other++)
        {
            matrix[0][other] = 1;
            matrix[other][0] = 1;
        }

        return matrix;
    }

    /// <summary>Computes the spectral norm of a symmetric nonnegative matrix by power iteration.</summary>
    /// <param name="matrix">The square matrix.</param>
    /// <returns>The largest absolute eigenvalue.</returns>
    public static double SpectralNorm(double[][] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = matrix.Length;
        if (size == 0 || matrix.Any(row => row.Length != size))
        {
            throw new ArgumentException("Matrix must be nonempty and square.", nameof(matrix));
        }

        var vector = Enumerable.Repeat(1.0 / Math.Sqrt(size), size).ToArray();
        for (var iteration = 0; iteration < 500; iteration++)
        {
            var next = new double[size];
            for (var row = 0; row < size; row++)
            {
                for (var column = 0; column < size; column++)
                {
                    next[row] += matrix[row][column] * vector[column];
                }
            }

            var norm = Math.Sqrt(next.Sum(value => value * value));
            if (norm < 1e-15)
            {
                return 0;
            }

            var difference = 0.0;
            for (var index = 0; index < size; index++)
            {
                next[index] /= norm;
                difference += Math.Abs(next[index] - vector[index]);
            }

            vector = next;
            if (difference < 1e-12)
            {
                break;
            }
        }

        var product = new double[size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                product[row] += matrix[row][column] * vector[column];
            }
        }

        return Math.Sqrt(product.Sum(value => value * value));
    }

    /// <summary>The finite adversary spectral value for OR on the given input width.</summary>
    /// <param name="inputBits">The input width.</param>
    /// <returns>The spectral norm sqrt(2^n − 1).</returns>
    public static double OrSpectralBound(int inputBits) => SpectralNorm(OrAdversaryMatrix(inputBits));
}
