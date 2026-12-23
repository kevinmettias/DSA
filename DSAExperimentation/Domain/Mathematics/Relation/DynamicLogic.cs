namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Dynamic logic over a finite program transition relation.</summary>
public static class DynamicLogic
{
    /// <summary>[program]φ: φ holds after every transition.</summary>
    /// <param name="transitions">The transition relation.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when every successor satisfies φ.</returns>
    public static bool Box(bool[][] transitions, IReadOnlyList<bool> valuation, int world) =>
        EpistemicLogic.Knows(transitions, valuation, world);

    /// <summary>&lt;program&gt;φ: some transition leads to φ.</summary>
    /// <param name="transitions">The transition relation.</param>
    /// <param name="valuation">The proposition valuation.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when some successor satisfies φ.</returns>
    public static bool Diamond(bool[][] transitions, IReadOnlyList<bool> valuation, int world)
    {
        ArgumentNullException.ThrowIfNull(transitions);
        ArgumentNullException.ThrowIfNull(valuation);
        if (transitions.Length != valuation.Count || world < 0 || world >= valuation.Count)
        {
            throw new ArgumentException("Model dimensions are inconsistent.");
        }

        for (var next = 0; next < valuation.Count; next++)
        {
            if (transitions[world][next] && valuation[next])
            {
                return true;
            }
        }

        return false;
    }
}
