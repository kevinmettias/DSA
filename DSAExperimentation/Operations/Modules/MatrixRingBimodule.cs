using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Operations.Modules;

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

        return WeightedStep<AgainstEdges>.OfEveryPair<RingSemiring<PrimeField<TModulus>, long>, long, JaggedWeights<long>>(
            new(left, value.Length), value);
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
