using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Operations.Semirings.Rings.Polynomials;

// The variables are numbered from 0, and nothing says how many there are: the exponents end with the last variable that
// occurs. A monomial is therefore written in one way, and the monomials in however many variables are one monoid. It is the
// free commutative one, so a value for each variable gives a value to every monomial, and products go to products.
/// <summary>A product of variables, each as often as its exponent says.</summary>
public readonly struct Monomial : ICommutativeMonoid<Monomial>, IEquatable<Monomial>
{
    private readonly int[]? _exponents;

    /// <summary>Takes the exponent of each variable, beginning with variable 0.</summary>
    /// <param name="exponents">The exponents, none negative; variables that are not mentioned do not occur.</param>
    public Monomial(params IEnumerable<int> exponents)
    {
        ArgumentNullException.ThrowIfNull(exponents);
        int[] all = [.. exponents];
        ArgumentOutOfRangeException.ThrowIfNegative(all.Append(0).Min(), nameof(exponents));
        _exponents = all[..(Array.FindLastIndex(all, exponent => exponent > 0) + 1)];
    }

    /// <summary>The product of no variables, which is 1.</summary>
    public static Monomial Identity => default;

    /// <summary>The exponents up to that of the last variable that occurs.</summary>
    public IReadOnlyList<int> Exponents => _exponents ?? [];

    /// <summary>The number of factors, each variable counted as often as it occurs.</summary>
    public int Degree => Exponents.Sum();

    /// <summary>The exponent of a variable.</summary>
    /// <param name="variable">The number of the variable.</param>
    public int this[int variable] => variable < Exponents.Count ? Exponents[variable] : 0;

    /// <summary>One variable.</summary>
    /// <param name="index">Its number, from 0.</param>
    /// <returns>The variable as a monomial.</returns>
    public static Monomial Variable(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        return new(Enumerable.Repeat(0, index).Append(1));
    }

    /// <summary>The product of two monomials.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>The product.</returns>
    public static Monomial Combine(Monomial left, Monomial right) => ByVariable(left, right, (first, second) => checked(first + second));

    /// <summary>The smallest monomial that both divide.</summary>
    /// <param name="left">One monomial.</param>
    /// <param name="right">The other monomial.</param>
    /// <returns>Their least common multiple.</returns>
    public static Monomial LeastCommonMultiple(Monomial left, Monomial right) => ByVariable(left, right, Math.Max);

    /// <summary>Whether another monomial is this one times something.</summary>
    /// <param name="other">The other monomial.</param>
    /// <returns>Whether this divides it.</returns>
    public bool Divides(Monomial other) => Exponents.Index().All(own => own.Item <= other[own.Index]);

    /// <summary>What this is a multiple of the divisor by.</summary>
    /// <param name="divisor">A monomial that divides this one.</param>
    /// <returns>The quotient.</returns>
    public Monomial Over(Monomial divisor) => ByVariable(this, divisor, (own, taken) => own - taken);

    /// <summary>The product with a value put in for each variable.</summary>
    /// <typeparam name="Element">The values.</typeparam>
    /// <typeparam name="TMonoid">How they are multiplied.</typeparam>
    /// <param name="point">The value of each variable that occurs.</param>
    /// <returns>The value of the monomial.</returns>
    public Element ValueAt<Element, TMonoid>(IReadOnlyList<Element> point)
        where TMonoid : struct, ICommutativeMonoid<Element>
    {
        ArgumentNullException.ThrowIfNull(point);
        ArgumentOutOfRangeException.ThrowIfLessThan(point.Count, Exponents.Count, nameof(point));
        return Exponents.Index()
            .Where(own => own.Item > 0)
            .Select(own => RepeatedCombination.Of<TMonoid, Element>(point[own.Index], own.Item))
            .Aggregate(TMonoid.Identity, TMonoid.Combine);
    }

    /// <summary>Compares the exponents.</summary>
    /// <param name="other">The other monomial.</param>
    /// <returns>Whether both are the same product.</returns>
    public bool Equals(Monomial other) => Exponents.SequenceEqual(other.Exponents);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Monomial other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Exponents.Aggregate(0, HashCode.Combine);

    /// <summary>The variables that occur, with their exponents.</summary>
    /// <returns>For example x0^2·x2, or 1 when no variable occurs.</returns>
    public override string ToString() => Exponents.Count == 0
        ? "1"
        : string.Join("·", Exponents.Index().Where(own => own.Item > 0).Select(own => own.Item == 1 ? $"x{own.Index}" : $"x{own.Index}^{own.Item}"));

    private static Monomial ByVariable(Monomial left, Monomial right, Func<int, int, int> exponent) =>
        new(Enumerable.Range(0, Math.Max(left.Exponents.Count, right.Exponents.Count)).Select(variable => exponent(left[variable], right[variable])));
}
