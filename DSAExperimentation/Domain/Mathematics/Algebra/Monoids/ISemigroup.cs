namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// A semigroup over Element: an associative Combine with no identity. It is the law a monoid adds an
// identity to; IMonoid refines it, so a consumer that only combines elements needs neither an identity
// nor a group's inverse. The associativity law is stated here and checked by its witnesses' law suite,
// not enforced by the interface.
/// <summary>An associative way to combine two elements, with no identity.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface ISemigroup<Element>
{
    /// <summary>
    /// Combines two elements in order, associatively, so any grouping of a run of elements gives the same result.
    /// </summary>
    /// <param name="left">The first operand.</param>
    /// <param name="right">The second operand.</param>
    /// <returns>The two elements combined, <paramref name="left"/> first.</returns>
    static abstract Element Combine(Element left, Element right);
}
