namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>The toy implication-identity proof system: identity, weakening and cut.</summary>
public sealed class ImplicationProofSystem : IProofSystem
{
    /// <inheritdoc/>
    public bool IsValidRule(string rule, IReadOnlyList<ISequent> premises, ISequent conclusion)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(premises);
        ArgumentNullException.ThrowIfNull(conclusion);

        return rule switch
        {
            "identity" => premises.Count == 0
                && conclusion.Antecedents.Count == 1
                && conclusion.Antecedents[0] == conclusion.Consequent,
            "weakening" => premises.Count == 1
                && premises[0].Consequent == conclusion.Consequent
                && premises[0].Antecedents.All(conclusion.Antecedents.Contains),
            "cut" => IsValidCut(premises, conclusion),
            _ => false,
        };
    }

    private static bool IsValidCut(IReadOnlyList<ISequent> premises, ISequent conclusion)
    {
        if (premises.Count != 2)
        {
            return false;
        }

        var left = premises[0];
        var right = premises[1];

        if (!right.Antecedents.Contains(left.Consequent) || right.Consequent != conclusion.Consequent)
        {
            return false;
        }

        var rightRemainder = right.Antecedents.ToList();
        rightRemainder.Remove(left.Consequent);
        var expected = left.Antecedents.Concat(rightRemainder).Distinct().Order(StringComparer.Ordinal);
        return conclusion.Antecedents.SequenceEqual(expected);
    }
}
