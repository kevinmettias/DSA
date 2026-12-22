using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Homology;

// The exterior dg-algebra witness on two degree-one generators over a field witness: U4's finite
// chain complex with d(e1)=d(e2)=1 and d(e1 wedge e2)=e2-e1, so d^2=0 is non-vacuous, and a graded
// wedge product. The IDifferentialGradedAlgebra contract and zero-differential ExteriorAlgebra live
// beside this witness; the nonzero differential makes the Leibniz law checkable.
/// <summary>The exterior dg-algebra on two degree-one generators over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public readonly struct ExteriorDgAlgebra2<TField> : IChainComplex<TField>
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
