using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The bottleneck semiring: a path's capacity is its narrowest edge (Multiply is the minimum), and the
// best of two paths is the wider (Add is the maximum), so a closure over it is the widest-path problem.
// Zero is the type's minimum, "no capacity", and One its maximum, the unlimited capacity of the empty
// path. Both operations are idempotent and a cycle can never widen a path, so the closure is exact.
//
// Numeric domain: exact for every value between MinValue and MaxValue. A floating-point type has
// values beyond them - the infinities, where Zero and One stop being identities - and NaN, which
// Max and Min propagate; neither belongs in a capacity.
/// <summary>The max-min semiring: Add is the maximum, Multiply is the minimum; capacities of the widest path.</summary>
/// <typeparam name="Element">An ordered type whose minimum stands for "no capacity" and maximum for "unlimited".</typeparam>
public readonly struct MaxMin<Element> : ISelectiveSemiring<Element>
    where Element : INumber<Element>, IMinMaxValue<Element>
{
    /// <summary>The type's minimum value: no capacity, no path.</summary>
    public static Element Zero => Element.MinValue;

    /// <summary>The type's maximum value: the unlimited capacity of the empty path.</summary>
    public static Element One => Element.MaxValue;

    /// <summary>0: extending is exact.</summary>
    public static double MultiplyRoundoff => 0;

    /// <summary>The wider of two capacities.</summary>
    /// <param name="left">One capacity.</param>
    /// <param name="right">The other capacity.</param>
    /// <returns>The larger.</returns>
    public static Element Add(Element left, Element right) => Element.Max(left, right);

    /// <summary>The narrower of two capacities: a path is as wide as its narrowest edge.</summary>
    /// <param name="left">The capacity extended.</param>
    /// <param name="right">The capacity it is extended by.</param>
    /// <returns>The smaller.</returns>
    public static Element Multiply(Element left, Element right) => Element.Min(left, right);
}
