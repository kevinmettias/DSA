using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;

// A sum of monomials with rational coefficients. A monomial is written as the list of its variables, each as often as it
// occurs and in order, so x₀²x₂ is "0 0 2" and the constant monomial is empty. No number of variables has to be fixed in
// advance, and the polynomials in however many variables are one ring.
/// <summary>A polynomial in any number of variables with rational coefficients.</summary>
public sealed class RationalPolynomial : ICommutativeRing<RationalPolynomial>, IEquatable<RationalPolynomial>
{
    private readonly SortedDictionary<string, Rational> _terms = new(StringComparer.Ordinal);

    private RationalPolynomial(IEnumerable<KeyValuePair<string, Rational>> terms)
    {
        foreach (var (monomial, coefficient) in terms)
        {
            var sum = _terms.GetValueOrDefault(monomial) + coefficient;
            if (sum.Sign == 0)
            {
                _terms.Remove(monomial);
            }
            else
            {
                _terms[monomial] = sum;
            }
        }
    }

    /// <summary>The polynomial 0.</summary>
    public static RationalPolynomial Identity { get; } = Constant(0);

    /// <summary>The polynomial 1.</summary>
    public static RationalPolynomial One { get; } = Constant(1);

    /// <summary>The value of a polynomial without variables, or null when a variable occurs.</summary>
    public Rational? ConstantValue =>
        _terms.Keys.All(monomial => monomial.Length == 0) ? _terms.GetValueOrDefault(string.Empty) : null;

    /// <summary>A polynomial without variables.</summary>
    /// <param name="value">Its value.</param>
    /// <returns>The constant polynomial.</returns>
    public static RationalPolynomial Constant(Rational value) => new([KeyValuePair.Create(string.Empty, value)]);

    /// <summary>A variable.</summary>
    /// <param name="index">Its number, from 0.</param>
    /// <returns>The polynomial that is only this variable.</returns>
    public static RationalPolynomial Variable(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(index, char.MaxValue);
        return new RationalPolynomial([KeyValuePair.Create(((char)index).ToString(), Rational.One)]);
    }

    /// <inheritdoc/>
    public static RationalPolynomial Combine(RationalPolynomial left, RationalPolynomial right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return new RationalPolynomial(left._terms.Concat(right._terms));
    }

    /// <inheritdoc/>
    public static RationalPolynomial Invert(RationalPolynomial value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new RationalPolynomial(value._terms.Select(term => KeyValuePair.Create(term.Key, -term.Value)));
    }

    /// <inheritdoc/>
    public static RationalPolynomial Multiply(RationalPolynomial left, RationalPolynomial right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return new RationalPolynomial(left._terms.SelectMany(first => right._terms.Select(second =>
            KeyValuePair.Create(string.Concat((first.Key + second.Key).Order()), first.Value * second.Value))));
    }

    /// <summary>The value at a point.</summary>
    /// <param name="point">The value of each variable.</param>
    /// <returns>The value of the polynomial.</returns>
    public Rational Evaluate(IReadOnlyList<Rational> point)
    {
        ArgumentNullException.ThrowIfNull(point);
        return _terms.Aggregate(Rational.Identity, (sum, term) =>
            sum + term.Key.Aggregate(term.Value, (product, variable) => product * point[variable]));
    }

    /// <inheritdoc/>
    public bool Equals(RationalPolynomial? other) => other is not null && _terms.SequenceEqual(other._terms);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as RationalPolynomial);

    /// <inheritdoc/>
    public override int GetHashCode() =>
        _terms.Aggregate(0, (hash, term) => HashCode.Combine(hash, term.Key, term.Value));
}
