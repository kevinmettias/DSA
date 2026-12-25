namespace DSAExperimentation.Operations.Semirings;

// Arithmetic that says of every law whether it keeps it, and how nearly. A formula may be rewritten by a law only over
// numbers that keep it: regrouping a sum changes nothing over the integers, a little over doubles, and a rule of fractions
// such as (a / b) · b = a is simply false over the integers.
//
// The error of a law bounds the distance between its two sides, relative to the size of the result. The size is what the
// result would be if every number in it were positive and every difference a sum: |a| + |b| + |c| for (a + b) − c. So the
// two sides of a sum that almost cancels can be far apart when they are compared with the sum itself.
//
// Numeric domain: the one the witness states for its operations. A law speaks of the points where both sides have a value.
/// <summary>Arithmetic that states how far it is from each law.</summary>
/// <typeparam name="Element">The type of the numbers.</typeparam>
public interface ILawfulArithmetic<Element> : IArithmetic<Element>, IRoundedSemiring<Element>
{
    /// <summary>How far apart the two sides of a law can be.</summary>
    /// <param name="law">The law.</param>
    /// <returns>
    /// 0 when the law holds exactly, a bound relative to the size of the result when it holds up to rounding, and
    /// <see langword="null"/> when it does not hold.
    /// </returns>
    static abstract double? ErrorOf(ArithmeticLaw law);
}
