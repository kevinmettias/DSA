namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>One Cantor-normal-form term ω^exponent * coefficient.</summary>
/// <param name="Exponent">The exponent ordinal.</param>
/// <param name="Coefficient">The positive finite coefficient.</param>
public sealed record OrdinalTerm(OrdinalCnF Exponent, int Coefficient);

/// <summary>
/// Ordinals below epsilon-zero in Cantor normal form, extending the omega-squared Ordinal with
/// recursive exponents, decidable comparison, addition, multiplication and fundamental sequences.
/// </summary>
public sealed class OrdinalCnF : IComparable<OrdinalCnF>
{
    private readonly OrdinalTerm[] _terms;

    private OrdinalCnF(OrdinalTerm[] terms) => _terms = terms;

    /// <summary>The zero ordinal.</summary>
    public static OrdinalCnF Zero { get; } = new([]);

    /// <summary>The ordinal omega.</summary>
    public static OrdinalCnF Omega { get; } = OmegaPower(Finite(1));

    /// <summary>The nonzero terms in strictly descending exponent order.</summary>
    public IReadOnlyList<OrdinalTerm> Terms => _terms;

    /// <summary>Whether this is the zero ordinal.</summary>
    public bool IsZero => _terms.Length == 0;

    /// <summary>Whether this is a limit ordinal (nonzero with positive trailing exponent).</summary>
    public bool IsLimit => _terms.Length > 0 && !_terms[^1].Exponent.IsZero;

    /// <summary>The finite ordinal n = ω^0 * n.</summary>
    /// <param name="value">A nonnegative natural number.</param>
    /// <returns>The finite ordinal.</returns>
    public static OrdinalCnF Finite(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        return value == 0 ? Zero : new([new(Zero, value)]);
    }

    /// <summary>The power ω^exponent.</summary>
    /// <param name="exponent">The exponent ordinal.</param>
    /// <returns>ω^exponent.</returns>
    public static OrdinalCnF OmegaPower(OrdinalCnF exponent)
    {
        ArgumentNullException.ThrowIfNull(exponent);
        return exponent.IsZero ? Finite(1) : new([new(exponent, 1)]);
    }

    /// <summary>The ordinal sum left + right.</summary>
    /// <param name="left">The left summand.</param>
    /// <param name="right">The right summand.</param>
    /// <returns>The ordinal sum.</returns>
    public static OrdinalCnF Add(OrdinalCnF left, OrdinalCnF right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (right.IsZero)
        {
            return left;
        }

        if (left.IsZero)
        {
            return right;
        }

        var leadingExponent = right._terms[0].Exponent;
        var result = new List<OrdinalTerm>();
        var leftIndex = 0;

        while (leftIndex < left._terms.Length
            && left._terms[leftIndex].Exponent.CompareTo(leadingExponent) > 0)
        {
            result.Add(left._terms[leftIndex]);
            leftIndex++;
        }

        var coefficient = right._terms[0].Coefficient;

        if (leftIndex < left._terms.Length
            && left._terms[leftIndex].Exponent.CompareTo(leadingExponent) == 0)
        {
            coefficient = checked(coefficient + left._terms[leftIndex].Coefficient);
        }

        result.Add(new OrdinalTerm(leadingExponent, coefficient));

        for (var index = 1; index < right._terms.Length; index++)
        {
            result.Add(right._terms[index]);
        }

        return new OrdinalCnF([.. result]);
    }

    /// <summary>The ordinal product left * right.</summary>
    /// <param name="left">The left factor.</param>
    /// <param name="right">The right factor.</param>
    /// <returns>The ordinal product.</returns>
    public static OrdinalCnF Multiply(OrdinalCnF left, OrdinalCnF right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.IsZero || right.IsZero)
        {
            return Zero;
        }

        var result = Zero;

        foreach (var term in right._terms)
        {
            var power = MultiplyByOmegaPower(left, term.Exponent);

            for (var repeat = 0; repeat < term.Coefficient; repeat++)
            {
                result = Add(result, power);
            }
        }

        return result;
    }

    /// <summary>The successor ordinal this + 1.</summary>
    /// <returns>The successor.</returns>
    public OrdinalCnF Successor() => Add(this, Finite(1));

    /// <summary>Computes the nth fundamental-sequence approximant of a limit ordinal &lt; ε0.</summary>
    /// <param name="index">The nonnegative approximant index.</param>
    /// <returns>λ[n] with λ[0] &lt; λ[1] &lt; ... &lt; λ.</returns>
    public OrdinalCnF FundamentalSequence(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        if (!IsLimit)
        {
            throw new InvalidOperationException("Only limit ordinals have fundamental sequences.");
        }

        var last = _terms[^1];
        var prefix = _terms[..^1];

        if (!last.Exponent.IsLimit)
        {
            var predecessor = last.Exponent.Predecessor();
            var terms = new List<OrdinalTerm>(prefix);

            if (last.Coefficient > 1)
            {
                terms.Add(new OrdinalTerm(last.Exponent, last.Coefficient - 1));
            }

            terms.Add(new OrdinalTerm(predecessor, index + 1));
            return new OrdinalCnF([.. terms]);
        }

        var limitTerms = new List<OrdinalTerm>(prefix);

        if (last.Coefficient > 1)
        {
            limitTerms.Add(new OrdinalTerm(last.Exponent, last.Coefficient - 1));
        }

        limitTerms.Add(new OrdinalTerm(last.Exponent.FundamentalSequence(index), 1));
        return new OrdinalCnF([.. limitTerms]);
    }

    /// <inheritdoc/>
    public int CompareTo(OrdinalCnF? other)
    {
        if (other is null)
        {
            return 1;
        }

        var shared = Math.Min(_terms.Length, other._terms.Length);

        for (var index = 0; index < shared; index++)
        {
            var exponentOrder = _terms[index].Exponent.CompareTo(other._terms[index].Exponent);

            if (exponentOrder != 0)
            {
                return exponentOrder;
            }

            var coefficientOrder = _terms[index].Coefficient.CompareTo(other._terms[index].Coefficient);

            if (coefficientOrder != 0)
            {
                return coefficientOrder;
            }
        }

        return _terms.Length.CompareTo(other._terms.Length);
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        if (IsZero)
        {
            return "0";
        }

        return string.Join(" + ", _terms.Select(term =>
            term.Exponent.IsZero
                ? term.Coefficient.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : $"ω^{term.Exponent}*{term.Coefficient}"));
    }

    private OrdinalCnF Predecessor()
    {
        if (_terms.Length == 0 || !_terms[^1].Exponent.IsZero)
        {
            throw new InvalidOperationException("The ordinal has no predecessor.");
        }

        var last = _terms[^1];

        if (last.Coefficient > 1)
        {
            var terms = _terms.ToArray();
            terms[^1] = new OrdinalTerm(Zero, last.Coefficient - 1);
            return new OrdinalCnF(terms);
        }

        return new OrdinalCnF(_terms[..^1]);
    }

    private static OrdinalCnF MultiplyByOmegaPower(OrdinalCnF left, OrdinalCnF exponent)
    {
        if (exponent.IsZero)
        {
            return left;
        }

        var leadingExponent = left._terms[0].Exponent;
        return new OrdinalCnF([new OrdinalTerm(Add(leadingExponent, exponent), 1)]);
    }
}

/// <summary>The finite Veblen hierarchy's zeroth function and documented Gamma_0 boundary.</summary>
public static class VeblenHierarchy
{
    /// <summary>φ_0(β) = ω^β.</summary>
    /// <param name="argument">The ordinal argument.</param>
    /// <returns>ω^argument.</returns>
    public static OrdinalCnF PhiZero(OrdinalCnF argument) => OrdinalCnF.OmegaPower(argument);

    /// <summary>Γ_0 is the least fixed point of α ↦ φ_α(0), beyond this finite CNF engine.</summary>
    public const string GammaZero = "Γ0 is the least fixed point of α ↦ φ_α(0).";
}
