namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// The exponential of a real square matrix, the map from a matrix Lie algebra to its group and the
// one-parameter semigroup e^(tM) a linear flow or a Markov generator runs along. MatrixLieAlgebra sums the
// series over a field for a nilpotent matrix, where it terminates; over the reals it does not, so this
// form truncates it, and truncating is only safe near zero: at a large norm the terms grow into the
// thousands before they shrink, and their cancellation swamps the answer. The argument is therefore halved
// until its norm is at most a half, the series summed there, and the result squared back as many times,
// since e^A = (e^(A/2))^2.
//
// Complexity law: O(n^3) per multiplication, with O(1) series terms and O(log |tM|) squarings.
/// <summary>The exponential of a real square matrix, by scaling and squaring the Taylor series.</summary>
public static class MatrixExponential
{
    private const double ScaledNormAtMost = 0.5;
    private const double NegligibleTerm = 1e-18;
    private const string Requirement = "A finite square matrix and a finite, nonnegative time are required.";

    /// <summary>Computes e^(time * matrix).</summary>
    /// <param name="matrix">The square matrix.</param>
    /// <param name="time">The nonnegative time the flow runs for.</param>
    /// <returns>A new matrix, the exponential.</returns>
    /// <exception cref="ArgumentException">The matrix is empty, not square or not finite, or the time is negative or not finite.</exception>
    public static double[,] Of(double[,] matrix, double time)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var norm = RowSumNorm(matrix) * time;

        if (!IsFiniteFlow(matrix, time, norm))
        {
            throw new ArgumentException(Requirement);
        }

        var squarings = SquaringsFor(norm);
        var scaledTime = Math.ScaleB(time, -squarings);
        var scaled = Scaled(matrix, scaledTime);
        var result = Series(scaled);

        for (var squaring = 0; squaring < squarings; squaring++)
        {
            result = Product(result, result);
        }

        return result;
    }

    // A NaN anywhere fails every comparison here, so it is refused too.
    private static bool IsFiniteFlow(double[,] matrix, double time, double norm)
    {
        var isSquare = matrix.Length > 0 && matrix.GetLength(0) == matrix.GetLength(1);

        return isSquare && time >= 0 && double.IsFinite(norm);
    }

    // How many halvings bring the norm down to the bound the series is summed under.
    private static int SquaringsFor(double norm) =>
        norm <= ScaledNormAtMost ? 0 : (int)Math.Ceiling(Math.Log2(norm / ScaledNormAtMost));

    // I + A + A^2/2! + ..., until a term no longer changes a sum whose entries are at most e^(1/2).
    private static double[,] Series(double[,] scaled)
    {
        var size = scaled.GetLength(0);
        var term = Identity(size);
        var sum = Identity(size);

        for (var order = 1; RowSumNorm(term) > NegligibleTerm; order++)
        {
            var next = Product(term, scaled);
            term = Scaled(next, 1.0 / order);

            for (var row = 0; row < size; row++)
            {
                for (var column = 0; column < size; column++)
                {
                    sum[row, column] += term[row, column];
                }
            }
        }

        return sum;
    }

    private static double[,] Identity(int size)
    {
        var identity = new double[size, size];

        for (var index = 0; index < size; index++)
        {
            identity[index, index] = 1.0;
        }

        return identity;
    }

    // The largest absolute row sum, which bounds every power of the matrix by its own powers.
    private static double RowSumNorm(double[,] matrix)
    {
        var norm = 0.0;

        for (var row = 0; row < matrix.GetLength(0); row++)
        {
            var sum = 0.0;

            for (var column = 0; column < matrix.GetLength(1); column++)
            {
                sum += Math.Abs(matrix[row, column]);
            }

            // Math.Max keeps a NaN from either side, so a NaN entry reaches the caller's check.
            norm = Math.Max(norm, sum);
        }

        return norm;
    }

    private static double[,] Scaled(double[,] matrix, double factor)
    {
        var scaled = (double[,])matrix.Clone();

        for (var row = 0; row < scaled.GetLength(0); row++)
        {
            for (var column = 0; column < scaled.GetLength(1); column++)
            {
                scaled[row, column] *= factor;
            }
        }

        return scaled;
    }

    private static double[,] Product(double[,] left, double[,] right)
    {
        var size = left.GetLength(0);
        var product = new double[size, size];

        for (var row = 0; row < size; row++)
        {
            for (var inner = 0; inner < size; inner++)
            {
                for (var column = 0; column < size; column++)
                {
                    product[row, column] += left[row, inner] * right[inner, column];
                }
            }
        }

        return product;
    }
}
