namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>Decides whether a tree of rule applications is a proof.</summary>
public static class ProofChecker
{
    /// <summary>Checks every rule application in a proof.</summary>
    /// <param name="proof">The tree.</param>
    /// <returns>True when it proves its conclusion.</returns>
    public static bool Check(SequentProof proof)
    {
        ArgumentNullException.ThrowIfNull(proof);
        var conclusion = proof.Conclusion;
        var hasFormula = proof.Rule switch
        {
            SequentRule.Cut => true,
            SequentRule.Identity => conclusion.Antecedents.Contains(proof.Formula) && conclusion.Succedents.Contains(proof.Formula),
            _ when SequentRules.RuleFor(proof.Formula, true) == proof.Rule => conclusion.Antecedents.Contains(proof.Formula),
            _ => conclusion.Succedents.Contains(proof.Formula),
        };

        return hasFormula
            && SequentRules.Additions(proof.Rule, proof.Formula) is { } additions
            && additions.Length == proof.Premises.Count
            && additions.Zip(proof.Premises).All(pair => pair.Second.Conclusion.IsWithin(conclusion.With(pair.First.Left, pair.First.Right)))
            && proof.Premises.All(Check);
    }

    /// <summary>Says whether a proof uses the cut rule anywhere.</summary>
    /// <param name="proof">The proof.</param>
    /// <returns>True when there is a cut in it.</returns>
    public static bool ContainsCut(SequentProof proof)
    {
        ArgumentNullException.ThrowIfNull(proof);
        return proof.Rule == SequentRule.Cut || proof.Premises.Any(ContainsCut);
    }
}
