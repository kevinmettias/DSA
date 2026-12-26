using DSAExperimentation.Operations.Semirings.Rings;

namespace DSAExperimentation.Operations.Modules.Algebras;

// Beside its product, which makes one element of two, a Hopf algebra has a coproduct that makes a sum of pairs of one. The
// coproduct and the counit keep sums and products, and satisfy the laws of a monoid read backwards: taking the first half of
// each pair apart again gives the same triples as taking the second half apart, and replacing one half by its counit gives
// back the element. The antipode takes the place of an inverse: applied to one half of every pair before the two are
// multiplied, it leaves the counit times 1. There is at most one such map, and it turns products round.
/// <summary>A ring with a coproduct, a counit and an antipode.</summary>
/// <typeparam name="Element">The elements.</typeparam>
/// <typeparam name="Tensor">The sums of pairs of elements.</typeparam>
/// <typeparam name="Scalar">The coefficients.</typeparam>
public interface IHopfAlgebra<Element, Tensor, Scalar> : IRing<Element>
{
    /// <summary>The coproduct of an element.</summary>
    /// <param name="value">The element.</param>
    /// <returns>A sum of pairs.</returns>
    static abstract Tensor Coproduct(Element value);

    /// <summary>The counit of an element.</summary>
    /// <param name="value">The element.</param>
    /// <returns>A coefficient.</returns>
    static abstract Scalar Counit(Element value);

    /// <summary>The antipode of an element.</summary>
    /// <param name="value">The element.</param>
    /// <returns>Another element.</returns>
    static abstract Element Antipode(Element value);
}
