using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

/// <summary>The claim that when all formulas on the left hold, some formula on the right does.</summary>
/// <param name="antecedents">The formulas on the left. Neither their order nor how often one comes matters.</param>
/// <param name="succedents">The formulas on the right.</param>
public sealed class Sequent(IEnumerable<BooleanFormula> antecedents, IEnumerable<BooleanFormula> succedents) : IEquatable<Sequent>
{
    /// <summary>The formulas on the left.</summary>
    public ImmutableHashSet<BooleanFormula> Antecedents { get; } = [.. antecedents];

    /// <summary>The formulas on the right.</summary>
    public ImmutableHashSet<BooleanFormula> Succedents { get; } = [.. succedents];

    /// <summary>The sequent with more formulas.</summary>
    /// <param name="left">What comes to the left.</param>
    /// <param name="right">What comes to the right.</param>
    /// <returns>A sequent that claims less, or the same.</returns>
    public Sequent With(IEnumerable<BooleanFormula> left, IEnumerable<BooleanFormula> right) =>
        new(Antecedents.Union(left), Succedents.Union(right));

    /// <summary>Whether another sequent has all formulas of this one, each on the same side, and so follows from it.</summary>
    /// <param name="other">The other sequent.</param>
    /// <returns>True when the other claims no more than this.</returns>
    public bool IsWithin(Sequent other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Antecedents.IsSubsetOf(other.Antecedents) && Succedents.IsSubsetOf(other.Succedents);
    }

    /// <inheritdoc/>
    public bool Equals(Sequent? other) => other is not null && Antecedents.SetEquals(other.Antecedents) && Succedents.SetEquals(other.Succedents);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as Sequent);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(
        Antecedents.Aggregate(0, (code, formula) => code ^ formula.GetHashCode()),
        Succedents.Aggregate(0, (code, formula) => code ^ formula.GetHashCode()));

    /// <inheritdoc/>
    public override string ToString() => $"{string.Join(", ", Antecedents)} ⊢ {string.Join(", ", Succedents)}";
}
