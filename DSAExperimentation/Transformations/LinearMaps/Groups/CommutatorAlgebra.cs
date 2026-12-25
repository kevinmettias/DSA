using DSAExperimentation.Operations.Modules.LieAlgebras;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.Groups;

// [a, b] = ab − ba asks only for products and differences, so every ring that contains the field has it, however its
// elements are held. That the bracket is a Lie bracket follows from the ring's laws alone: written out, the twelve
// products of the Jacobi identity cancel in pairs because a product may be regrouped. It is 0 throughout where the ring
// commutes, so it says how far two elements are from commuting.
/// <summary>The elements of a ring with the commutator ab − ba.</summary>
/// <typeparam name="TElement">The numbers that the elements can be multiplied by.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
/// <typeparam name="TVector">The elements, such as matrices.</typeparam>
/// <typeparam name="TRing">Their ring, in which the numbers commute with everything.</typeparam>
public readonly struct CommutatorAlgebra<TElement, TField, TVector, TRing> : ILieAlgebra<TElement, TField, TVector>
    where TField : struct, IField<TElement>
    where TVector : notnull
    where TRing : struct, IRing<TVector>
{
    /// <inheritdoc/>
    public static TVector Bracket(TVector left, TVector right) =>
        TRing.Combine(TRing.Multiply(left, right), TRing.Invert(TRing.Multiply(right, left)));
}
