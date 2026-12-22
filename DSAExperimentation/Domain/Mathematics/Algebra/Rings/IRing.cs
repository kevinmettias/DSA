using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// A ring over Element: an abelian group under addition, inherited from IAbelianGroup (Identity is the
// additive zero, Combine is addition and Invert is additive negation), together with an associative
// multiplication with identity One, distributing over addition on both sides and annihilating under
// addition's zero. Addition's commutativity is inherited with IAbelianGroup; multiplicative
// commutativity is ICommutativeRing's refinement. All laws are stated here and checked by the law
// suites, not enforced by the interface.
/// <summary>A ring: an abelian group under addition with an associative, distributing multiplication.</summary>
/// <typeparam name="Element">The ring's value type.</typeparam>
public interface IRing<Element> : IAbelianGroup<Element>
{
    /// <summary>The identity of Multiply: one.</summary>
    static abstract Element One { get; }

    /// <summary>Multiplies two elements associatively, with One as its identity and Zero annihilating.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>Their product.</returns>
    static abstract Element Multiply(Element left, Element right);
}
