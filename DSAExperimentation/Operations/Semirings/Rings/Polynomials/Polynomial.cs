using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Operations.Semirings.Rings.Polynomials;

// A polynomial value over a field witness: coefficients in ascending degree order, with trailing
// zero coefficients trimmed so Degree is the true degree and value equality compares the normalized
// sequences. Addition, multiplication and evaluation use only the field witness's operations.
/// <summary>A normalized univariate polynomial over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public readonly struct Polynomial<TField> : IUnivariatePolynomial<TField>, IEquatable<Polynomial<TField>>
    where TField : struct, IField<long>
{
    private readonly long[] _coefficients;

    private Polynomial(long[] coefficients) => _coefficients = coefficients;

    /// <summary>The zero polynomial.</summary>
    public static Polynomial<TField> Zero => new([]);

    /// <summary>The constant polynomial one.</summary>
    public static Polynomial<TField> One => new([TField.One]);

    /// <inheritdoc/>
    public int Degree => _coefficients.Length - 1;

    /// <summary>Builds a polynomial from coefficients in ascending degree order.</summary>
    /// <param name="coefficients">The coefficients, constant term first.</param>
    /// <returns>The normalized polynomial.</returns>
    public static Polynomial<TField> FromCoefficients(params long[] coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);

        // Adding the field's zero turns any integer into the residue that the field's own operations return.
        var residues = Array.ConvertAll(coefficients, coefficient => TField.Combine(coefficient, TField.Identity));
        var length = residues.Length;

        while (length > 0 && residues[length - 1] == TField.Identity)
        {
            length--;
        }

        return new Polynomial<TField>(residues[..length]);
    }

    /// <inheritdoc/>
    public long CoefficientAt(int degree) =>
        degree >= 0 && degree < _coefficients.Length ? _coefficients[degree] : TField.Identity;

    /// <inheritdoc/>
    public long Evaluate(long value)
    {
        var result = TField.Identity;

        for (var degree = _coefficients.Length - 1; degree >= 0; degree--)
        {
            result = TField.Combine(TField.Multiply(result, value), _coefficients[degree]);
        }

        return result;
    }

    /// <inheritdoc/>
    public IUnivariatePolynomial<TField> Add(IUnivariatePolynomial<TField> other) => Add(this, Read(other));

    /// <inheritdoc/>
    public IUnivariatePolynomial<TField> Multiply(IUnivariatePolynomial<TField> other) => Multiply(this, Read(other));

    /// <summary>Adds two polynomials.</summary>
    /// <param name="left">One polynomial.</param>
    /// <param name="right">The other polynomial.</param>
    /// <returns>The sum.</returns>
    public static Polynomial<TField> Add(Polynomial<TField> left, Polynomial<TField> right)
    {
        var length = Math.Max(left._coefficients.Length, right._coefficients.Length);
        var result = new long[length];

        for (var degree = 0; degree < length; degree++)
        {
            result[degree] = TField.Combine(left.CoefficientAt(degree), right.CoefficientAt(degree));
        }

        return FromCoefficients(result);
    }

    /// <summary>Multiplies two polynomials.</summary>
    /// <param name="left">One polynomial.</param>
    /// <param name="right">The other polynomial.</param>
    /// <returns>The product.</returns>
    public static Polynomial<TField> Multiply(Polynomial<TField> left, Polynomial<TField> right)
    {
        if (left.Degree < 0 || right.Degree < 0)
        {
            return Zero;
        }

        var product = new long[left._coefficients.Length + right._coefficients.Length - 1];

        for (var first = 0; first < left._coefficients.Length; first++)
        {
            for (var second = 0; second < right._coefficients.Length; second++)
            {
                var term = TField.Multiply(left._coefficients[first], right._coefficients[second]);
                product[first + second] = TField.Combine(product[first + second], term);
            }
        }

        return FromCoefficients(product);
    }

    /// <summary>Negates a polynomial coefficientwise.</summary>
    /// <param name="value">The polynomial.</param>
    /// <returns>The additive inverse.</returns>
    public static Polynomial<TField> Negate(Polynomial<TField> value)
    {
        var result = new long[value._coefficients.Length];

        for (var degree = 0; degree < result.Length; degree++)
        {
            result[degree] = TField.Invert(value._coefficients[degree]);
        }

        return FromCoefficients(result);
    }

    /// <inheritdoc/>
    public bool Equals(Polynomial<TField> other) =>
        _coefficients.AsSpan().SequenceEqual(other._coefficients);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Polynomial<TField> other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var coefficient in _coefficients)
        {
            hash.Add(coefficient);
        }

        return hash.ToHashCode();
    }

    // The other polynomial may keep its terms in any way. The contract says how to ask for them.
    private static Polynomial<TField> Read(IUnivariatePolynomial<TField> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        return FromCoefficients([.. Enumerable.Range(0, other.Degree + 1).Select(other.CoefficientAt)]);
    }
}
