namespace DSAExperimentation.Operations.Modules.Free;

// A coefficient of zero is never kept, so there is one way to write each sum, and two sums are equal exactly when they have
// the same terms. Which coefficient is zero only the ring knows, and so it is FreeModule that makes the sums.
/// <summary>Finitely many basis elements, each with a coefficient that is not zero.</summary>
/// <typeparam name="Basis">What the terms are multiples of.</typeparam>
/// <typeparam name="Element">The coefficients.</typeparam>
public sealed class FormalSum<Basis, Element> : IEquatable<FormalSum<Basis, Element>>
    where Basis : notnull
{
    private readonly Dictionary<Basis, Element> _terms;

    internal FormalSum(Dictionary<Basis, Element> terms) => _terms = terms;

    /// <summary>The coefficient of each basis element that has one, in no particular order.</summary>
    public IReadOnlyDictionary<Basis, Element> Terms => _terms;

    /// <summary>Compares the terms.</summary>
    /// <param name="other">The other sum.</param>
    /// <returns>Whether both give every basis element the same coefficient.</returns>
    public bool Equals(FormalSum<Basis, Element>? other) =>
        other is not null
        && _terms.Count == other._terms.Count
        && _terms.All(term => other._terms.TryGetValue(term.Key, out var coefficient)
            && EqualityComparer<Element>.Default.Equals(term.Value, coefficient));

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as FormalSum<Basis, Element>);

    // The terms have no order, so what they add to the code must not depend on one.
    /// <inheritdoc/>
    public override int GetHashCode() =>
        _terms.Aggregate(0, (code, term) => code ^ HashCode.Combine(term.Key, term.Value));

    /// <summary>The terms with a plus between them, or 0 when there are none.</summary>
    /// <returns>The terms, in no particular order.</returns>
    public override string ToString() =>
        _terms.Count == 0 ? "0" : string.Join(" + ", _terms.Select(term => $"{term.Value}·{term.Key}"));
}
