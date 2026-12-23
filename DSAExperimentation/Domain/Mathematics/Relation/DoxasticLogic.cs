namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Finite doxastic Kripke semantics: belief over an accessibility relation.</summary>
public static class DoxasticLogic
{
    /// <summary>Believes φ in a finite doxastic model.</summary>
    /// <param name="accessibility">The doxastic accessibility matrix.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when φ holds in every doxastically accessible world.</returns>
    public static bool Believes(bool[][] accessibility, IReadOnlyList<bool> valuation, int world) =>
        EpistemicLogic.Knows(accessibility, valuation, world);
}
