namespace DSAExperimentation.Domain.Mathematics.ProofTheory;

/// <summary>A sequent Γ ⊢ A with a finite set of antecedent formulas and one consequent.</summary>
public interface ISequent
{
    /// <summary>The antecedent formulas, sorted and distinct.</summary>
    IReadOnlyList<string> Antecedents { get; }

    /// <summary>The consequent formula.</summary>
    string Consequent { get; }
}

/// <summary>A finite proof tree node: a rule name, conclusion and premise proofs.</summary>
public interface IProof
{
    /// <summary>The rule applied at the root.</summary>
    string Rule { get; }

    /// <summary>The conclusion sequent.</summary>
    ISequent Conclusion { get; }

    /// <summary>The premise proof trees.</summary>
    IReadOnlyList<IProof> Premises { get; }
}

/// <summary>A proof system deciding whether a rule application is valid.</summary>
public interface IProofSystem
{
    /// <summary>Checks one rule application from premise conclusions to a conclusion.</summary>
    /// <param name="rule">The rule name.</param>
    /// <param name="premises">The premise sequents.</param>
    /// <param name="conclusion">The conclusion sequent.</param>
    /// <returns>True when the rule application is valid.</returns>
    bool IsValidRule(string rule, IReadOnlyList<ISequent> premises, ISequent conclusion);
}

/// <summary>A finite sequent with sorted distinct antecedents.</summary>
/// <param name="antecedents">The antecedent formulas.</param>
/// <param name="consequent">The consequent formula.</param>
public sealed class Sequent(IReadOnlyList<string> antecedents, string consequent) : ISequent
{
    /// <inheritdoc/>
    public IReadOnlyList<string> Antecedents { get; } = [.. antecedents.Distinct().Order(StringComparer.Ordinal)];

    /// <inheritdoc/>
    public string Consequent { get; } = consequent;

    /// <summary>Says whether two sequents have the same antecedents and consequent.</summary>
    /// <param name="other">The other sequent.</param>
    /// <returns>True when structurally equal.</returns>
    public bool SameAs(ISequent other) =>
        Consequent == other.Consequent && Antecedents.SequenceEqual(other.Antecedents);
}

/// <summary>A concrete proof tree node.</summary>
/// <param name="rule">The rule name.</param>
/// <param name="conclusion">The conclusion sequent.</param>
/// <param name="premises">The premise proofs.</param>
public sealed class ProofNode(string rule, ISequent conclusion, IReadOnlyList<IProof> premises) : IProof
{
    /// <inheritdoc/>
    public string Rule { get; } = rule;

    /// <inheritdoc/>
    public ISequent Conclusion { get; } = conclusion;

    /// <inheritdoc/>
    public IReadOnlyList<IProof> Premises { get; } = premises;
}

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

/// <summary>Documented proof-theory connections.</summary>
public static class ProofTheoryTheorems
{
    /// <summary>Curry-Howard identifies proofs with programs.</summary>
    public const string CurryHoward = "Proofs correspond to programs and formulas to types.";

    /// <summary>Ordinal analysis is documented over the U26 computability layer.</summary>
    public const string OrdinalAnalysis = "Gentzen-style ordinal analysis measures the strength of a theory.";
}
