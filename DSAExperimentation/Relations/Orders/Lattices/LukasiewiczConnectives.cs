using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Relations.Orders.Lattices;

/// <summary>The Lukasiewicz conjunction, disjunction and negation of truth degrees between 0 and 1.</summary>
public static class LukasiewiczConnectives
{
    /// <summary>Lukasiewicz t-norm max(0, a + b − 1).</summary>
    /// <param name="left">The left truth degree.</param>
    /// <param name="right">The right truth degree.</param>
    /// <returns>The conjunction degree.</returns>
    public static UnitInterval TNorm(UnitInterval left, UnitInterval right) => new(Math.Max(0, (left + right) - 1));

    /// <summary>Lukasiewicz t-conorm min(1, a + b).</summary>
    /// <param name="left">The left truth degree.</param>
    /// <param name="right">The right truth degree.</param>
    /// <returns>The disjunction degree.</returns>
    public static UnitInterval TCoNorm(UnitInterval left, UnitInterval right) => new(Math.Min(1, left + right));

    /// <summary>Lukasiewicz negation 1 − a.</summary>
    /// <param name="value">The truth degree.</param>
    /// <returns>The negated degree.</returns>
    public static UnitInterval Negation(UnitInterval value) => value.Complement;
}
