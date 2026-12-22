using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Algorithms.LinearAlgebra;

// Derived-functor engines over U4's residue-ring solver: the differential law d^2 = 0 is checked
// by finite matrix multiplication; Tor_1(Z/m, Z/n) is the kernel of multiplication by m on Z/n
// and Ext^1 its cokernel (image order) using ResidueRingLinearSystem; and a projective lift of a
// residue is the residue itself. The full model-category and derived-category structures stay
// documented laws.
/// <summary>Checks the differential law and computes finite Tor_1/Ext^1 groups.</summary>
public static class DerivedFunctors
{
    /// <summary>Checks that composing consecutive boundary matrices gives zero over the field.</summary>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="algebra">The finite chain complex or differential graded algebra.</param>
    /// <returns>True when d_{n-1} d_n = 0 for all degrees.</returns>
    public static bool SquaresToZero<TField>(IDifferentialGradedAlgebra<TField> algebra)
        where TField : struct, IField<long>
    {
        ArgumentNullException.ThrowIfNull(algebra);

        for (var degree = 1; degree < algebra.DegreeCount; degree++)
        {
            var lower = algebra.BoundaryAt(degree - 1);
            var upper = algebra.BoundaryAt(degree);

            if (upper.Length == 0 || upper[0].Length == 0)
            {
                continue;
            }

            if (lower.Length == 0)
            {
                continue;
            }

            for (var row = 0; row < lower.Length; row++)
            {
                for (var column = 0; column < upper[0].Length; column++)
                {
                    var sum = TField.Identity;

                    for (var inner = 0; inner < upper.Length; inner++)
                    {
                        sum = TField.Combine(
                            sum,
                            TField.Multiply(lower[row][inner], upper[inner][column]));
                    }

                    if (!EqualityComparer<long>.Default.Equals(sum, TField.Identity))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Computes |Tor_1(Z/m, Z/n)| as the kernel size of multiplication by m on Z/n.</summary>
    /// <typeparam name="TModulus">The n modulus witness.</typeparam>
    /// <param name="multiplier">The m multiplier.</param>
    /// <returns>The order of the Tor group, gcd(m, n).</returns>
    public static BigInteger Tor1<TModulus>(long multiplier)
        where TModulus : struct, IModulus
    {
        var residue = ((multiplier % TModulus.Value) + TModulus.Value) % TModulus.Value;
        return ResidueRingLinearSystem<TModulus>.CountSolutions([[residue]], [0]);
    }

    /// <summary>Computes |Ext^1(Z/m, Z/n)| as the cokernel order n / gcd(m, n).</summary>
    /// <typeparam name="TModulus">The n modulus witness.</typeparam>
    /// <param name="multiplier">The m multiplier.</param>
    /// <returns>The order of the Ext group.</returns>
    public static BigInteger Ext1<TModulus>(long multiplier)
        where TModulus : struct, IModulus
    {
        var kernel = Tor1<TModulus>(multiplier);
        return new BigInteger(TModulus.Value) / kernel;
    }

    /// <summary>Lifts a residue through the projective cover Z → Z/nZ.</summary>
    /// <param name="modulus">The positive modulus n.</param>
    /// <param name="targetResidue">The residue to lift.</param>
    /// <param name="lift">The chosen integer representative.</param>
    /// <returns>True when modulus is positive.</returns>
    public static bool TryLiftProjective(int modulus, int targetResidue, out int lift)
    {
        if (modulus <= 0)
        {
            lift = 0;
            return false;
        }

        lift = ((targetResidue % modulus) + modulus) % modulus;
        return true;
    }
}
