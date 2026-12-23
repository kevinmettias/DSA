namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Infinitary conjunction and the finite omega-rule witness.</summary>
public static class InfinitaryLogic
{
    /// <summary>Whether every premise in a countable conjunction is true.</summary>
    /// <param name="premises">The finitely presented premise truth values.</param>
    /// <returns>True when all premises hold.</returns>
    public static bool CountableConjunction(IEnumerable<bool> premises)
    {
        ArgumentNullException.ThrowIfNull(premises);
        return premises.All(value => value);
    }

    /// <summary>The finite omega-rule: all instances true entails the universal conclusion.</summary>
    /// <param name="instances">The finite list of instance truth values.</param>
    /// <param name="universal">The universal conclusion truth value.</param>
    /// <returns>True when the conclusion follows from the premises.</returns>
    public static bool OmegaRule(IReadOnlyList<bool> instances, bool universal)
    {
        ArgumentNullException.ThrowIfNull(instances);
        return !instances.All(value => value) || universal;
    }
}
