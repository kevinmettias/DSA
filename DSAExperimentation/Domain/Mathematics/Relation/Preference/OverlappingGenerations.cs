namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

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
