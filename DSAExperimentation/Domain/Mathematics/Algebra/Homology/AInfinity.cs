using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Homology;

// A∞-algebras weaken U45's strict associativity of a dg-algebra: a graded vector space carries
// operations m_k of arity k (degree 2-k) whose Stasheff compositions vanish, so associativity holds
// only up to homotopy and the k=3 operation is the first Massey-product correction. The law suite
// evaluates every Stasheff relation through a stated arity over prime-field arithmetic. The truncated
// one-dimensional witness over F_3 has nonzero m2 and m3; the three m3∘m3 terms in the arity-5
// relation sum to 3·m3 = 0 in characteristic three, while breaking the sign or coefficient is killed.
/// <summary>A finite truncated A∞-algebra over a prime field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface IAInfinityAlgebra<TField>
    where TField : struct, IField<long>
{
    /// <summary>The highest arity whose operation may be nonzero; higher operations are zero.</summary>
    int MaxOrder { get; }

    /// <summary>The dimension of the graded vector space.</summary>
    int Dimension { get; }

    /// <summary>The cohomological degree of a basis element.</summary>
    /// <param name="basis">The basis index.</param>
    /// <returns>The degree.</returns>
    int BasisDegree(int basis);

    /// <summary>The structure coefficient of the arity-order operation.</summary>
    /// <param name="order">The arity k of m_k.</param>
    /// <param name="inputs">The k input basis indices.</param>
    /// <param name="output">The output basis index.</param>
    /// <returns>The field coefficient of output in m_k(inputs).</returns>
    long Coefficient(int order, IReadOnlyList<int> inputs, int output);
}

/// <summary>Checks the Stasheff A∞ relations over all basis tuples through a stated arity.</summary>
public static class AInfinityLaws
{
    /// <summary>Checks every A∞ relation for arities from one through <paramref name="maxArity"/>.</summary>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="algebra">The algebra candidate.</param>
    /// <param name="maxArity">The largest number of inputs whose relation is checked.</param>
    /// <returns>True when every Stasheff composition vanishes in the field.</returns>
    public static bool SatisfiesRelations<TField>(IAInfinityAlgebra<TField> algebra, int maxArity)
        where TField : struct, IField<long>
    {
        ArgumentNullException.ThrowIfNull(algebra);
        ArgumentOutOfRangeException.ThrowIfNegative(maxArity);

        for (var arity = 1; arity <= maxArity; arity++)
        {
            var tuples = BasisTuples(algebra.Dimension, arity);

            foreach (var inputs in tuples)
            {
                for (var output = 0; output < algebra.Dimension; output++)
                {
                    var sum = TField.Identity;

                    for (var innerOrder = 1; innerOrder <= arity; innerOrder++)
                    {
                        var outerOrder = arity - innerOrder + 1;

                        if (innerOrder > algebra.MaxOrder || outerOrder > algebra.MaxOrder)
                        {
                            continue;
                        }

                        for (var position = 0; position <= arity - innerOrder; position++)
                        {
                            var prefixDegree = 0;

                            for (var index = 0; index < position; index++)
                            {
                                prefixDegree += algebra.BasisDegree(inputs[index]);
                            }

                            var term = Compose(algebra, outerOrder, innerOrder, inputs, position, output);
                            var odd = (((innerOrder - 1) * (position + prefixDegree)) & 1) != 0;

                            if (odd)
                            {
                                term = TField.Invert(term);
                            }

                            sum = TField.Combine(sum, term);
                        }
                    }

                    if (sum != TField.Identity)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private static long Compose<TField>(
        IAInfinityAlgebra<TField> algebra,
        int outerOrder,
        int innerOrder,
        int[] inputs,
        int position,
        int output)
        where TField : struct, IField<long>
    {
        var innerInputs = new int[innerOrder];

        for (var index = 0; index < innerOrder; index++)
        {
            innerInputs[index] = inputs[position + index];
        }

        var result = TField.Identity;

        for (var intermediate = 0; intermediate < algebra.Dimension; intermediate++)
        {
            var innerCoefficient = algebra.Coefficient(innerOrder, innerInputs, intermediate);

            if (innerCoefficient == TField.Identity)
            {
                continue;
            }

            var outerInputs = new int[outerOrder];
            var cursor = 0;

            for (var index = 0; index < position; index++)
            {
                outerInputs[cursor++] = inputs[index];
            }

            outerInputs[cursor++] = intermediate;

            for (var index = position + innerOrder; index < inputs.Length; index++)
            {
                outerInputs[cursor++] = inputs[index];
            }

            var outerCoefficient = algebra.Coefficient(outerOrder, outerInputs, output);
            result = TField.Combine(result, TField.Multiply(innerCoefficient, outerCoefficient));
        }

        return result;
    }

    private static IReadOnlyList<int[]> BasisTuples(int dimension, int arity)
    {
        var count = 1;

        for (var index = 0; index < arity; index++)
        {
            count *= dimension;
        }

        var tuples = new List<int[]>(count);

        for (var value = 0; value < count; value++)
        {
            var tuple = new int[arity];
            var remaining = value;

            for (var index = 0; index < arity; index++)
            {
                tuple[index] = remaining % dimension;
                remaining /= dimension;
            }

            tuples.Add(tuple);
        }

        return tuples;
    }
}

/// <summary>The truncated one-dimensional A∞-algebra with nonzero m2 and m3 over a prime field.</summary>
/// <typeparam name="TModulus">The prime modulus; characteristic three makes the arity-five relation vanish.</typeparam>
public readonly struct OneDimensionalAInfinityAlgebra<TModulus> : IAInfinityAlgebra<PrimeField<TModulus>>
    where TModulus : struct, IPrimeModulus
{
    /// <inheritdoc/>
    public int MaxOrder => 3;

    /// <inheritdoc/>
    public int Dimension => 1;

    /// <inheritdoc/>
    public int BasisDegree(int basis)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(basis, 0);
        return 0;
    }

    /// <inheritdoc/>
    public long Coefficient(int order, IReadOnlyList<int> inputs, int output)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        if (order is < 2 or > 3)
        {
            return PrimeField<TModulus>.Identity;
        }

        if (inputs.Count != order || output != 0 || inputs.Any(input => input != 0))
        {
            return PrimeField<TModulus>.Identity;
        }

        return PrimeField<TModulus>.One;
    }
}
