using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The quantifier prefix kind of an arithmetical hierarchy class.</summary>
public enum ArithmeticalKind
{
    /// <summary>Decidable Δ.</summary>
    Delta,

    /// <summary>Existential prefix Σ.</summary>
    Sigma,

    /// <summary>Universal prefix Π.</summary>
    Pi,
}

// With no quantifier the three kinds name one class, the decidable sets, and Δ₁ is that class again (Post), so
// all four spellings are stored as Δ₀: classes that are equal compare equal.
/// <summary>A class of the arithmetical hierarchy with its inclusion order.</summary>
public readonly record struct ArithmeticalClass : IPartialOrder<ArithmeticalClass>
{
    /// <summary>Names a class of the hierarchy.</summary>
    /// <param name="kind">The quantifier kind.</param>
    /// <param name="level">The number of alternating quantifier blocks, from 0.</param>
    public ArithmeticalClass(ArithmeticalKind kind, int level)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        var isDecidable = level == 0 || (level == 1 && kind == ArithmeticalKind.Delta);
        Kind = isDecidable ? ArithmeticalKind.Delta : kind;
        Level = isDecidable ? 0 : level;
    }

    /// <summary>The quantifier kind; Δ for the decidable class.</summary>
    public ArithmeticalKind Kind { get; }

    /// <summary>The alternation level; 0 for the decidable class.</summary>
    public int Level { get; }

    /// <summary>The decidable class Δ₀.</summary>
    public static ArithmeticalClass Decidable => new(ArithmeticalKind.Delta, 0);

    /// <summary>The halting problem's Σ₁ class.</summary>
    public static ArithmeticalClass Halting => new(ArithmeticalKind.Sigma, 1);

    /// <summary>Says whether one class is contained in another by the known hierarchy inclusions.</summary>
    /// <param name="left">The candidate subclass.</param>
    /// <param name="right">The candidate superclass.</param>
    /// <returns>True when left ⊆ right.</returns>
    public static bool LessThanOrEqual(ArithmeticalClass left, ArithmeticalClass right)
    {
        if (left.Level < right.Level)
        {
            return true;
        }

        if (left.Level > right.Level)
        {
            return false;
        }

        if (right.Kind == ArithmeticalKind.Delta)
        {
            return left.Kind == ArithmeticalKind.Delta;
        }

        return left.Kind == ArithmeticalKind.Delta || left.Kind == right.Kind;
    }
}
