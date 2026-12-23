using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

// The Fourier transform of the group (Z/2)^n over the reals: its characters are the signs
// (-1)^popcount(k & x), so the transform needs no root of unity and its matrix is the Sylvester-Hadamard
// one. FiniteFourier is the cyclic group's transform; this is the elementary abelian 2-group's, whose
// table is indexed by bit mask and whose convolution is the one over XOR. The matrix is a tensor power of
// [[1, 1], [1, -1]], which is what lets the transform run one bit at a time, a butterfly per pair.
//
// The forward transform is unnormalized, so applying it twice multiplies by the length; Inverse divides
// that back out. Both leave the caller's table alone.
//
// Complexity law: O(N log N) additions for a table of N = 2^n values.
/// <summary>The Walsh-Hadamard transform: Fourier analysis on bit masks, over the reals.</summary>
public static class WalshHadamardTransform
{
    private const string LengthRequirement = "The table length must be a positive power of two.";

    /// <summary>Computes the unnormalized coefficients of a table indexed by bit mask.</summary>
    /// <param name="values">The table, its length a positive power of two.</param>
    /// <returns>At each mask k, the sum over x of values[x] signed by the parity of k and x's common bits.</returns>
    /// <exception cref="ArgumentException">The table's length is not a positive power of two.</exception>
    public static double[] Forward(IReadOnlyList<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (!BitOperations.IsPow2(values.Count))
        {
            throw new ArgumentException(LengthRequirement, nameof(values));
        }

        double[] coefficients = [.. values];

        for (var bit = 1; bit < coefficients.Length; bit <<= 1)
        {
            TransformBit(coefficients, bit);
        }

        return coefficients;
    }

    // One bit's factor [[1, 1], [1, -1]]: every pair of masks that differ in that bit alone, the clear one first.
    private static void TransformBit(double[] coefficients, int bit)
    {
        for (var mask = 0; mask < coefficients.Length; mask++)
        {
            if ((mask & bit) == 0)
            {
                var (clear, set) = (coefficients[mask], coefficients[mask | bit]);
                coefficients[mask] = clear + set;
                coefficients[mask | bit] = clear - set;
            }
        }
    }

    /// <summary>Recovers a table from its unnormalized coefficients.</summary>
    /// <param name="coefficients">The coefficients <see cref="Forward"/> gives.</param>
    /// <returns>The table indexed by bit mask.</returns>
    /// <exception cref="ArgumentException">The number of coefficients is not a positive power of two.</exception>
    public static double[] Inverse(IReadOnlyList<double> coefficients)
    {
        var values = Forward(coefficients);

        for (var index = 0; index < values.Length; index++)
        {
            values[index] /= values.Length;
        }

        return values;
    }
}
