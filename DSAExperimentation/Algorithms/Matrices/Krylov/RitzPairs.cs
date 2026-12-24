using System.Numerics;
using DSAExperimentation.Algorithms.Matrices.Maps;
using DSAExperimentation.Algorithms.Matrices.Spectra;

namespace DSAExperimentation.Algorithms.Matrices.Krylov;

/// <summary>An eigenvalue of a map as a small space of vectors sees it.</summary>
/// <param name="Value">The eigenvalue seen.</param>
/// <param name="Vector">The vector it goes with, of length 1.</param>
/// <param name="Residual">
/// The length of what the map makes of the vector less the eigenvalue times the vector. A map with orthogonal
/// eigenvectors, a symmetric one for example, has a true eigenvalue no farther than this from the one seen.
/// </param>
public readonly record struct RitzPair(Complex Value, IReadOnlyList<Complex> Vector, double Residual);

// The eigenvalues of the small matrix that a Krylov basis makes of a map come near the map's own, those at the
// edge of its spectrum first and long before the space is as large as the map's.
/// <summary>The outer eigenvalues of a map too large to decompose, by applying it only.</summary>
public static class RitzPairs
{
    /// <summary>Finds the eigenvalues a Krylov basis sees.</summary>
    /// <typeparam name="TMap">The map.</typeparam>
    /// <param name="map">The square map.</param>
    /// <param name="start">The first vector; an eigenvector it holds nothing of is not found but by rounding.</param>
    /// <param name="steps">How often to apply the map, which is how many eigenvalues are seen.</param>
    /// <returns>The pairs, the largest eigenvalue by magnitude first; fewer when the space cannot grow so far.</returns>
    public static RitzPair[] Of<TMap>(TMap map, ReadOnlySpan<double> start, int steps)
        where TMap : ILinearMap
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);
        var basis = new KrylovBasis<TMap>(map, start);

        while (basis.Dimension < steps && basis.TryGrow())
        {
        }

        var spectrum = SchurDecomposition.Of(basis.Projection());

        return
        [
            .. Enumerable.Range(0, basis.Dimension)
                .OrderByDescending(index => spectrum.Eigenvalues[index].Magnitude)
                .Select(index => PairOf(basis, spectrum.Eigenvalues[index], spectrum.Eigenvector(index))),
        ];
    }

    private static RitzPair PairOf<TMap>(KrylovBasis<TMap> basis, Complex value, Complex[] shares)
        where TMap : ILinearMap
    {
        var real = basis.Combine([.. shares.Select(share => share.Real)]);
        var imaginary = basis.Combine([.. shares.Select(share => share.Imaginary)]);

        return new(value, [.. real.Zip(imaginary, (first, second) => new Complex(first, second))], basis.Remainder * shares[^1].Magnitude);
    }
}
