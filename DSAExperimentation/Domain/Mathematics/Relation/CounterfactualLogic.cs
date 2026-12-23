namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Finite selection-function counterfactual/conditional logic.</summary>
public static class CounterfactualLogic
{
    /// <summary>Evaluates A &gt; B with a closest-antecedent selection function.</summary>
    /// <param name="antecedent">The antecedent valuation at worlds.</param>
    /// <param name="consequent">The consequent valuation at worlds.</param>
    /// <param name="closestAntecedent">For each world, the selected antecedent world or -1.</param>
    /// <param name="world">The evaluation world.</param>
    /// <returns>True when the selected closest antecedent world satisfies B, or none is selected.</returns>
    public static bool Holds(
        IReadOnlyList<bool> antecedent,
        IReadOnlyList<bool> consequent,
        IReadOnlyList<int> closestAntecedent,
        int world)
    {
        ArgumentNullException.ThrowIfNull(antecedent);
        ArgumentNullException.ThrowIfNull(consequent);
        ArgumentNullException.ThrowIfNull(closestAntecedent);
        if (world < 0 || world >= antecedent.Count || antecedent.Count != consequent.Count
            || antecedent.Count != closestAntecedent.Count)
        {
            throw new ArgumentException("Counterfactual model dimensions are inconsistent.");
        }

        var selected = closestAntecedent[world];
        if (selected < 0)
        {
            return true;
        }

        if (selected >= antecedent.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(closestAntecedent));
        }

        return !antecedent[selected] || consequent[selected];
    }
}
