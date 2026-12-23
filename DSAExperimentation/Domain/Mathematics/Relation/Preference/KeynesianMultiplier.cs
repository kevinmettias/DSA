namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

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
