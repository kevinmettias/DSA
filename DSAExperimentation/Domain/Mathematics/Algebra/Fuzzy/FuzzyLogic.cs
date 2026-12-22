using DSAExperimentation.Domain.Mathematics.Algebra.Lattices;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>A t-norm: a commutative monoid on a truth lattice with top its identity.</summary>
/// <typeparam name="TElement">The truth value type.</typeparam>
public interface ITNorm<TElement> : IMonoid<TElement>
{
    /// <summary>The top truth value, the identity of the t-norm.</summary>
    static abstract TElement Top { get; }
}

/// <summary>The minimum t-norm on the five-valued truth lattice 0..4.</summary>
public readonly struct MinimumTNorm5 : ITNorm<int>
{
    /// <inheritdoc/>
    public static int Top => 4;

    /// <inheritdoc/>
    public static int Identity => Top;

    /// <inheritdoc/>
    public static int Combine(int left, int right) => Math.Min(left, right);
}

/// <summary>The Łukasiewicz t-norm max(0, a + b - 4) on the five-valued truth lattice.</summary>
public readonly struct LukasiewiczTNorm5 : ITNorm<int>
{
    /// <inheritdoc/>
    public static int Top => 4;

    /// <inheritdoc/>
    public static int Identity => Top;

    /// <inheritdoc/>
    public static int Combine(int left, int right) => Math.Max(0, left + right - 4);
}

/// <summary>The Boolean product t-norm on the two-valued truth lattice 0..1.</summary>
public readonly struct ProductTNorm2 : ITNorm<int>
{
    /// <inheritdoc/>
    public static int Top => 1;

    /// <inheritdoc/>
    public static int Identity => Top;

    /// <inheritdoc/>
    public static int Combine(int left, int right) => left * right;
}

/// <summary>
/// An MV-algebra: a U2 distributive lattice equipped with Łukasiewicz negation, strong join and
/// strong meet, the algebraic semantics of Łukasiewicz many-valued logic.
/// </summary>
/// <typeparam name="TElement">The algebra element type.</typeparam>
public interface IMVAlgebra<TElement> : IDistributiveLattice<TElement>
{
    /// <summary>The bottom element 0.</summary>
    static abstract TElement Zero { get; }

    /// <summary>The top element 1.</summary>
    static abstract TElement One { get; }

    /// <summary>The Łukasiewicz negation.</summary>
    /// <param name="value">The element.</param>
    /// <returns>¬value.</returns>
    static abstract TElement Negate(TElement value);

    /// <summary>Strong disjunction (Łukasiewicz sum).</summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns>left ⊕ right.</returns>
    static abstract TElement StrongJoin(TElement left, TElement right);

    /// <summary>Strong conjunction (Łukasiewicz product).</summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns>left ⊗ right.</returns>
    static abstract TElement StrongMeet(TElement left, TElement right);
}

/// <summary>The five-element Łukasiewicz MV-algebra on {0,1,2,3,4} / 4.</summary>
public readonly struct LukasiewiczMVAlgebra5 : IMVAlgebra<int>
{
    /// <inheritdoc/>
    public static int Zero => 0;

    /// <inheritdoc/>
    public static int One => 4;

    /// <inheritdoc/>
    public static int Meet(int left, int right) => Math.Min(left, right);

    /// <inheritdoc/>
    public static int Join(int left, int right) => Math.Max(left, right);

    /// <inheritdoc/>
    public static int Negate(int value) => One - value;

    /// <inheritdoc/>
    public static int StrongJoin(int left, int right) => Math.Min(One, left + right);

    /// <inheritdoc/>
    public static int StrongMeet(int left, int right) => Math.Max(Zero, left + right - One);
}

/// <summary>A fuzzy subset of a finite universe valued in the five-element truth lattice.</summary>
public sealed class FuzzySet5
{
    private readonly Dictionary<int, int> _truthValues;

    /// <summary>Builds a fuzzy set from membership degrees.</summary>
    /// <param name="truthValues">Element-to-degree map, degrees in 0..4.</param>
    public FuzzySet5(IReadOnlyDictionary<int, int> truthValues)
    {
        ArgumentNullException.ThrowIfNull(truthValues);
        _truthValues = new Dictionary<int, int>(truthValues);
    }

    /// <summary>The membership degree of an element (0 outside the support).</summary>
    /// <param name="element">The universe element.</param>
    /// <returns>The degree in 0..4.</returns>
    public int Membership(int element) => _truthValues.TryGetValue(element, out var value) ? value : 0;

    /// <summary>The fuzzy complement with degree 4 - μ(x).</summary>
    /// <returns>The complement fuzzy set.</returns>
    public FuzzySet5 Complement()
    {
        var result = new Dictionary<int, int>();

        foreach (var pair in _truthValues)
        {
            result[pair.Key] = 4 - pair.Value;
        }

        return new FuzzySet5(result);
    }
}
