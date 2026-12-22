using System.Numerics;

using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Algorithms.LinearAlgebra;

// Homology of a finite chain complex over the residue ring modulo m, reusing the Smith-normal-form
// solver ResidueRingLinearSystem: for d_n: C_n -> C_{n-1}, |ker d_n| is CountSolutions(d_n, 0) and
// |im d_{n+1}| = |C_{n+1}| / |ker d_{n+1}|. The chain law makes im d_{n+1} a subgroup of ker d_n, so
// H_n = ker d_n / im d_{n+1} has |H_n| = |ker d_n| * |ker d_{n+1}| / m^{rank C_{n+1}}. A finite
// complex's homology groups are finite; no infinite-complex claim is made here. The engine adds no
// elimination of its own: every kernel count comes from ResidueRingLinearSystem, and over a prime
// field the orders convert to Betti numbers by taking the base-p logarithm.
/// <summary>Homology orders and Betti numbers of a finite chain complex over a residue ring.</summary>
public static class FiniteChainHomology
{
    private const string ChainLawViolated = "The boundary maps do not satisfy the chain law d^2 = 0.";

    /// <summary>Computes the order of each homology group H_n, from degree 0 upward.</summary>
    /// <typeparam name="TModule">The coefficient modulus witness.</typeparam>
    /// <param name="complex">The finite chain complex.</param>
    /// <returns>One positive order per degree.</returns>
    /// <exception cref="InvalidOperationException">The boundary maps violate d^2 = 0.</exception>
    public static BigInteger[] Orders<TModule>(IChainComplex<TModule> complex)
        where TModule : struct, IModulus
    {
        ArgumentNullException.ThrowIfNull(complex);

        var degreeCount = complex.DegreeCount;
        var kernels = new BigInteger[degreeCount + 1];

        for (var degree = 0; degree < degreeCount; degree++)
        {
            kernels[degree] = KernelSize<TModule>(complex, degree);
        }

        kernels[degreeCount] = BigInteger.One;

        var orders = new BigInteger[degreeCount];

        for (var degree = 0; degree < degreeCount; degree++)
        {
            var nextRank = degree + 1 < degreeCount ? complex.RankAt(degree + 1) : 0;
            var imageSize = BigInteger.Pow(new BigInteger(TModule.Value), nextRank) / kernels[degree + 1];

            if (imageSize == BigInteger.Zero || kernels[degree] % imageSize != BigInteger.Zero)
            {
                throw new InvalidOperationException(ChainLawViolated);
            }

            orders[degree] = kernels[degree] / imageSize;
        }

        return orders;
    }

    /// <summary>
    /// Computes the Betti numbers of each homology group over a prime field: the dimension of H_n.
    /// </summary>
    /// <typeparam name="TModule">The prime coefficient modulus witness.</typeparam>
    /// <param name="complex">The finite chain complex.</param>
    /// <returns>One Betti number per degree.</returns>
    public static int[] BettiNumbers<TModule>(IChainComplex<TModule> complex)
        where TModule : struct, IPrimeModulus
    {
        var orders = Orders(complex);
        var betti = new int[orders.Length];
        var prime = new BigInteger(TModule.Value);

        for (var degree = 0; degree < orders.Length; degree++)
        {
            var remaining = orders[degree];

            while (remaining > BigInteger.One)
            {
                if (remaining % prime != BigInteger.Zero)
                {
                    throw new InvalidOperationException(
                        "The homology order is not a power of the prime modulus, so the coefficients are not a prime field.");
                }

                remaining /= prime;
                betti[degree]++;
            }
        }

        return betti;
    }

    private static BigInteger KernelSize<TModule>(IChainComplex<TModule> complex, int degree)
        where TModule : struct, IModulus
    {
        var rank = complex.RankAt(degree);

        if (rank == 0)
        {
            return BigInteger.One;
        }

        var boundary = complex.BoundaryAt(degree);

        if (boundary.Length == 0)
        {
            return BigInteger.Pow(new BigInteger(TModule.Value), rank);
        }

        return ResidueRingLinearSystem<TModule>.CountSolutions(boundary, new long[boundary.Length]);
    }
}
