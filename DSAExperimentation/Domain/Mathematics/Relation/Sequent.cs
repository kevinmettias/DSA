namespace DSAExperimentation.Domain.Mathematics.Relation;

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
