using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// A Lie algebra over a field witness: a vector space with a bilinear bracket that is alternating ([x,x] = 0) and
// satisfies the Jacobi identity [x,[y,z]] + [y,[z,x]] + [z,[x,y]] = 0. Both laws are linear in each argument, so they hold
// everywhere when they hold on a basis, where the law suite checks them. An algebra given by a table instead of a type is
// a FiniteLieAlgebra.
/// <summary>A Lie algebra's bracket.</summary>
/// <typeparam name="TElement">The coefficients.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
/// <typeparam name="TVector">The vector representation.</typeparam>
public interface ILieAlgebra<TElement, TField, TVector>
    where TField : struct, IField<TElement>
    where TVector : notnull
{
    /// <summary>The Lie bracket of two vectors.</summary>
    /// <param name="left">The first vector.</param>
    /// <param name="right">The second vector.</param>
    /// <returns>[left, right].</returns>
    static abstract TVector Bracket(TVector left, TVector right);
}

/// <summary>Three-dimensional space with the cross product, which is the Lie algebra of the rotations.</summary>
/// <typeparam name="TElement">The coefficients.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public readonly struct CrossProductAlgebra<TElement, TField> : ILieAlgebra<TElement, TField, (TElement X, TElement Y, TElement Z)>
    where TField : struct, IField<TElement>
{
    /// <inheritdoc/>
    public static (TElement X, TElement Y, TElement Z) Bracket(
        (TElement X, TElement Y, TElement Z) left, (TElement X, TElement Y, TElement Z) right) =>
        (Minor(left.Y, right.Z, left.Z, right.Y), Minor(left.Z, right.X, left.X, right.Z), Minor(left.X, right.Y, left.Y, right.X));

    private static TElement Minor(TElement first, TElement second, TElement third, TElement fourth) =>
        TField.Combine(TField.Multiply(first, second), TField.Invert(TField.Multiply(third, fourth)));
}

/// <summary>All square matrices of one size with the commutator.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
/// <typeparam name="TSize">The number of rows.</typeparam>
public readonly struct CommutatorAlgebra<TElement, TField, TSize> : ILieAlgebra<TElement, TField, TElement[]>
    where TField : struct, IField<TElement>
    where TSize : struct, IMatrixSize
{
    /// <inheritdoc/>
    public static TElement[] Bracket(TElement[] left, TElement[] right) =>
        MatrixLieAlgebra<TElement, TField>.Bracket(left, right, TSize.Size);
}
