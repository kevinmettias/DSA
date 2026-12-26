namespace DSAExperimentation.Values.Numbers.DualNumbers;

/// <summary>The nilpotent infinitesimal law and automatic differentiation by dual numbers.</summary>
public static class NilpotentInfinitesimal
{
    /// <summary>The infinitesimal ε with ε² = 0.</summary>
    public static DualNumber<RealNumber> Infinitesimal => DualNumber<RealNumber>.Epsilon;

    /// <summary>Says whether a dual number squares to zero.</summary>
    /// <param name="value">The dual number.</param>
    /// <returns>True when value·value is the additive identity.</returns>
    public static bool IsNilpotent(DualNumber<RealNumber> value) =>
        DualNumber<RealNumber>.Multiply(value, value) == DualNumber<RealNumber>.Zero;

    /// <summary>Says whether the infinitesimal satisfies the synthetic axiom ε² = 0.</summary>
    /// <returns>True when ε is nonzero and squares to zero.</returns>
    public static bool SatisfiesNilpotentAxiom =>
        Infinitesimal != DualNumber<RealNumber>.Zero && IsNilpotent(Infinitesimal);

    /// <summary>Evaluates a function on a dual point, returning value and derivative together.</summary>
    /// <param name="function">The function on dual numbers.</param>
    /// <param name="point">The real evaluation point.</param>
    /// <returns>The dual number f(point + ε).</returns>
    public static DualNumber<RealNumber> Evaluate(Func<DualNumber<RealNumber>, DualNumber<RealNumber>> function, double point)
    {
        ArgumentNullException.ThrowIfNull(function);

        return function(new(point, 1.0));
    }

    /// <summary>Computes the derivative of a function at a point using ε² = 0.</summary>
    /// <param name="function">The function on dual numbers.</param>
    /// <param name="point">The real evaluation point.</param>
    /// <returns>The coefficient of ε in f(point + ε).</returns>
    public static double Derivative(Func<DualNumber<RealNumber>, DualNumber<RealNumber>> function, double point) =>
        Evaluate(function, point).Infinitesimal;
}
