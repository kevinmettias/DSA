using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// A semigroup over Element: IMagma's Combine with the law that it is associative, exactly, so any grouping of a run of
// elements gives the same result. It is the law a monoid adds an identity to; IMonoid refines it, so a consumer that
// only combines elements needs neither an identity nor a group's inverse. It adds the law and no member. The law is
// checked by its witnesses' law suite, not enforced by the interface.
/// <summary>An associative way to combine two elements, with no identity.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface ISemigroup<Element> : IMagma<Element>;
