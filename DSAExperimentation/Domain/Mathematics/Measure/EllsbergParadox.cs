namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The Ellsberg paradox: ambiguity aversion cannot be represented by one probability.</summary>
public static class EllsbergParadox
{
    /// <summary>
    /// Whether one red probability in the unknown urn makes both bets on the known 50/50 urn preferred.
    /// </summary>
    /// <param name="unknownUrnRedProbability">The assumed probability of red in the unknown urn.</param>
    /// <returns>True only at 0.5, so no non-degenerate probability reproduces the ambiguity-averse choices.</returns>
    public static bool KnownUrnPreferredForBothColours(double unknownUrnRedProbability) =>
        unknownUrnRedProbability <= 0.5 && 1.0 - unknownUrnRedProbability <= 0.5;
}
