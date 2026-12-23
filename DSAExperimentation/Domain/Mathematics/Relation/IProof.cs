namespace DSAExperimentation.Domain.Mathematics.Relation;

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
