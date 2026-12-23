namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Finite deontic and doxastic Kripke semantics.</summary>
public static class DeonticDoxasticLogic
{
    /// <summary>Checks that an obligation accessibility relation is serial.</summary>
    /// <param name="accessibility">The square accessibility matrix.</param>
    /// <returns>True when every world has an accessible world.</returns>
    public static bool IsSerial(bool[][] accessibility)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        return accessibility.Length > 0
            && accessibility.All(row => row.Any(value => value));
    }

    /// <summary>Obligatory φ: φ holds in every deontically accessible world.</summary>
    /// <param name="accessibility">The accessibility matrix.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when φ is obligatory at the world.</returns>
    public static bool Obligatory(bool[][] accessibility, IReadOnlyList<bool> valuation, int world) =>
        EpistemicLogic.Knows(accessibility, valuation, world);

    /// <summary>Permitted φ: φ holds in some deontically accessible world.</summary>
    /// <param name="accessibility">The accessibility matrix.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when φ is permitted at the world.</returns>
    public static bool Permitted(bool[][] accessibility, IReadOnlyList<bool> valuation, int world)
    {
        ValidateModal(accessibility, valuation, world);
        for (var other = 0; other < valuation.Count; other++)
        {
            if (accessibility[world][other] && valuation[other])
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Believes φ in a finite doxastic model.</summary>
    /// <param name="accessibility">The doxastic accessibility matrix.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when φ holds in every doxastically accessible world.</returns>
    public static bool Believes(bool[][] accessibility, IReadOnlyList<bool> valuation, int world) =>
        EpistemicLogic.Knows(accessibility, valuation, world);

    private static void ValidateModal(bool[][] accessibility, IReadOnlyList<bool> valuation, int world)
    {
        ArgumentNullException.ThrowIfNull(accessibility);
        ArgumentNullException.ThrowIfNull(valuation);
        if (accessibility.Length != valuation.Count || world < 0 || world >= valuation.Count
            || accessibility.Any(row => row.Length != valuation.Count))
        {
            throw new ArgumentException("Model dimensions are inconsistent.");
        }
    }
}
