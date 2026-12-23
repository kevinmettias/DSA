namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite Shephard, Hotelling, Roy and Myerson envelope corollary witnesses.</summary>
public static class EnvelopeCorollaries
{
    /// <summary>Shephard's lemma: ∂c/∂p for c(p,u)=p·u equals Hicksian demand u.</summary>
    /// <param name="price">The price p.</param>
    /// <param name="utility">The utility level u.</param>
    /// <returns>The Hicksian demand.</returns>
    public static double ShephardHicksianDemand(double price, double utility) => utility;

    /// <summary>Hotelling's lemma: ∂π/∂p for π(p)=p²/4 equals supply p/2.</summary>
    /// <param name="price">The output price p.</param>
    /// <returns>The profit-maximizing supply.</returns>
    public static double HotellingSupply(double price) => price / 2.0;

    /// <summary>Roy's identity: −(∂v/∂p)/(∂v/∂y) for v=y/p equals y/p.</summary>
    /// <param name="price">The price p.</param>
    /// <param name="income">The income y.</param>
    /// <returns>The Marshallian demand.</returns>
    public static double RoyDemand(double price, double income) => income / price;

    /// <summary>Myerson revenue equivalence: fixed allocation expected revenue equals expected virtual value.</summary>
    /// <param name="allocationProbability">The allocation probability.</param>
    /// <param name="virtualValue">The expected virtual value.</param>
    /// <returns>The expected revenue.</returns>
    public static double MyersonExpectedRevenue(double allocationProbability, double virtualValue) =>
        allocationProbability * virtualValue;
}
