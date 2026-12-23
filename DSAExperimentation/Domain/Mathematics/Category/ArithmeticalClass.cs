using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>The quantifier prefix kind of an arithmetical hierarchy class.</summary>
public enum ArithmeticalKind
{
    /// <summary>Existential prefix Σ.</summary>
    Sigma,

    /// <summary>Universal prefix Π.</summary>
    Pi,

    /// <summary>Decidable Δ.</summary>
    Delta,
}

/// <summary>A class of the arithmetical hierarchy with its inclusion order.</summary>
/// <param name="Kind">The quantifier kind.</param>
/// <param name="Level">The alternation level.</param>
public readonly record struct ArithmeticalClass(ArithmeticalKind Kind, int Level)
    : IPartialOrder<ArithmeticalClass>
{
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
