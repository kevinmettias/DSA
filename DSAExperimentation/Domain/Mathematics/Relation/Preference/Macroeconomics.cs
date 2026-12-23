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

/// <summary>The Keynesian multiplier and documented macro facts.</summary>
public static class KeynesianMultiplier
{
    /// <summary>The equilibrium output Y = (I + G)/(1 − c) with C = cY.</summary>
    /// <param name="autonomousSpending">Autonomous spending I + G.</param>
    /// <param name="marginalPropensity">The marginal propensity to consume c in [0, 1).</param>
    /// <returns>The equilibrium output.</returns>
    public static double Output(double autonomousSpending, double marginalPropensity)
    {
        if (marginalPropensity < 0.0 || marginalPropensity >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(marginalPropensity));
        }

        return autonomousSpending / (1.0 - marginalPropensity);
    }

    /// <summary>The multiplier 1/(1 − c).</summary>
    /// <param name="marginalPropensity">The marginal propensity to consume.</param>
    /// <returns>The spending multiplier.</returns>
    public static double Multiplier(double marginalPropensity) =>
        1.0 / (1.0 - marginalPropensity);
}

/// <summary>A two-period overlapping-generations saving decision with log utility.</summary>
public static class OverlappingGenerations
{
    /// <summary>The log-utility optimal saving fraction β / (1 + β).</summary>
    /// <param name="discountFactor">The old-age discount factor β in (0, 1].</param>
    /// <returns>The fraction of the young wage saved.</returns>
    public static double SavingRate(double discountFactor)
    {
        if (discountFactor <= 0.0 || discountFactor > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(discountFactor));
        }

        return discountFactor / (1.0 + discountFactor);
    }

    /// <summary>The optimal saving out of a young wage.</summary>
    /// <param name="wage">The young-period wage.</param>
    /// <param name="discountFactor">The old-age discount factor β.</param>
    /// <returns>The saved amount.</returns>
    public static double Saving(double wage, double discountFactor) =>
        wage * SavingRate(discountFactor);
}

/// <summary>Documented macroeconomics facts.</summary>
public static class MacroeconomicTheorems
{
    /// <summary>Overlapping generations: two-period lives over the sequence of generations.</summary>
    public const string OverlappingGenerations = "An infinite sequence of two-period generations.";

    /// <summary>Macro dynamic programming is the Bellman least fixed point.</summary>
    public const string BellmanFixedPoint = "The intertemporal value function is a least fixed point of the Bellman operator.";
}
