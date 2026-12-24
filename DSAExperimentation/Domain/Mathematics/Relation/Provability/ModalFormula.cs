namespace DSAExperimentation.Domain.Mathematics.Relation.Provability;

/// <summary>A modal formula for provability logic GL; two formulas written alike are equal.</summary>
public abstract record ModalFormula
{
    /// <summary>The formula true at every world.</summary>
    public static ModalFormula True { get; } = new TrueModal();

    /// <summary>The formula false at every world; □False says the theory proves a contradiction.</summary>
    public static ModalFormula False { get; } = Not(True);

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

    /// <summary>Material equivalence.</summary>
    /// <param name="left">One side.</param>
    /// <param name="right">The other side.</param>
    /// <returns>left ↔ right.</returns>
    public static ModalFormula Equivalent(ModalFormula left, ModalFormula right) =>
        And(Imply(left, right), Imply(right, left));

    /// <summary>Necessity.</summary>
    /// <param name="inner">The boxed formula.</param>
    /// <returns>□inner.</returns>
    public static ModalFormula Box(ModalFormula inner) => new BoxModal(inner);

    /// <summary>Whether an atom occurs anywhere in the formula.</summary>
    /// <param name="atom">The atom name.</param>
    /// <returns>True when it does.</returns>
    public bool Mentions(string atom) => this switch
    {
        AtomModal own => own.Name == atom,
        NotModal negation => negation.Inner.Mentions(atom),
        AndModal conjunction => conjunction.Left.Mentions(atom) || conjunction.Right.Mentions(atom),
        BoxModal box => box.Inner.Mentions(atom),
        _ => false,
    };

    /// <summary>Puts a formula in place of every occurrence of an atom.</summary>
    /// <param name="atom">The atom name.</param>
    /// <param name="replacement">The formula to put there.</param>
    /// <returns>The formula after the substitution.</returns>
    public ModalFormula Substitute(string atom, ModalFormula replacement) => this switch
    {
        AtomModal own when own.Name == atom => replacement,
        NotModal negation => Not(negation.Inner.Substitute(atom, replacement)),
        AndModal conjunction => And(conjunction.Left.Substitute(atom, replacement), conjunction.Right.Substitute(atom, replacement)),
        BoxModal box => Box(box.Inner.Substitute(atom, replacement)),
        _ => this,
    };
}

/// <summary>The constant true.</summary>
public sealed record TrueModal : ModalFormula;

/// <summary>A propositional atom node.</summary>
/// <param name="Name">The atom name.</param>
public sealed record AtomModal(string Name) : ModalFormula;

/// <summary>A negation node.</summary>
/// <param name="Inner">The negated formula.</param>
public sealed record NotModal(ModalFormula Inner) : ModalFormula;

/// <summary>A conjunction node.</summary>
/// <param name="Left">The left conjunct.</param>
/// <param name="Right">The right conjunct.</param>
public sealed record AndModal(ModalFormula Left, ModalFormula Right) : ModalFormula;

/// <summary>A necessity node.</summary>
/// <param name="Inner">The boxed formula.</param>
public sealed record BoxModal(ModalFormula Inner) : ModalFormula;
