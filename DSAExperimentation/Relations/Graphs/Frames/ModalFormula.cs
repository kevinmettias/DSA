using DSAExperimentation.Relations.Orders.Ordinals;

namespace DSAExperimentation.Relations.Graphs.Frames;

// Truth, atoms, negation, conjunction and necessity are the forms a formula can have, and every reader handles those five.
// The other connectives are written in terms of them, so none can be read two ways.
/// <summary>A formula of propositional modal logic; two formulas written alike are equal.</summary>
public abstract record ModalFormula
{
    /// <summary>The formula true at every world.</summary>
    public static ModalFormula True { get; } = new ModalTrue();

    /// <summary>The formula false at every world; □False holds at a world that reaches no other.</summary>
    public static ModalFormula False { get; } = Not(True);

    /// <summary>A propositional atom.</summary>
    /// <param name="name">The atom name.</param>
    /// <returns>The atom formula.</returns>
    public static ModalFormula Atom(string name) => new ModalAtom(name);

    /// <summary>Negation.</summary>
    /// <param name="inner">The negated formula.</param>
    /// <returns>¬inner.</returns>
    public static ModalFormula Not(ModalFormula inner) => new ModalNot(inner);

    /// <summary>Conjunction.</summary>
    /// <param name="left">The left conjunct.</param>
    /// <param name="right">The right conjunct.</param>
    /// <returns>left ∧ right.</returns>
    public static ModalFormula And(ModalFormula left, ModalFormula right) => new ModalAnd(left, right);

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
    public static ModalFormula Box(ModalFormula inner) => new ModalBox(inner);

    /// <summary>Possibility.</summary>
    /// <param name="inner">The formula said to be possible.</param>
    /// <returns>◇inner, which is ¬□¬inner.</returns>
    public static ModalFormula Diamond(ModalFormula inner) => Not(Box(Not(inner)));

    /// <summary>The names of the atoms that occur in the formula, each once, in ordinal order.</summary>
    /// <returns>The atom names.</returns>
    public IReadOnlyList<string> Atoms()
    {
        var names = new SortedSet<string>(StringComparer.Ordinal);
        Collect(this);

        return [.. names];

        void Collect(ModalFormula formula)
        {
            switch (formula)
            {
                case ModalAtom atom:
                    names.Add(atom.Name);
                    break;
                case ModalNot negation:
                    Collect(negation.Inner);
                    break;
                case ModalAnd conjunction:
                    Collect(conjunction.Left);
                    Collect(conjunction.Right);
                    break;
                case ModalBox box:
                    Collect(box.Inner);
                    break;
            }
        }
    }

    /// <summary>Whether an atom occurs anywhere in the formula.</summary>
    /// <param name="atom">The atom name.</param>
    /// <returns>True when it does.</returns>
    public bool Mentions(string atom) => this switch
    {
        ModalAtom own => own.Name == atom,
        ModalNot negation => negation.Inner.Mentions(atom),
        ModalAnd conjunction => conjunction.Left.Mentions(atom) || conjunction.Right.Mentions(atom),
        ModalBox box => box.Inner.Mentions(atom),
        _ => false,
    };

    /// <summary>Puts a formula in place of every occurrence of an atom.</summary>
    /// <param name="atom">The atom name.</param>
    /// <param name="replacement">The formula to put there.</param>
    /// <returns>The formula after the substitution.</returns>
    public ModalFormula Substitute(string atom, ModalFormula replacement) => this switch
    {
        ModalAtom own when own.Name == atom => replacement,
        ModalNot negation => Not(negation.Inner.Substitute(atom, replacement)),
        ModalAnd conjunction => And(conjunction.Left.Substitute(atom, replacement), conjunction.Right.Substitute(atom, replacement)),
        ModalBox box => Box(box.Inner.Substitute(atom, replacement)),
        _ => this,
    };
}

/// <summary>The constant true.</summary>
public sealed record ModalTrue : ModalFormula;

/// <summary>A propositional atom node.</summary>
/// <param name="Name">The atom name.</param>
public sealed record ModalAtom(string Name) : ModalFormula;

/// <summary>A negation node.</summary>
/// <param name="Inner">The negated formula.</param>
public sealed record ModalNot(ModalFormula Inner) : ModalFormula;

/// <summary>A conjunction node.</summary>
/// <param name="Left">The left conjunct.</param>
/// <param name="Right">The right conjunct.</param>
public sealed record ModalAnd(ModalFormula Left, ModalFormula Right) : ModalFormula;

/// <summary>A necessity node.</summary>
/// <param name="Inner">The boxed formula.</param>
public sealed record ModalBox(ModalFormula Inner) : ModalFormula;
