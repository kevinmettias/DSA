namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The Allais paradox: the observed preference pattern no expected-utility function can satisfy.</summary>
public static class AllaisParadox
{
    /// <summary>Whether a utility function prefers the certainty of 1M over gamble B.</summary>
    /// <param name="utilityOneMillion">The utility of one million.</param>
    /// <param name="utilityFiveMillion">The utility of five million.</param>
    /// <returns>True when A is preferred to B.</returns>
    public static bool PrefersCertaintyAboveGamble(double utilityOneMillion, double utilityFiveMillion) =>
        utilityOneMillion > (0.89 * utilityOneMillion) + (0.10 * utilityFiveMillion);

    /// <summary>Whether a utility function prefers the 10% five-million gamble over the 11% one-million gamble.</summary>
    /// <param name="utilityOneMillion">The utility of one million.</param>
    /// <param name="utilityFiveMillion">The utility of five million.</param>
    /// <returns>True when D is preferred to C.</returns>
    public static bool PrefersTenPercentFiveMillion(double utilityOneMillion, double utilityFiveMillion) =>
        (0.10 * utilityFiveMillion) > (0.11 * utilityOneMillion);
}
