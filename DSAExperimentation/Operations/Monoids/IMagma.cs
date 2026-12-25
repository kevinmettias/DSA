namespace DSAExperimentation.Operations.Monoids;

// An operation on two values, and no law. In particular it need not be associative: combining from the left and from
// the right may give different results, as a sum that stops at the largest number does. It is what a computation asks
// for that takes its values in one fixed order and never groups them another way.
//
// The laws come on top, in two strengths. IRoundedMonoid has them up to rounding, with a stated bound, and ISemigroup
// and IMonoid (Domain/Mathematics/Algebra/Monoids) have them exactly.
/// <summary>A way to combine two values, with no law promised.</summary>
/// <typeparam name="Element">The value combined.</typeparam>
public interface IMagma<Element>
{
    /// <summary>Combines two values in order.</summary>
    /// <param name="left">The first operand.</param>
    /// <param name="right">The second operand.</param>
    /// <returns>The two combined, <paramref name="left"/> first.</returns>
    static abstract Element Combine(Element left, Element right);
}
