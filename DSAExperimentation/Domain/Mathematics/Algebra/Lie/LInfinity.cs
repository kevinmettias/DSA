using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// L∞-algebras weaken U12's strict Jacobi identity: a graded vector space carries alternating higher
// brackets l_k whose homotopy-Jacobi (Stasheff) compositions vanish. The law suite checks the relations
// through a stated arity; the two-dimensional witness over F_3 has l2 = 0 and l3(e0,e0,e0) = e0, so the
// arity-five l3∘l3 composition is 3·e0 = 0 in characteristic three while the lower relations are exact.
/// <summary>A finite truncated L∞-algebra over a prime field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface ILInfinityAlgebra<TField>
    where TField : struct, IField<long>
{
    /// <summary>The highest bracket arity; higher brackets are zero.</summary>
    int MaxOrder { get; }

    /// <summary>The dimension of the graded vector space.</summary>
    int Dimension { get; }

    /// <summary>The cohomological degree of a basis element.</summary>
    /// <param name="basis">The basis index.</param>
    /// <returns>The degree.</returns>
    int BasisDegree(int basis);

    /// <summary>The coefficient of output in the arity-order bracket.</summary>
    /// <param name="order">The bracket arity k of l_k.</param>
    /// <param name="inputs">The k input basis indices.</param>
    /// <param name="output">The output basis index.</param>
    /// <returns>The field coefficient.</returns>
    long Coefficient(int order, IReadOnlyList<int> inputs, int output);
}

/// <summary>Checks the homotopy-Jacobi L∞ relations over all basis tuples through a stated arity.</summary>
public static class LInfinityLaws
{
    /// <summary>Checks every L∞ relation for arities from one through <paramref name="maxArity"/>.</summary>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="algebra">The L∞ algebra candidate.</param>
    /// <param name="maxArity">The largest number of inputs whose relation is checked.</param>
    /// <returns>True when every homotopy-Jacobi composition vanishes in the field.</returns>
    public static bool SatisfiesRelations<TField>(ILInfinityAlgebra<TField> algebra, int maxArity)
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
        ILInfinityAlgebra<TField> algebra,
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

/// <summary>The two-dimensional truncated L∞-algebra with l2 = 0 and nonzero l3(e0,e0,e0) = e0.</summary>
/// <typeparam name="TModulus">The prime modulus; characteristic three makes the arity-five relation vanish.</typeparam>
public readonly struct TwoDimensionalLInfinityAlgebra<TModulus> : ILInfinityAlgebra<PrimeField<TModulus>>
    where TModulus : struct, IPrimeModulus
{
    /// <inheritdoc/>
    public int MaxOrder => 3;

    /// <inheritdoc/>
    public int Dimension => 2;

    /// <inheritdoc/>
    public int BasisDegree(int basis)
    {
        if (basis is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(basis));
        }

        return 0;
    }

    /// <inheritdoc/>
    public long Coefficient(int order, IReadOnlyList<int> inputs, int output)
    {
        ArgumentNullException.ThrowIfNull(inputs);

        if (order != 3 || inputs.Count != 3 || output != 0)
        {
            return PrimeField<TModulus>.Identity;
        }

        return inputs[0] == 0 && inputs[1] == 0 && inputs[2] == 0
            ? PrimeField<TModulus>.One
            : PrimeField<TModulus>.Identity;
    }
}
