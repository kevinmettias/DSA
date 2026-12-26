using DSAExperimentation.Relations.Orders;

namespace DSAExperimentation.Operations.Semirings.Rings.Polynomials;

// Dividing by polynomials in several variables needs to know which term of each comes first, and the division only ends when
// that order fits the products: 1 is the least monomial, and multiplying two monomials by the same third one leaves their
// order as it was. No sequence of ever smaller monomials then goes on for ever.
/// <summary>A total order of the monomials that begins with 1 and that products keep.</summary>
public interface IMonomialOrder : ITotalOrder<Monomial>;

// Any power of a variable comes after everything written in later variables alone, which is what makes a Gröbner basis in
// this order remove variables one after another.
/// <summary>The monomial with the higher power of the first variable in which they differ comes later.</summary>
public readonly struct LexicographicMonomials : IMonomialOrder
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(Monomial left, Monomial right) =>
        Enumerable.Range(0, Math.Max(left.Exponents.Count, right.Exponents.Count))
            .Select(variable => left[variable].CompareTo(right[variable]))
            .FirstOrDefault(difference => difference != 0) <= 0;
}

/// <summary>The monomial of higher degree comes later, and among those of one degree the lexicographically later one.</summary>
public readonly struct GradedLexicographicMonomials : IMonomialOrder
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(Monomial left, Monomial right) =>
        left.Degree == right.Degree ? LexicographicMonomials.LessThanOrEqual(left, right) : left.Degree < right.Degree;
}
