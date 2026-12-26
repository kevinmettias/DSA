using DSAExperimentation.Operations.Modules.Algebras;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Operations.Modules.Free;

// MonoidAlgebra over a group. The inverses of the group give the ring more than products: each group element is sent to the
// pair of itself with itself, to 1 and to its inverse, and the linear maps with these values are what makes a Hopf algebra.
// The pairs are again a group, so the coproduct lies in the group algebra of the group with itself.
//
// Over the whole numbers under addition the elements are polynomials with negative powers, and the antipode puts 1/t for t.
/// <summary>The group algebra: finite sums of group elements, with the Hopf algebra structure that every one has.</summary>
/// <typeparam name="Basis">The elements of the group.</typeparam>
/// <typeparam name="Element">The coefficients.</typeparam>
/// <typeparam name="TGroup">The group.</typeparam>
/// <typeparam name="TRing">The ring of the coefficients.</typeparam>
public readonly struct GroupAlgebra<Basis, Element, TGroup, TRing>
    : IHopfAlgebra<FormalSum<Basis, Element>, FormalSum<(Basis First, Basis Second), Element>, Element>
    where Basis : notnull
    where TGroup : struct, IGroup<Basis>
    where TRing : struct, ICommutativeRing<Element>
{
    /// <summary>The sum without terms.</summary>
    public static FormalSum<Basis, Element> Identity => MonoidAlgebra<Basis, Element, TGroup, TRing>.Identity;

    /// <summary>The group's identity, taken once.</summary>
    public static FormalSum<Basis, Element> One => MonoidAlgebra<Basis, Element, TGroup, TRing>.One;

    /// <summary>The sum of two elements.</summary>
    /// <param name="left">The first element.</param>
    /// <param name="right">The second element.</param>
    /// <returns>Their sum.</returns>
    public static FormalSum<Basis, Element> Combine(FormalSum<Basis, Element> left, FormalSum<Basis, Element> right) =>
        MonoidAlgebra<Basis, Element, TGroup, TRing>.Combine(left, right);

    /// <summary>The element with every coefficient negated.</summary>
    /// <param name="value">The element.</param>
    /// <returns>What gives zero together with it.</returns>
    public static FormalSum<Basis, Element> Invert(FormalSum<Basis, Element> value) =>
        MonoidAlgebra<Basis, Element, TGroup, TRing>.Invert(value);

    /// <summary>The product that extends the group's.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>The product.</returns>
    public static FormalSum<Basis, Element> Multiply(FormalSum<Basis, Element> left, FormalSum<Basis, Element> right) =>
        MonoidAlgebra<Basis, Element, TGroup, TRing>.Multiply(left, right);

    /// <summary>Each group element becomes the pair of itself with itself.</summary>
    /// <param name="value">The element.</param>
    /// <returns>Its coproduct, over pairs of group elements.</returns>
    public static FormalSum<(Basis First, Basis Second), Element> Coproduct(FormalSum<Basis, Element> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FreeModule<(Basis First, Basis Second), Element, TRing>.Sum(
            value.Terms.Select(term => (term.Value, (term.Key, term.Key))));
    }

    /// <summary>The sum of the coefficients.</summary>
    /// <param name="value">The element.</param>
    /// <returns>Its counit.</returns>
    public static Element Counit(FormalSum<Basis, Element> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Terms.Values.Aggregate(TRing.Identity, TRing.Combine);
    }

    /// <summary>Each group element becomes its inverse.</summary>
    /// <param name="value">The element.</param>
    /// <returns>Its antipode.</returns>
    public static FormalSum<Basis, Element> Antipode(FormalSum<Basis, Element> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FreeModule<Basis, Element, TRing>.Sum(value.Terms.Select(term => (term.Value, TGroup.Invert(term.Key))));
    }
}
