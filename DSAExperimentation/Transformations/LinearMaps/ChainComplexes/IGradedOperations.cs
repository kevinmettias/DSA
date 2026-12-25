using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Products.Tuples;

namespace DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

// What an A-infinity and an L-infinity algebra have in common, which is everything but their relations: a finite graded
// vector space with one operation of each arity k, homogeneous of degree 2 - k. The two differ in which composites of
// two operations must cancel, so each keeps its own laws and both compose operations here.
/// <summary>A finite graded vector space with one multilinear operation in each arity, given on a basis.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface IGradedOperations<TField>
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

    /// <summary>The structure coefficient of the operation of one arity.</summary>
    /// <param name="order">The arity k, from 1 to <see cref="MaxOrder"/>.</param>
    /// <param name="inputs">The k input basis indices.</param>
    /// <param name="output">The output basis index.</param>
    /// <returns>The field coefficient of the output in the operation's value on the inputs.</returns>
    long Coefficient(int order, IReadOnlyList<int> inputs, int output);
}

/// <summary>Reads and composes graded operations on basis elements.</summary>
internal static class GradedOperations
{
    /// <summary>Whether the operation of each arity k raises total degree by 2 - k.</summary>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="operations">The operations.</param>
    /// <returns>True when no nonzero coefficient joins inputs and output of other degrees.</returns>
    internal static bool AreHomogeneous<TField>(IGradedOperations<TField> operations)
        where TField : struct, IField<long>
    {
        for (var order = 1; order <= operations.MaxOrder; order++)
        {
            foreach (var inputs in BoundedTuples.Below(operations.Dimension, order))
            {
                var degree = inputs.Sum(operations.BasisDegree) + 2 - order;

                for (var output = 0; output < operations.Dimension; output++)
                {
                    if (operations.BasisDegree(output) != degree && operations.Coefficient(order, inputs, output) != TField.Identity)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>Adds or subtracts one composite: an operation applied to a block, and its value put between the others.</summary>
    /// <typeparam name="TField">The coefficient field witness.</typeparam>
    /// <param name="operations">The operations.</param>
    /// <param name="before">The inputs of the outer operation before the block.</param>
    /// <param name="block">The inputs of the inner operation.</param>
    /// <param name="after">The inputs of the outer operation after the block.</param>
    /// <param name="isNegative">Whether the composite is subtracted.</param>
    /// <param name="sum">The running sum, a coefficient for each basis element.</param>
    internal static void AddComposite<TField>(
        IGradedOperations<TField> operations,
        ReadOnlySpan<int> before,
        ReadOnlySpan<int> block,
        ReadOnlySpan<int> after,
        bool isNegative,
        long[] sum)
        where TField : struct, IField<long>
    {
        var outerOrder = before.Length + 1 + after.Length;

        if (block.Length > operations.MaxOrder || outerOrder > operations.MaxOrder)
        {
            return;
        }

        int[] innerInputs = [.. block];
        int[] outerInputs = [.. before, 0, .. after];

        for (var middle = 0; middle < operations.Dimension; middle++)
        {
            var inner = operations.Coefficient(block.Length, innerInputs, middle);

            if (inner == TField.Identity)
            {
                continue;
            }

            inner = isNegative ? TField.Invert(inner) : inner;
            outerInputs[before.Length] = middle;

            for (var output = 0; output < sum.Length; output++)
            {
                sum[output] = TField.Combine(sum[output], TField.Multiply(inner, operations.Coefficient(outerOrder, outerInputs, output)));
            }
        }
    }
}
