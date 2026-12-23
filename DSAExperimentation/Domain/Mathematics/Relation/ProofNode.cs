namespace DSAExperimentation.Domain.Mathematics.Relation;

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
