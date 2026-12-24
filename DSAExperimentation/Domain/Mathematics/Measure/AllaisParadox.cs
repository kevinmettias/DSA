namespace DSAExperimentation.Domain.Mathematics.Measure;

// First choice: one million for certain, or five million with chance 10%, one million with 89% and nothing with 1%.
// Second choice: one million with chance 11%, or five million with 10%, and nothing otherwise. Most people take the
// certainty and then the five millions. Taking the 89% that both sides share off each choice leaves the same comparison
// twice, 11 u(1M) against 10 u(5M) + u(0), so whatever the utilities are, no one who maximizes expected utility does both.
/// <summary>The Allais paradox: the observed preference pattern no expected-utility function can satisfy.</summary>
public static class AllaisParadox
{
    /// <summary>Whether a utility function prefers the certainty of 1M over the gamble with 1% of nothing.</summary>
    /// <param name="utilityOneMillion">The utility of one million.</param>
    /// <param name="utilityFiveMillion">The utility of five million.</param>
    /// <param name="utilityOfNothing">The utility of nothing.</param>
    /// <returns>True when the certainty is preferred.</returns>
    public static bool PrefersCertaintyAboveGamble(
        double utilityOneMillion, double utilityFiveMillion, double utilityOfNothing = 0.0) =>
        11 * utilityOneMillion > (10 * utilityFiveMillion) + utilityOfNothing;

    /// <summary>Whether a utility function prefers the 10% five-million gamble over the 11% one-million gamble.</summary>
    /// <param name="utilityOneMillion">The utility of one million.</param>
    /// <param name="utilityFiveMillion">The utility of five million.</param>
    /// <param name="utilityOfNothing">The utility of nothing.</param>
    /// <returns>True when the gamble on five million is preferred.</returns>
    public static bool PrefersTenPercentFiveMillion(
        double utilityOneMillion, double utilityFiveMillion, double utilityOfNothing = 0.0) =>
        (10 * utilityFiveMillion) + utilityOfNothing > 11 * utilityOneMillion;
}
