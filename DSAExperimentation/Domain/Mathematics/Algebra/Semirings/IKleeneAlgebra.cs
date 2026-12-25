namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// A Kleene algebra is a U1 semiring with a star closure: Star(a) is the least fixed point of
// x = One + a*x, intuitively finitely many repetitions of a. The semiring operations are language
// union and concatenation, Zero is the empty language and One the epsilon language. The union of a language
// with itself is that language, so Add is idempotent. Its laws are exact: a least fixed point is not reached by rounding.
/// <summary>A semiring with a star closure operation.</summary>
/// <typeparam name="Element">The algebra element type.</typeparam>
public interface IKleeneAlgebra<Element> : IIdempotentSemiring<Element>, ISemiring<Element>
{
    /// <summary>Returns the reflexive-transitive closure (zero or more repetitions) of an element.</summary>
    /// <param name="value">The element to close.</param>
    /// <returns>value*.</returns>
    static abstract Element Star(Element value);
}
