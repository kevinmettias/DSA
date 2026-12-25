using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

// Derived functors by their definition: take a free resolution, apply the functor, take homology. Tor is the
// homology of F ⊗ Z/b and Ext that of Hom(F, Z/b), both finite complexes modulo b, so U4's homology engine
// counts them. In degree 0 they are M ⊗ Z/b and Hom(M, Z/b); what is left in the higher degrees is what
// tensoring or mapping lost. A free module is projective, and TryLift is that property: a map out of it
// factors through any surjection, one generator at a time. The full model-category and derived-category
// structures stay documented laws.
/// <summary>Checks the differential law, computes finite Tor and Ext groups, and lifts maps out of free modules.</summary>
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

    /// <summary>Computes the order of Tor in one degree, of the resolved module with Z/b.</summary>
    /// <typeparam name="TModulus">The modulus b.</typeparam>
    /// <param name="resolution">A free resolution of the first module.</param>
    /// <param name="degree">The degree, from 0; in degree 0 it is the tensor product.</param>
    /// <returns>How many elements the group has.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The resolution was cut off before the next degree.</exception>
    public static BigInteger Tor<TModulus>(FreeResolution resolution, int degree)
        where TModulus : struct, IModulus
    {
        ThrowIfCutOff(resolution, degree);
        return degree < resolution.DegreeCount
            ? FiniteChainHomology.Orders(resolution.Tensor<TModulus>())[degree]
            : BigInteger.One;
    }

    /// <summary>Computes the order of Ext in one degree, from the resolved module to Z/b.</summary>
    /// <typeparam name="TModulus">The modulus b.</typeparam>
    /// <param name="resolution">A free resolution of the first module.</param>
    /// <param name="degree">The degree, from 0; in degree 0 it is the group of homomorphisms.</param>
    /// <returns>How many elements the group has.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The resolution was cut off before the next degree.</exception>
    public static BigInteger Ext<TModulus>(FreeResolution resolution, int degree)
        where TModulus : struct, IModulus
    {
        ThrowIfCutOff(resolution, degree);
        return degree < resolution.DegreeCount
            ? FiniteChainHomology.Orders(resolution.Hom<TModulus>())[^(degree + 1)]
            : BigInteger.One;
    }

    /// <summary>Computes |Tor_1(Z/m, Z/n)| over the integers.</summary>
    /// <typeparam name="TModulus">The n modulus witness.</typeparam>
    /// <param name="order">m, or 0 for the group Z.</param>
    /// <returns>gcd(m, n), the elements of Z/n that m kills; 1 for Z, which is free.</returns>
    public static BigInteger Tor1<TModulus>(long order)
        where TModulus : struct, IModulus => Tor<TModulus>(FreeResolution.OfAbelianGroup(order), 1);

    /// <summary>Computes |Ext^1(Z/m, Z/n)| over the integers.</summary>
    /// <typeparam name="TModulus">The n modulus witness.</typeparam>
    /// <param name="order">m, or 0 for the group Z.</param>
    /// <returns>gcd(m, n), what is left of Z/n after the multiples of m are divided out; 1 for Z.</returns>
    public static BigInteger Ext1<TModulus>(long order)
        where TModulus : struct, IModulus => Ext<TModulus>(FreeResolution.OfAbelianGroup(order), 1);

    /// <summary>Lifts a map out of a free module through another map onto the same target: finds h with g h = f.</summary>
    /// <typeparam name="TModulus">The modulus of the ring.</typeparam>
    /// <param name="through">g, a row per coordinate of the target.</param>
    /// <param name="map">f, a row per coordinate of the target and a column per generator of the free module.</param>
    /// <param name="lift">h, a row per coordinate of g's source; empty when there is none.</param>
    /// <returns>Whether every generator's image under f is in the image of g; always, when g is onto.</returns>
    public static bool TryLift<TModulus>(long[][] through, long[][] map, out long[][] lift)
        where TModulus : struct, IModulus
    {
        ArgumentNullException.ThrowIfNull(through);
        ArgumentNullException.ThrowIfNull(map);

        if (through.Length == 0 || through.Length != map.Length)
        {
            throw new ArgumentException("Both maps need one row per coordinate of the same nonzero target.");
        }

        var images = new long[map[0].Length][];
        lift = [];

        for (var generator = 0; generator < images.Length; generator++)
        {
            var column = generator;

            if (!ResidueRingLinearSystem<TModulus>.TrySolve(through, [.. map.Select(row => row[column])], out images[generator]))
            {
                return false;
            }
        }

        lift = [.. Enumerable.Range(0, through[0].Length).Select(row => images.Select(image => image[row]).ToArray())];
        return true;
    }

    // A resolution cut off at some degree is missing the map into it, so that degree's homology is unknown.
    private static void ThrowIfCutOff(FreeResolution resolution, int degree)
    {
        ArgumentNullException.ThrowIfNull(resolution);
        ArgumentOutOfRangeException.ThrowIfNegative(degree);

        if (!resolution.IsComplete)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(degree, resolution.DegreeCount - 1);
        }
    }
}
