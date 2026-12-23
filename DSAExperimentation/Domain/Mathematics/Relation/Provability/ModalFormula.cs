using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Relation.Provability;

/// <summary>A modal formula for provability logic GL.</summary>
public abstract class ModalFormula
{
    /// <summary>A propositional atom.</summary>
    /// <param name="name">The atom name.</param>
    /// <returns>The atom formula.</returns>
    public static ModalFormula Atom(string name) => new AtomModal(name);

    /// <summary>Negation.</summary>
    /// <param name="inner">The negated formula.</param>
    /// <returns>¬inner.</returns>
    public static ModalFormula Not(ModalFormula inner) => new NotModal(inner);

    /// <summary>Conjunction.</summary>
    /// <param name="left">The left conjunct.</param>
    /// <param name="right">The right conjunct.</param>
    /// <returns>left ∧ right.</returns>
    public static ModalFormula And(ModalFormula left, ModalFormula right) => new AndModal(left, right);

    /// <summary>Material implication.</summary>
    /// <param name="left">The antecedent.</param>
    /// <param name="right">The consequent.</param>
    /// <returns>left → right.</returns>
    public static ModalFormula Imply(ModalFormula left, ModalFormula right) =>
        Not(And(left, Not(right)));

    /// <summary>Necessity.</summary>
    /// <param name="inner">The boxed formula.</param>
    /// <returns>□inner.</returns>
    public static ModalFormula Box(ModalFormula inner) => new BoxModal(inner);
}

/// <summary>A propositional atom node.</summary>
/// <param name="name">The atom name.</param>
public sealed class AtomModal(string name) : ModalFormula
{
    /// <summary>The atom name.</summary>
    public string Name { get; } = name;
}

/// <summary>A negation node.</summary>
/// <param name="inner">The negated formula.</param>
public sealed class NotModal(ModalFormula inner) : ModalFormula
{
    /// <summary>The negated formula.</summary>
    public ModalFormula Inner { get; } = inner;
}

/// <summary>A conjunction node.</summary>
/// <param name="left">The left conjunct.</param>
/// <param name="right">The right conjunct.</param>
public sealed class AndModal(ModalFormula left, ModalFormula right) : ModalFormula
{
    /// <summary>The left conjunct.</summary>
    public ModalFormula Left { get; } = left;

    /// <summary>The right conjunct.</summary>
    public ModalFormula Right { get; } = right;
}

/// <summary>A necessity node.</summary>
/// <param name="inner">The boxed formula.</param>
public sealed class BoxModal(ModalFormula inner) : ModalFormula
{
    /// <summary>The boxed formula.</summary>
    public ModalFormula Inner { get; } = inner;
}
