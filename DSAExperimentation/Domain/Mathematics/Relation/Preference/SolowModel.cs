namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>The Solow growth model's capital accumulation and steady state.</summary>
public static class SolowModel
{
    /// <summary>One step of k_{t+1} = (1−δ)k_t + s·k_t^α.</summary>
    /// <param name="capital">The current capital stock.</param>
    /// <param name="savingsRate">The savings rate.</param>
    /// <param name="depreciation">The depreciation rate.</param>
    /// <param name="exponent">The Cobb-Douglas output exponent α.</param>
    /// <returns>The next capital stock.</returns>
    public static double NextCapital(double capital, double savingsRate, double depreciation, double exponent) =>
        ((1.0 - depreciation) * capital) + (savingsRate * Math.Pow(capital, exponent));

    /// <summary>The steady-state capital k* = (s/δ)^(1/(1−α)).</summary>
    /// <param name="savingsRate">The savings rate.</param>
    /// <param name="depreciation">The depreciation rate.</param>
    /// <param name="exponent">The output exponent α.</param>
    /// <returns>The steady-state capital.</returns>
    public static double SteadyState(double savingsRate, double depreciation, double exponent)
    {
        if (depreciation <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(depreciation));
        }

        if (savingsRate < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(savingsRate));
        }

        return Math.Pow(savingsRate / depreciation, 1.0 / (1.0 - exponent));
    }
}
