using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Deformations;

// First-order deformation theory over a finite-dimensional associative algebra given by structure
// constants μ[a][b][c]: derivations and the center are homogeneous linear systems solved by U4's
// ResidueRingLinearSystem, so HH^1 = Der / Inn and the tangent dimension are computed exactly over
// F_p. Maurer-Cartan first-order associativity checks the deformation μ + t φ at order t²; higher
// obstruction theory and derived deformation theory stay documented laws.
/// <summary>The two-dimensional dual-number algebra F_p[ε]/(ε²) structure constants and degrees.</summary>
public readonly struct DualNumbersAlgebra<TModulus>
    where TModulus : struct, IPrimeModulus
{
    /// <summary>The algebra dimension, two.</summary>
    public const int Dimension = 2;

    /// <summary>The associative structure constants for basis 1, ε with ε² = 0.</summary>
    public static long[][][] StructureConstants =>
    [
        [
            [1, 0],
            [0, 1],
        ],
        [
            [0, 1],
            [0, 0],
        ],
    ];
}

/// <summary>Computation of HH^0 and HH^1 dimensions and the first-order Maurer-Cartan law.</summary>
public static class HochschildCohomology
{
    /// <summary>The dimension of the center Z(A) = HH^0.</summary>
    /// <typeparam name="TModulus">The prime field modulus.</typeparam>
    /// <param name="structureConstants">The algebra structure constants μ[a][b][c].</param>
    /// <returns>The center dimension.</returns>
    public static int CenterDimension<TModulus>(long[][][] structureConstants)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentNullException.ThrowIfNull(structureConstants);
        var dimension = structureConstants.Length;
        var rows = new List<long[]>();

        for (var left = 0; left < dimension; left++)
        {
            for (var right = 0; right < dimension; right++)
            {
                var row = new long[dimension];

                for (var basis = 0; basis < dimension; basis++)
                {
                    row[basis] = structureConstants[basis][left][right]
                        - structureConstants[left][basis][right];
                }

                rows.Add(Normalize(row, TModulus.Value));
            }
        }

        return Nullity<TModulus>([.. rows], dimension);
    }

    /// <summary>The dimension of the derivations Der(A).</summary>
    /// <typeparam name="TModulus">The prime field modulus.</typeparam>
    /// <param name="structureConstants">The algebra structure constants μ[a][b][c].</param>
    /// <returns>The derivation space dimension.</returns>
    public static int DerivationDimension<TModulus>(long[][][] structureConstants)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentNullException.ThrowIfNull(structureConstants);
        var dimension = structureConstants.Length;
        var unknownCount = dimension * dimension;
        var rows = new List<long[]>();

        for (var first = 0; first < dimension; first++)
        {
            for (var second = 0; second < dimension; second++)
            {
                for (var output = 0; output < dimension; output++)
                {
                    var row = new long[unknownCount];

                    for (var middle = 0; middle < dimension; middle++)
                    {
                        row[(middle * dimension) + output] += structureConstants[first][second][middle];
                        row[(first * dimension) + middle] -= structureConstants[middle][second][output];
                        row[(second * dimension) + middle] -= structureConstants[first][middle][output];
                    }

                    rows.Add(Normalize(row, TModulus.Value));
                }
            }
        }

        return Nullity<TModulus>([.. rows], unknownCount);
    }

    /// <summary>The dimension of the inner derivations, dim A - dim Z(A).</summary>
    /// <typeparam name="TModulus">The prime field modulus.</typeparam>
    /// <param name="structureConstants">The algebra structure constants μ[a][b][c].</param>
    /// <returns>The inner derivation dimension.</returns>
    public static int InnerDerivationDimension<TModulus>(long[][][] structureConstants)
        where TModulus : struct, IPrimeModulus =>
        structureConstants.Length - CenterDimension<TModulus>(structureConstants);

    /// <summary>The tangent dimension HH^1 = Der / Inn.</summary>
    /// <typeparam name="TModulus">The prime field modulus.</typeparam>
    /// <param name="structureConstants">The algebra structure constants μ[a][b][c].</param>
    /// <returns>The first Hochschild cohomology dimension.</returns>
    public static int TangentDimension<TModulus>(long[][][] structureConstants)
        where TModulus : struct, IPrimeModulus =>
        DerivationDimension<TModulus>(structureConstants)
        - InnerDerivationDimension<TModulus>(structureConstants);

    /// <summary>Checks that μ + t φ is associative to first order in t.</summary>
    /// <typeparam name="TModulus">The prime field modulus.</typeparam>
    /// <param name="mu">The associative multiplication.</param>
    /// <param name="phi">The deformation 2-cochain.</param>
    /// <returns>True when the associator vanishes at order t.</returns>
    public static bool IsFirstOrderAssociative<TModulus>(long[][][] mu, long[][][] phi)
        where TModulus : struct, IPrimeModulus
    {
        ArgumentNullException.ThrowIfNull(mu);
        ArgumentNullException.ThrowIfNull(phi);
        var dimension = mu.Length;
        var modulus = TModulus.Value;

        for (var first = 0; first < dimension; first++)
        {
            for (var second = 0; second < dimension; second++)
            {
                for (var third = 0; third < dimension; third++)
                {
                    var left = new long[dimension];
                    var right = new long[dimension];
                    ApplyBilinear(mu, phi[first][second], Basis(third, dimension), left, modulus);
                    ApplyPhiOfProductLeft(mu, first, second, third, phi, left, modulus);
                    ApplyPhiOfProductRight(mu, first, second, third, phi, right, modulus);
                    ApplyBilinear(mu, Basis(first, dimension), phi[second][third], right, modulus);

                    for (var output = 0; output < dimension; output++)
                    {
                        if (Normalize(left[output] - right[output], modulus) != 0)
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Documented obstruction-theory statements.</summary>
    public static class Laws
    {
        /// <summary>The Maurer-Cartan equation governs deformations at all orders.</summary>
        public const string MaurerCartan = "The Maurer-Cartan equation δφ + 1/2[φ,φ] = 0 is the deformation equation.";

        /// <summary>Obstructions to extending deformations live in HH^2.</summary>
        public const string Obstruction = "The obstruction to extending a first-order deformation lies in HH^2.";
    }

    private static void ApplyPhiOfProductLeft(
        long[][][] mu,
        int firstBasis,
        int secondBasis,
        int thirdBasis,
        long[][][] phi,
        long[] accumulator,
        long modulus)
    {
        for (var middle = 0; middle < mu.Length; middle++)
        {
            var coefficient = mu[firstBasis][secondBasis][middle];

            if (coefficient == 0)
            {
                continue;
            }

            for (var output = 0; output < mu.Length; output++)
            {
                accumulator[output] += coefficient * phi[middle][thirdBasis][output];
            }
        }

        for (var output = 0; output < mu.Length; output++)
        {
            accumulator[output] = Normalize(accumulator[output], modulus);
        }
    }

    private static void ApplyPhiOfProductRight(
        long[][][] mu,
        int firstBasis,
        int secondBasis,
        int thirdBasis,
        long[][][] phi,
        long[] accumulator,
        long modulus)
    {
        for (var middle = 0; middle < mu.Length; middle++)
        {
            var coefficient = mu[secondBasis][thirdBasis][middle];

            if (coefficient == 0)
            {
                continue;
            }

            for (var output = 0; output < mu.Length; output++)
            {
                accumulator[output] += coefficient * phi[firstBasis][middle][output];
            }
        }

        for (var output = 0; output < mu.Length; output++)
        {
            accumulator[output] = Normalize(accumulator[output], modulus);
        }
    }

    private static void ApplyBilinear(
        long[][][] multiplication,
        long[] left,
        long[] right,
        long[] accumulator,
        long modulus)
    {
        for (var first = 0; first < left.Length; first++)
        {
            for (var second = 0; second < right.Length; second++)
            {
                var factor = left[first] * right[second];

                if (factor == 0)
                {
                    continue;
                }

                for (var output = 0; output < left.Length; output++)
                {
                    accumulator[output] += factor * multiplication[first][second][output];
                }
            }
        }

        for (var output = 0; output < accumulator.Length; output++)
        {
            accumulator[output] = Normalize(accumulator[output], modulus);
        }
    }

    private static long[] Basis(int index, int dimension)
    {
        var vector = new long[dimension];
        vector[index] = 1;
        return vector;
    }

    private static long[] Normalize(long[] row, long modulus)
    {
        for (var index = 0; index < row.Length; index++)
        {
            row[index] = Normalize(row[index], modulus);
        }

        return row;
    }

    private static long Normalize(long value, long modulus) => ((value % modulus) + modulus) % modulus;

    private static int Nullity<TModulus>(long[][] rows, int columnCount)
        where TModulus : struct, IPrimeModulus
    {
        if (rows.Length == 0)
        {
            return columnCount;
        }

        var solutions = ResidueRingLinearSystem<TModulus>.CountSolutions(rows, new long[rows.Length]);
        var dimension = 0;
        var prime = TModulus.Value;

        while (solutions > 1)
        {
            solutions /= prime;
            dimension++;
        }

        return dimension;
    }
}
