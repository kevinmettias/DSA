namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>Decidable proof-tree checking and toy cut elimination.</summary>
public static class ProofChecker
{
    /// <summary>Checks every rule application in a finite proof tree.</summary>
    /// <param name="system">The proof system.</param>
    /// <param name="proof">The proof tree.</param>
    /// <returns>True when every node is valid.</returns>
    public static bool Check(IProofSystem system, IProof proof)
    {
        ArgumentNullException.ThrowIfNull(system);
        ArgumentNullException.ThrowIfNull(proof);

        foreach (var premise in proof.Premises)
        {
            if (!Check(system, premise))
            {
                return false;
            }
        }

        var premiseConclusions = proof.Premises.Select(premise => premise.Conclusion).ToList();
        return system.IsValidRule(proof.Rule, premiseConclusions, proof.Conclusion)
            && (proof.Rule != "identity" || proof.Conclusion is Sequent);
    }

    /// <summary>Removes every cut node, producing a cut-free proof of the same sequent.</summary>
    /// <param name="proof">The proof tree.</param>
    /// <returns>A cut-free proof of the same conclusion.</returns>
    public static IProof EliminateCuts(IProof proof)
    {
        ArgumentNullException.ThrowIfNull(proof);
        var premises = proof.Premises.Select(EliminateCuts).ToList();

        if (proof.Rule != "cut")
        {
            return new ProofNode(proof.Rule, proof.Conclusion, premises);
        }

        var conclusion = proof.Conclusion;
        var consequent = conclusion.Consequent;

        if (!conclusion.Antecedents.Contains(consequent))
        {
            throw new InvalidOperationException("The cut conclusion has no cut-free derivation in this fragment.");
        }

        IProof current = new ProofNode(
            "identity",
            new Sequent([consequent], consequent),
            []);

        foreach (var antecedent in conclusion.Antecedents)
        {
            if (antecedent == consequent)
            {
                continue;
            }

            current = new ProofNode(
                "weakening",
                new Sequent([.. current.Conclusion.Antecedents, antecedent], consequent),
                [current]);
        }

        return current;
    }

    /// <summary>Says whether a proof tree contains any cut rule.</summary>
    /// <param name="proof">The proof tree.</param>
    /// <returns>True when a cut occurs anywhere.</returns>
    public static bool ContainsCut(IProof proof)
    {
        ArgumentNullException.ThrowIfNull(proof);
        return proof.Rule == "cut" || proof.Premises.Any(ContainsCut);
    }
}
