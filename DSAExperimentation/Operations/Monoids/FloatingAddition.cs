using System.Numerics;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Operations.Monoids;

// The sum over a floating type, whose grouping changes its last digits: (0.1 + 0.2) + 0.3 is not 0.1 + (0.2 + 0.3).
// Addition is the sum over integers and has the exact laws, and an inverse with them. This one has neither. A value
// that was added cannot be taken out again by subtracting it: 1e16 + 1 - 1e16 is 0.
//
// The size of a sum is the sum of the sizes, |a| + |b|.
//
// Numeric domain: finite values whose sums stay finite. A sum never falls below the range where the bound holds, since
// adding two numbers of the type loses nothing there.
/// <summary>The sum of floating-point numbers, associative up to rounding.</summary>
/// <typeparam name="Element">A floating-point type.</typeparam>
public readonly struct FloatingAddition<Element> : IRoundedMonoid<Element>
    where Element : IFloatingPointIeee754<Element>
{
    /// <summary>Zero, the sum of no values.</summary>
    public static Element Identity => Element.Zero;

    /// <summary>The rounding of one addition.</summary>
    public static double CombineRoundoff => RoundingError.Unit<Element>();

    /// <summary>The sum of two values, rounded.</summary>
    /// <param name="left">One value.</param>
    /// <param name="right">The other value.</param>
    /// <returns>Their sum.</returns>
    public static Element Combine(Element left, Element right) => left + right;
}
