namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

/// <summary>A propositional formula with not, and, or, and implies.</summary>
[TermFamily]
public abstract partial record BooleanFormula
{
    /// <summary>An atomic proposition.</summary>
    /// <param name="name">The proposition name.</param>
    /// <returns>The atom formula.</returns>
    public static BooleanFormula Atom(string name) => new BooleanAtom(name);

    /// <summary>Negates a formula.</summary>
    /// <param name="inner">The formula.</param>
    /// <returns>The negation.</returns>
    public static BooleanFormula Not(BooleanFormula inner) => new BooleanNot(inner);

    /// <summary>Joins two formulas by "and".</summary>
    /// <param name="left">The left formula.</param>
    /// <param name="right">The right formula.</param>
    /// <returns>The conjunction.</returns>
    public static BooleanFormula And(BooleanFormula left, BooleanFormula right) => new BooleanAnd(left, right);

    /// <summary>Joins two formulas by "or".</summary>
    /// <param name="left">The left formula.</param>
    /// <param name="right">The right formula.</param>
    /// <returns>The disjunction.</returns>
    public static BooleanFormula Or(BooleanFormula left, BooleanFormula right) => new BooleanOr(left, right);

    /// <summary>Joins two formulas by "implies".</summary>
    /// <param name="left">The antecedent.</param>
    /// <param name="right">The consequent.</param>
    /// <returns>The implication.</returns>
    public static BooleanFormula Imply(BooleanFormula left, BooleanFormula right) => new BooleanImply(left, right);
}

/// <summary>An atomic proposition.</summary>
/// <param name="Name">Its name.</param>
public sealed record BooleanAtom([Occurrence] string Name) : BooleanFormula;

/// <summary>A negation.</summary>
/// <param name="Inner">The negated formula.</param>
public sealed record BooleanNot(BooleanFormula Inner) : BooleanFormula;

/// <summary>A conjunction.</summary>
/// <param name="Left">The left formula.</param>
/// <param name="Right">The right formula.</param>
public sealed record BooleanAnd(BooleanFormula Left, BooleanFormula Right) : BooleanFormula;

/// <summary>A disjunction.</summary>
/// <param name="Left">The left formula.</param>
/// <param name="Right">The right formula.</param>
public sealed record BooleanOr(BooleanFormula Left, BooleanFormula Right) : BooleanFormula;

/// <summary>An implication.</summary>
/// <param name="Left">The antecedent.</param>
/// <param name="Right">The consequent.</param>
public sealed record BooleanImply(BooleanFormula Left, BooleanFormula Right) : BooleanFormula;
