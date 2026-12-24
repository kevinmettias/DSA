using DSAExperimentation.Algorithms.Matrices.Spectra;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// A complex matrix A + iB acts on pairs of real vectors as [[A, -B], [B, A]]. It is Hermitian exactly when that real matrix is
// symmetric, and every eigenvalue then occurs twice as often in the real one, for v and for iv.
/// <summary>The eigenvalues of a Hermitian matrix, which are real.</summary>
public static class HermitianSpectrum
{
    /// <summary>Finds the eigenvalues.</summary>
    /// <param name="matrix">The rows of a matrix that equals its conjugate transpose.</param>
    /// <returns>The eigenvalues, the least first, each as often as it occurs.</returns>
    /// <exception cref="ArgumentException">The matrix is not square, finite and Hermitian.</exception>
    public static double[] Of(Complex[][] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);

        if (matrix.Any(row => row.Length != matrix.Length))
        {
            throw new ArgumentException("The matrix must be square.", nameof(matrix));
        }

        if (matrix.All(row => row.All(entry => entry.Imaginary == 0)))
        {
            return [.. SymmetricEigenbasis.Of([.. matrix.Select(row => row.Select(entry => entry.Real).ToArray())]).Values];
        }

        double[][] real =
        [
            .. matrix.Select(row => row.Select(entry => entry.Real).Concat(row.Select(entry => -entry.Imaginary)).ToArray()),
            .. matrix.Select(row => row.Select(entry => entry.Imaginary).Concat(row.Select(entry => entry.Real)).ToArray()),
        ];

        return [.. SymmetricEigenbasis.Of(real).Values.Where((_, index) => index % 2 == 0)];
    }
}
