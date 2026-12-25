using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Operations.Rings;

// A commutative ring in which one element can be divided by another with a remainder smaller than the divisor. Dividing
// the divisor by the remainder again and again therefore ends, and that is all Euclid's algorithm needs.
//
// Laws: dividend = quotient · divisor + remainder, and the remainder is 0 or smaller in size than the divisor. Which sign
// the remainder has is the witness's choice. The integers here give it the dividend's, as C#'s operators do.
/// <summary>A commutative ring with division that leaves a remainder smaller than the divisor.</summary>
/// <typeparam name="Element">The ring's value type.</typeparam>
public interface IEuclideanRing<Element> : ICommutativeRing<Element>
{
    /// <summary>Divides one element by another.</summary>
    /// <param name="dividend">The element divided.</param>
    /// <param name="divisor">The element it is divided by, not 0.</param>
    /// <returns>The quotient, and what is left of the dividend after taking the divisor that many times.</returns>
    /// <exception cref="DivideByZeroException">The divisor is 0.</exception>
    static abstract (Element Quotient, Element Remainder) DivideWithRemainder(Element dividend, Element divisor);
}
