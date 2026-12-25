using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The checked realization of the tropical semiring (program D; the ledger's G6, option (a)): the same
// choose-the-minimum, extend-by-addition semiring as MinPlus, but a finite sum the element type cannot
// hold is refused - Multiply throws OverflowException - where MinPlus saturates it into "unreachable".
// Zero is still Element.MaxValue, standing for an unreachable distance, and extending an unreachable
// distance stays unreachable.
//
// Numeric domain: every value Multiply returns is exact. A finite sum past either end of the type, or
// one landing exactly on the maximum (which would read as unreachable), throws instead, so a true
// distance is never mistaken for no path, negative operands included. The laws therefore hold wherever
// both sides return; the review's counterexample - (M - 1) extended by 10, then by -10 - throws on the
// first grouping rather than answering M. Integers only: checked() has no effect on a floating type,
// whose realization (infinity as its zero) is a separate one.
/// <summary>The min-plus semiring with checked extension: a finite sum the type cannot hold is refused.</summary>
/// <typeparam name="Element">An integer type whose maximum value stands for an unreachable distance.</typeparam>
public readonly struct CheckedMinPlus<Element> : ISelectiveSemiring<Element>
    where Element : IBinaryInteger<Element>, IMinMaxValue<Element>
{
    private const string UnrepresentableMessage =
        "The finite sum of these distances does not fit the element type below its maximum, which stands for unreachable.";

    /// <summary>The type's maximum value, standing for an unreachable distance.</summary>
    public static Element Zero => Element.MaxValue;

    /// <summary>Zero: the length of the empty path.</summary>
    public static Element One => Element.Zero;

    /// <summary>0: extending is exact.</summary>
    public static double MultiplyRoundoff => 0;

    /// <summary>The smaller of two distances.</summary>
    /// <param name="left">One distance.</param>
    /// <param name="right">The other distance.</param>
    /// <returns>The smaller.</returns>
    public static Element Add(Element left, Element right) => Element.Min(left, right);

    /// <summary>The sum of two distances, or <see cref="Zero"/> when either is unreachable.</summary>
    /// <param name="left">The distance extended.</param>
    /// <param name="right">The distance it is extended by.</param>
    /// <returns>The exact sum, or <see cref="Zero"/> when either distance is unreachable.</returns>
    /// <exception cref="OverflowException">
    /// Both distances are finite and their sum passes either end of the type or equals its maximum.
    /// </exception>
    public static Element Multiply(Element left, Element right)
    {
        if (left == Element.MaxValue || right == Element.MaxValue)
        {
            return Element.MaxValue;
        }

        var sum = checked(left + right);

        if (sum == Element.MaxValue)
        {
            throw new OverflowException(UnrepresentableMessage);
        }

        return sum;
    }
}
