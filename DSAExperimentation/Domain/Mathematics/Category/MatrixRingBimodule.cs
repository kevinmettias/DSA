using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The F_p^2 bimodule with left M_2(F_p) matrix action and right F_p scalar action.</summary>
/// <typeparam name="TModulus">The prime modulus.</typeparam>
public readonly struct MatrixRingBimodule<TModulus> : IBimodule<long[], long[][], long>
    where TModulus : struct, IPrimeModulus
{
    /// <inheritdoc/>
    public long[] LeftAct(long[][] left, long[] value)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(value);

        if (left.Length != value.Length || left.Length == 0 || left.Any(row => row.Length != value.Length))
        {
            throw new ArgumentException("The matrix and vector dimensions must agree.");
        }

        var result = new long[value.Length];

        for (var row = 0; row < left.Length; row++)
        {
            var sum = PrimeField<TModulus>.Identity;

            for (var column = 0; column < value.Length; column++)
            {
                sum = PrimeField<TModulus>.Combine(sum, PrimeField<TModulus>.Multiply(left[row][column], value[column]));
            }

            result[row] = sum;
        }

        return result;
    }

    /// <inheritdoc/>
    public long[] RightAct(long[] value, long right)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new long[value.Length];

        for (var index = 0; index < value.Length; index++)
        {
            result[index] = PrimeField<TModulus>.Multiply(value[index], right);
        }

        return result;
    }
}
