using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.ChainComplexes;

// A differential graded algebra over a field witness: U4's finite chain complex with a graded
// multiplication and a degree -1 differential whose square vanishes. The exterior dg-algebra
// Lambda(e1, e2) witness has d(e1)=d(e2)=1 and d(e1 wedge e2)=e2-e1, so d^2=0 is non-vacuous and
// the Leibniz law is checkable.
/// <summary>A finite differential graded algebra: a graded product over a chain complex.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public interface IDifferentialGradedAlgebra<TField> : IChainComplex<TField>
    where TField : struct, IField<long>
{
    /// <summary>Multiplies two homogeneous elements into their sum degree.</summary>
    /// <param name="leftDegree">The left degree.</param>
    /// <param name="left">The left coefficients.</param>
    /// <param name="rightDegree">The right degree.</param>
    /// <param name="right">The right coefficients.</param>
    /// <returns>The product coefficients in degree leftDegree + rightDegree.</returns>
    long[] Multiply(int leftDegree, long[] left, int rightDegree, long[] right);
}

// The exterior dg-algebra witness on two degree-one generators over a field witness.
/// <summary>The exterior dg-algebra on two degree-one generators over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public readonly struct ExteriorDgAlgebra2<TField> : IDifferentialGradedAlgebra<TField>
    where TField : struct, IField<long>
{
    /// <inheritdoc/>
    public int DegreeCount => 3;

    /// <inheritdoc/>
    public int RankAt(int degree) => degree switch
    {
        0 => 1,
        1 => 2,
        2 => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(degree)),
    };

    /// <inheritdoc/>
    public long[][] BoundaryAt(int degree) => degree switch
    {
        0 => [],
        1 => [[TField.One, TField.One]],
        2 => [[TField.Invert(TField.One)], [TField.One]],
        _ => throw new ArgumentOutOfRangeException(nameof(degree)),
    };

    /// <inheritdoc/>
    public long[] Multiply(int leftDegree, long[] left, int rightDegree, long[] right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (leftDegree == 0)
        {
            var result = new long[RankAt(rightDegree)];

            for (var index = 0; index < result.Length; index++)
            {
                result[index] = TField.Multiply(left[0], right[index]);
            }

            return result;
        }

        if (rightDegree == 0)
        {
            var result = new long[RankAt(leftDegree)];

            for (var index = 0; index < result.Length; index++)
            {
                result[index] = TField.Multiply(left[index], right[0]);
            }

            return result;
        }

        if (leftDegree == 1 && rightDegree == 1)
        {
            var determinant = TField.Combine(
                TField.Multiply(left[0], right[1]),
                TField.Invert(TField.Multiply(left[1], right[0])));
            return [determinant];
        }

        return [];
    }
}
