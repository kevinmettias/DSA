using System.Numerics;

using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;

/// <summary>A polynomial in one variable and its inverse, with whole coefficients.</summary>
public sealed class LaurentPolynomial : ICommutativeRing<LaurentPolynomial>, IEquatable<LaurentPolynomial>
{
    private readonly SortedDictionary<int, BigInteger> _coefficients = [];

    /// <summary>Initializes a new instance of the <see cref="LaurentPolynomial"/> class.</summary>
    /// <param name="terms">The terms, in any order. Terms with the same exponent are added.</param>
    public LaurentPolynomial(params IEnumerable<(BigInteger Coefficient, int Exponent)> terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        foreach (var (coefficient, exponent) in terms)
        {
            var sum = _coefficients.GetValueOrDefault(exponent) + coefficient;
            if (sum.IsZero)
            {
                _coefficients.Remove(exponent);
            }
            else
            {
                _coefficients[exponent] = sum;
            }
        }
    }

    /// <summary>The polynomial 0.</summary>
    public static LaurentPolynomial Identity { get; } = new();

    /// <summary>The polynomial 1.</summary>
    public static LaurentPolynomial One { get; } = new((BigInteger.One, 0));

    /// <summary>The terms whose coefficient is not 0, by rising exponent.</summary>
    public IEnumerable<(BigInteger Coefficient, int Exponent)> Terms => _coefficients.Select(term => (term.Value, term.Key));

    /// <inheritdoc/>
    public static LaurentPolynomial Combine(LaurentPolynomial left, LaurentPolynomial right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return new LaurentPolynomial(left.Terms.Concat(right.Terms));
    }

    /// <inheritdoc/>
    public static LaurentPolynomial Invert(LaurentPolynomial value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new LaurentPolynomial(value.Terms.Select(term => (-term.Coefficient, term.Exponent)));
    }

    /// <inheritdoc/>
    public static LaurentPolynomial Multiply(LaurentPolynomial left, LaurentPolynomial right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return new LaurentPolynomial(left.Terms.SelectMany(first => right.Terms.Select(second =>
            (first.Coefficient * second.Coefficient, first.Exponent + second.Exponent))));
    }

    /// <summary>Puts the inverse of the variable in its place.</summary>
    /// <returns>The polynomial with every exponent negated.</returns>
    public LaurentPolynomial Reflected() => new(Terms.Select(term => (term.Coefficient, -term.Exponent)));

    /// <inheritdoc/>
    public bool Equals(LaurentPolynomial? other) => other is not null && _coefficients.SequenceEqual(other._coefficients);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as LaurentPolynomial);

    /// <inheritdoc/>
    public override int GetHashCode() => Terms.Aggregate(0, (hash, term) => HashCode.Combine(hash, term));

    /// <inheritdoc/>
    public override string ToString() => string.Join(" + ", Terms.Select(term => $"{term.Coefficient}·x^{term.Exponent}"));
}
