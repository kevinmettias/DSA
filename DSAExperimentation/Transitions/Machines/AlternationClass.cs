using DSAExperimentation.Relations.Orders;

namespace DSAExperimentation.Transitions.Machines;

/// <summary>Which quantifier a prefix begins with.</summary>
public enum AlternationKind
{
    /// <summary>Δ: both kinds of prefix say it.</summary>
    Delta,

    /// <summary>Σ: the prefix begins with "there is".</summary>
    Sigma,

    /// <summary>Π: the prefix begins with "for all".</summary>
    Pi,
}

// The arithmetical and the polynomial hierarchy are one construction over two bases: put quantifiers in front of a
// relation that is easy to decide, and count how often "there is" and "for all" take turns. What "easy" means is the base's
// to say, and the order between the classes does not depend on it.
//
// With no quantifier the three kinds name one class, the base itself. Δ₁ is that class again: a set that is
// enumerable together with its complement is decidable (Post), and P with an oracle in P is P. All four spellings are
// stored as Δ₀, so classes that are equal compare equal.
//
// The order holds the inclusions that are known. Between arithmetical classes they are all there are. Whether the
// polynomial ones are strict is open.
/// <summary>A class of the hierarchy that alternating quantifiers make over a base, with its inclusion order.</summary>
/// <typeparam name="TBase">The relations that the quantifiers stand in front of.</typeparam>
public readonly record struct AlternationClass<TBase> : IPartialOrder<AlternationClass<TBase>>
    where TBase : struct, IAlternationBase
{
    /// <summary>Names a class of the hierarchy.</summary>
    /// <param name="kind">The quantifier that the prefix begins with.</param>
    /// <param name="level">The number of alternating quantifier blocks, from 0.</param>
    public AlternationClass(AlternationKind kind, int level)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        var isBase = level == 0 || (level == 1 && kind == AlternationKind.Delta);
        Kind = isBase ? AlternationKind.Delta : kind;
        Level = isBase ? 0 : level;
    }

    /// <summary>The quantifier that the prefix begins with; Δ for the base.</summary>
    public AlternationKind Kind { get; }

    /// <summary>The number of alternating blocks; 0 for the base.</summary>
    public int Level { get; }

    /// <summary>Says whether one class is contained in another by the known inclusions.</summary>
    /// <param name="left">The candidate subclass.</param>
    /// <param name="right">The candidate superclass.</param>
    /// <returns>True when left ⊆ right.</returns>
    public static bool LessThanOrEqual(AlternationClass<TBase> left, AlternationClass<TBase> right) =>
        left.Level < right.Level
        || (left.Level == right.Level && (left.Kind == right.Kind || left.Kind == AlternationKind.Delta));

    /// <summary>Writes the class with its base.</summary>
    /// <returns>For example "Sigma 1 over the decidable relations".</returns>
    public override string ToString() => Level == 0 ? TBase.Name : $"{Kind} {Level} over {TBase.Name}";
}
