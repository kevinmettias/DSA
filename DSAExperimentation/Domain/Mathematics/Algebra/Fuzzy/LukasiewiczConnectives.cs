namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>The Lukasiewicz conjunction, disjunction and negation of truth degrees between 0 and 1.</summary>
public static class LukasiewiczConnectives
{
    /// <summary>Lukasiewicz t-norm max(0, a + b − 1).</summary>
    /// <param name="left">The left truth degree in [0, 1].</param>
    /// <param name="right">The right truth degree in [0, 1].</param>
    /// <returns>The conjunction degree.</returns>
    public static double TNorm(double left, double right)
    {
        Validate(left);
        Validate(right);
        return Math.Max(0, (left + right) - 1);
    }

    /// <summary>Lukasiewicz t-conorm min(1, a + b).</summary>
    /// <param name="left">The left truth degree in [0, 1].</param>
    /// <param name="right">The right truth degree in [0, 1].</param>
    /// <returns>The disjunction degree.</returns>
    public static double TCoNorm(double left, double right)
    {
        Validate(left);
        Validate(right);
        return Math.Min(1, left + right);
    }

    /// <summary>Lukasiewicz negation 1 − a.</summary>
    /// <param name="value">The truth degree in [0, 1].</param>
    /// <returns>The negated degree.</returns>
    public static double Negation(double value)
    {
        Validate(value);
        return 1 - value;
    }

    private static void Validate(double value)
    {
        if (double.IsNaN(value) || value < 0 || value > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }
    }
}
