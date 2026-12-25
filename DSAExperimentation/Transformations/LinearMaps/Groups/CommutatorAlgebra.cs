using DSAExperimentation.Operations.Modules.LieAlgebras;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.Groups;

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
