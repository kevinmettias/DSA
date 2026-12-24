namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>One term φ_level(argument) · coefficient of an ordinal's normal form.</summary>
/// <param name="Level">Which function of the Veblen hierarchy it is a value of: 0 for the powers of ω.</param>
/// <param name="Argument">Where that function is taken. It is never a fixed point of the function.</param>
/// <param name="Coefficient">The positive finite coefficient.</param>
public sealed record OrdinalTerm(OrdinalCnF Level, OrdinalCnF Argument, int Coefficient)
{
    /// <summary>The exponent of ω that gives the same value. Above level 0 that is the value itself, since ω^ε = ε there.</summary>
    public OrdinalCnF Exponent => Level.IsZero ? Argument : OrdinalCnF.Veblen(Level, Argument);
}

// Every ordinal is a sum of powers of ω that do not increase (Cantor, 1897), so an ordinal can be written down as soon as the
// exponents can. Below ε₀, the first ordinal with ω^ε = ε, the exponents are smaller and this comes to an end. To go on, the
// fixed points of φ_0(x) = ω^x are listed by a second function φ_1, so that ε₀ = φ_1(0), the fixed points of that by φ_2, and
// so on; φ_a lists the common fixed points of all earlier ones (Veblen, 1908). Every power of ω below Γ₀, the first ordinal
// with φ_Γ(0) = Γ, is φ_a(b) for just one pair in which b is no fixed point of φ_a, with a and b smaller than the value.
/// <summary>
/// The ordinals below Γ₀ in normal form, with comparison, addition, multiplication and a sequence that climbs to each limit.
/// </summary>
public sealed class OrdinalCnF : IComparable<OrdinalCnF>, IEquatable<OrdinalCnF>
{
    private readonly OrdinalTerm[] _terms;

    private OrdinalCnF(params OrdinalTerm[] terms) => _terms = terms;

    /// <summary>The ordinal 0.</summary>
    public static OrdinalCnF Zero { get; } = new();

    /// <summary>The first infinite ordinal, ω.</summary>
    public static OrdinalCnF Omega { get; } = OmegaPower(Finite(1));

    /// <summary>The terms, from the largest to the smallest, without two of the same value.</summary>
    public IReadOnlyList<OrdinalTerm> Terms => _terms;

    /// <summary>Whether this is 0.</summary>
    public bool IsZero => _terms.Length == 0;

    /// <summary>Whether this is a limit: neither 0 nor one more than another ordinal.</summary>
    public bool IsLimit => _terms.Length > 0 && !IsOne(_terms[^1]);

    /// <summary>A natural number as an ordinal.</summary>
    /// <param name="value">The number, at least 0.</param>
    /// <returns>The finite ordinal.</returns>
    public static OrdinalCnF Finite(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        return value == 0 ? Zero : new(new OrdinalTerm(Zero, Zero, value));
    }

    /// <summary>A power of ω.</summary>
    /// <param name="exponent">The exponent.</param>
    /// <returns>ω to that power, which is the exponent itself when that is one of the fixed points.</returns>
    public static OrdinalCnF OmegaPower(OrdinalCnF exponent) => Veblen(Zero, exponent);

    /// <summary>A value of the Veblen hierarchy.</summary>
    /// <param name="level">Which function: 0 for x ↦ ω^x, and otherwise the one that lists the common fixed points of all earlier ones.</param>
    /// <param name="argument">Where to take it.</param>
    /// <returns>φ_level(argument), which is the argument itself when that is a value of a later function.</returns>
    public static OrdinalCnF Veblen(OrdinalCnF level, OrdinalCnF argument)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(argument);
        return argument._terms is [{ Coefficient: 1 } only] && only.Level.CompareTo(level) > 0
            ? argument
            : new(new OrdinalTerm(level, argument, 1));
    }

    /// <summary>The sum: the first ordinal and then the second. A term is lost before a larger one.</summary>
    /// <param name="left">The first summand.</param>
    /// <param name="right">The second summand.</param>
    /// <returns>The ordinal sum.</returns>
    public static OrdinalCnF Add(OrdinalCnF left, OrdinalCnF right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (right.IsZero)
        {
            return left;
        }

        var leading = right._terms[0];
        var kept = left._terms.TakeWhile(term => CompareValues(term, leading) > 0).ToArray();
        var merged = kept.Length < left._terms.Length && CompareValues(left._terms[kept.Length], leading) == 0
            ? leading with { Coefficient = checked(left._terms[kept.Length].Coefficient + leading.Coefficient) }
            : leading;
        return new([.. kept, merged, .. right._terms[1..]]);
    }

    /// <summary>The product: as many copies of the first ordinal in a row as the second counts.</summary>
    /// <param name="left">The ordinal that is repeated.</param>
    /// <param name="right">How often.</param>
    /// <returns>The ordinal product.</returns>
    public static OrdinalCnF Multiply(OrdinalCnF left, OrdinalCnF right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.IsZero)
        {
            return Zero;
        }

        // A finite number of copies multiplies the leading coefficient, as each copy swallows the smaller terms of the one
        // before. With ω^e copies only the leading exponent matters.
        var leading = left._terms[0];
        return right._terms.Aggregate(Zero, (sum, term) => Add(sum, IsOne(term)
            ? new([leading with { Coefficient = checked(leading.Coefficient * term.Coefficient) }, .. left._terms[1..]])
            : new(OmegaPower(Add(leading.Exponent, term.Exponent))._terms[0] with { Coefficient = term.Coefficient })));
    }

    /// <summary>The next ordinal.</summary>
    /// <returns>This one plus 1.</returns>
    public OrdinalCnF Successor() => Add(this, Finite(1));

    /// <summary>One place of a sequence that climbs to this limit.</summary>
    /// <param name="index">The place, from 0.</param>
    /// <returns>An ordinal below this one. They increase with the place, and nothing below the limit is above all of them.</returns>
    /// <exception cref="InvalidOperationException">This ordinal is not a limit.</exception>
    public OrdinalCnF FundamentalSequence(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        if (!IsLimit)
        {
            throw new InvalidOperationException("Only limit ordinals have fundamental sequences.");
        }

        var last = _terms[^1];
        var before = new OrdinalCnF(last.Coefficient == 1 ? _terms[..^1] : [.. _terms[..^1], last with { Coefficient = last.Coefficient - 1 }]);
        return Add(before, SequenceOf(last.Level, last.Argument, index));
    }

    /// <inheritdoc/>
    public int CompareTo(OrdinalCnF? other)
    {
        if (other is null)
        {
            return 1;
        }

        foreach (var (own, their) in _terms.Zip(other._terms))
        {
            var order = CompareValues(own, their);
            order = order == 0 ? own.Coefficient.CompareTo(their.Coefficient) : order;

            if (order != 0)
            {
                return order;
            }
        }

        return _terms.Length.CompareTo(other._terms.Length);
    }

    /// <inheritdoc/>
    public bool Equals(OrdinalCnF? other) => other is not null && _terms.SequenceEqual(other._terms);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as OrdinalCnF);

    /// <inheritdoc/>
    public override int GetHashCode() => _terms.Aggregate(0, HashCode.Combine);

    /// <inheritdoc/>
    public override string ToString() => IsZero
        ? "0"
        : string.Join(" + ", _terms.Select(term => (term.Level, IsOne(term)) switch
        {
            (_, true) => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{term.Coefficient}"),
            ({ IsZero: true }, _) => $"ω^({term.Argument})*{term.Coefficient}",
            _ => $"φ_({term.Level})({term.Argument})*{term.Coefficient}",
        }));

    private static bool IsOne(OrdinalTerm term) => term.Level.IsZero && term.Argument.IsZero;

    // Compares φ_a(b) with φ_c(d). For a < c the second is a fixed point of φ_a, so it is φ_a of itself, and as φ_a keeps
    // order only b and the second value have to be compared.
    private static int CompareValues(OrdinalTerm left, OrdinalTerm right) => left.Level.CompareTo(right.Level) switch
    {
        0 => left.Argument.CompareTo(right.Argument),
        < 0 => left.Argument.CompareTo(new(right with { Coefficient = 1 })),
        _ => new OrdinalCnF(left with { Coefficient = 1 }).CompareTo(right.Argument),
    };

    // A limit argument is approached by its own sequence, as every φ_a is continuous. Otherwise φ_a(b) is the next common
    // fixed point after φ_a(b - 1), or the first one: ω^b is reached by multiples of ω^(b - 1), and at higher levels it is
    // reached by applying the function of the level before again and again, or those of the levels that climb to a.
    private static OrdinalCnF SequenceOf(OrdinalCnF level, OrdinalCnF argument, int index)
    {
        if (argument.IsLimit)
        {
            return Veblen(level, argument.FundamentalSequence(index));
        }

        if (level.IsZero)
        {
            return Multiply(OmegaPower(argument.Predecessor()), Finite(checked(index + 1)));
        }

        var start = argument.IsZero ? Zero : Veblen(level, argument.Predecessor()).Successor();

        if (level.IsLimit)
        {
            return Veblen(level.FundamentalSequence(index), start);
        }

        var before = level.Predecessor();

        for (var count = 0; count <= index; count++)
        {
            start = Veblen(before, start);
        }

        return start;
    }

    // What this successor comes right after.
    private OrdinalCnF Predecessor() => _terms[^1].Coefficient > 1
        ? new([.. _terms[..^1], _terms[^1] with { Coefficient = _terms[^1].Coefficient - 1 }])
        : new(_terms[..^1]);
}

/// <summary>The functions of the Veblen hierarchy that have names of their own.</summary>
public static class VeblenHierarchy
{
    /// <summary>φ_0(β) = ω^β.</summary>
    /// <param name="argument">The ordinal argument.</param>
    /// <returns>ω^argument.</returns>
    public static OrdinalCnF PhiZero(OrdinalCnF argument) => OrdinalCnF.OmegaPower(argument);

    /// <summary>φ_1, which lists the ordinals with ω^ε = ε: ε₀ for 0, ε₁ for 1, and so on.</summary>
    /// <param name="index">Which one.</param>
    /// <returns>The epsilon number.</returns>
    public static OrdinalCnF Epsilon(OrdinalCnF index) => OrdinalCnF.Veblen(OrdinalCnF.Finite(1), index);

    /// <summary>One place of the sequence φ_0(0), φ_(φ_0(0))(0), ... that climbs to Γ₀, which itself has no notation here.</summary>
    /// <param name="index">The place, from 0.</param>
    /// <returns>1, then ε₀, then φ_ε₀(0), and so on.</returns>
    public static OrdinalCnF TowardsGammaZero(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        return Enumerable.Range(0, index + 1).Aggregate(OrdinalCnF.Zero, (level, _) => OrdinalCnF.Veblen(level, OrdinalCnF.Zero));
    }
}
