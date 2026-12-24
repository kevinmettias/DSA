namespace DSAExperimentation.Domain.Mathematics.Relation;

/// <summary>A propositional formula for Boolean-valued and forcing semantics.</summary>
public abstract class BooleanFormula
{
    /// <summary>A propositional atom.</summary>
    /// <param name="name">The atom name.</param>
    /// <returns>The atom formula.</returns>
    public static BooleanFormula Atom(string name) => new BooleanAtom(name);

    /// <summary>Negation.</summary>
    /// <param name="inner">The negated formula.</param>
    /// <returns>¬inner.</returns>
    public static BooleanFormula Not(BooleanFormula inner) => new BooleanNot(inner);

    /// <summary>Conjunction.</summary>
    /// <param name="left">The left conjunct.</param>
    /// <param name="right">The right conjunct.</param>
    /// <returns>left ∧ right.</returns>
    public static BooleanFormula And(BooleanFormula left, BooleanFormula right) =>
        new BooleanAnd(left, right);

    /// <summary>Disjunction.</summary>
    /// <param name="left">The left disjunct.</param>
    /// <param name="right">The right disjunct.</param>
    /// <returns>left ∨ right.</returns>
    public static BooleanFormula Or(BooleanFormula left, BooleanFormula right) =>
        new BooleanOr(left, right);

    /// <summary>Implication.</summary>
    /// <param name="left">The antecedent.</param>
    /// <param name="right">The consequent.</param>
    /// <returns>left → right.</returns>
    public static BooleanFormula Imply(BooleanFormula left, BooleanFormula right) =>
        new BooleanImply(left, right);
}

/// <summary>An atom formula.</summary>
/// <param name="name">The atom name.</param>
public sealed class BooleanAtom(string name) : BooleanFormula
{
    /// <summary>The atom name.</summary>
    public string Name { get; } = name;
}

/// <summary>A negation formula.</summary>
/// <param name="inner">The negated formula.</param>
public sealed class BooleanNot(BooleanFormula inner) : BooleanFormula
{
    /// <summary>The negated formula.</summary>
    public BooleanFormula Inner { get; } = inner;
}

/// <summary>A conjunction formula.</summary>
/// <param name="left">The left conjunct.</param>
/// <param name="right">The right conjunct.</param>
public sealed class BooleanAnd(BooleanFormula left, BooleanFormula right) : BooleanFormula
{
    /// <summary>The left conjunct.</summary>
    public BooleanFormula Left { get; } = left;

    /// <summary>The right conjunct.</summary>
    public BooleanFormula Right { get; } = right;
}

/// <summary>A disjunction formula.</summary>
/// <param name="left">The left disjunct.</param>
/// <param name="right">The right disjunct.</param>
public sealed class BooleanOr(BooleanFormula left, BooleanFormula right) : BooleanFormula
{
    /// <summary>The left disjunct.</summary>
    public BooleanFormula Left { get; } = left;

    /// <summary>The right disjunct.</summary>
    public BooleanFormula Right { get; } = right;
}

/// <summary>An implication formula.</summary>
/// <param name="left">The antecedent.</param>
/// <param name="right">The consequent.</param>
public sealed class BooleanImply(BooleanFormula left, BooleanFormula right) : BooleanFormula
{
    /// <summary>The antecedent.</summary>
    public BooleanFormula Left { get; } = left;

    /// <summary>The consequent.</summary>
    public BooleanFormula Right { get; } = right;
}

/// <summary>A Boolean-valued model: a finite Boolean algebra given by bit masks over assignments.</summary>
public sealed class BooleanValuedModel
{
    private readonly Dictionary<string, int> _atoms;

    /// <summary>Builds a Boolean-valued model with the given atom values.</summary>
    /// <param name="universeMask">The top element mask with all universe bits set.</param>
    /// <param name="atoms">The atom truth values as masks.</param>
    public BooleanValuedModel(int universeMask, IReadOnlyDictionary<string, int> atoms)
    {
        ArgumentNullException.ThrowIfNull(atoms);
        UniverseMask = universeMask;
        _atoms = new Dictionary<string, int>(atoms);
    }

    /// <summary>The top truth value mask.</summary>
    public int UniverseMask { get; }

    /// <summary>The truth value of an atom (0 if unassigned).</summary>
    /// <param name="name">The atom name.</param>
    /// <returns>The mask value.</returns>
    public int ValueOf(string name) => _atoms.TryGetValue(name, out var value) ? value : 0;
}

/// <summary>Boolean-valued semantics ⟦φ⟧ over a finite Boolean algebra of masks.</summary>
public static class BooleanValuedSemantics
{
    /// <summary>Evaluates a propositional formula in a Boolean-valued model.</summary>
    /// <param name="formula">The formula.</param>
    /// <param name="model">The Boolean-valued model.</param>
    /// <returns>The mask denotation ⟦φ⟧.</returns>
    public static int Evaluate(BooleanFormula formula, BooleanValuedModel model)
    {
        ArgumentNullException.ThrowIfNull(formula);
        ArgumentNullException.ThrowIfNull(model);

        return formula switch
        {
            BooleanAtom atom => model.ValueOf(atom.Name),
            BooleanNot negation => (~Evaluate(negation.Inner, model)) & model.UniverseMask,
            BooleanAnd conjunction => Evaluate(conjunction.Left, model) & Evaluate(conjunction.Right, model),
            BooleanOr disjunction => Evaluate(disjunction.Left, model) | Evaluate(disjunction.Right, model),
            BooleanImply implication => ((~Evaluate(implication.Left, model)) | Evaluate(implication.Right, model))
                & model.UniverseMask,
            _ => throw new InvalidOperationException("Unsupported Boolean formula."),
        };
    }
}

/// <summary>A finite forcing poset: StrongerOrEqual(q, p) means q strengthens p, a U8 partial order.</summary>
public sealed class ForcingPoset
{
    private readonly bool[,] _order;

    /// <summary>Builds a poset with reflexive order plus the supplied stronger-weaker pairs.</summary>
    /// <param name="count">The number of conditions.</param>
    /// <param name="relations">Pairs (stronger, weaker) in addition to reflexivity.</param>
    public ForcingPoset(int count, params (int Stronger, int Weaker)[] relations)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _order = new bool[count, count];

        for (var condition = 0; condition < count; condition++)
        {
            _order[condition, condition] = true;
        }

        foreach (var (stronger, weaker) in relations)
        {
            _order[stronger, weaker] = true;
        }
    }

    /// <summary>The number of conditions.</summary>
    public int Count => _order.GetLength(0);

    /// <summary>Says whether the first condition strengthens or equals the second.</summary>
    /// <param name="first">The stronger-or-equal condition.</param>
    /// <param name="second">The weaker condition.</param>
    /// <returns>True under the forcing order.</returns>
    public bool StrongerOrEqual(int first, int second) => _order[first, second];

    /// <summary>Checks reflexivity, transitivity and antisymmetry of the order.</summary>
    /// <returns>True when the relation is a partial order.</returns>
    public bool IsPartialOrder()
    {
        for (var first = 0; first < Count; first++)
        {
            for (var second = 0; second < Count; second++)
            {
                if (_order[first, second] && _order[second, first] && first != second)
                {
                    return false;
                }

                for (var third = 0; third < Count; third++)
                {
                    if (_order[first, second] && _order[second, third] && !_order[first, third])
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
}

// The strong forcing relation: p ⊩ φ exactly when φ is true in every generic extension by a filter that
// contains p. A generic filter meets every set dense below any of its members, so a statement that some
// condition below each q <= p makes true is already true at p. The atom clause is that: p forces A when the
// conditions lying under one that puts A in are dense below p. So is the disjunction clause, since p may
// force A or not-A without forcing either. A negation asks that nothing below p forces the formula, and an
// implication that nothing below p forces the left side without the right.
/// <summary>Forcing relation p ⊩ φ over a finite forcing poset.</summary>
public static class ForcingRelation
{
    /// <summary>Decides whether a condition forces a formula.</summary>
    /// <param name="formula">The formula.</param>
    /// <param name="condition">The condition p.</param>
    /// <param name="poset">The forcing poset.</param>
    /// <param name="atomic">For each atom's name, the conditions that put it in: it holds in the extension by a filter that contains one.</param>
    /// <returns>True when p forces the formula.</returns>
    public static bool Forces(
        BooleanFormula formula,
        int condition,
        ForcingPoset poset,
        IReadOnlyDictionary<string, Func<int, bool>> atomic)
    {
        ArgumentNullException.ThrowIfNull(formula);
        ArgumentNullException.ThrowIfNull(poset);
        ArgumentNullException.ThrowIfNull(atomic);

        return formula switch
        {
            BooleanAtom atom => IsDenseBelow(condition, poset, stronger => IsUnderOneThatPutsIn(atomic[atom.Name], stronger, poset)),
            BooleanNot negation => NoStrongerForces(negation.Inner, condition, poset, atomic),
            BooleanAnd conjunction => Forces(conjunction.Left, condition, poset, atomic)
                && Forces(conjunction.Right, condition, poset, atomic),
            BooleanOr disjunction => IsDenseBelow(
                condition,
                poset,
                stronger => Forces(disjunction.Left, stronger, poset, atomic) || Forces(disjunction.Right, stronger, poset, atomic)),
            BooleanImply implication => ImplicationHolds(implication, condition, poset, atomic),
            _ => throw new InvalidOperationException("Unsupported forcing formula."),
        };
    }

    private static bool IsDenseBelow(int condition, ForcingPoset poset, Func<int, bool> holds)
    {
        for (var stronger = 0; stronger < poset.Count; stronger++)
        {
            if (poset.StrongerOrEqual(stronger, condition) && !SomeStrongerHolds(stronger, poset, holds))
            {
                return false;
            }
        }

        return true;
    }

    private static bool SomeStrongerHolds(int condition, ForcingPoset poset, Func<int, bool> holds)
    {
        for (var stronger = 0; stronger < poset.Count; stronger++)
        {
            if (poset.StrongerOrEqual(stronger, condition) && holds(stronger))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsUnderOneThatPutsIn(Func<int, bool> putsIn, int condition, ForcingPoset poset)
    {
        for (var weaker = 0; weaker < poset.Count; weaker++)
        {
            if (poset.StrongerOrEqual(condition, weaker) && putsIn(weaker))
            {
                return true;
            }
        }

        return false;
    }

    private static bool NoStrongerForces(
        BooleanFormula inner,
        int condition,
        ForcingPoset poset,
        IReadOnlyDictionary<string, Func<int, bool>> atomic)
    {
        for (var stronger = 0; stronger < poset.Count; stronger++)
        {
            if (poset.StrongerOrEqual(stronger, condition)
                && Forces(inner, stronger, poset, atomic))
            {
                return false;
            }
        }

        return true;
    }

    private static bool ImplicationHolds(
        BooleanImply implication,
        int condition,
        ForcingPoset poset,
        IReadOnlyDictionary<string, Func<int, bool>> atomic)
    {
        for (var stronger = 0; stronger < poset.Count; stronger++)
        {
            if (poset.StrongerOrEqual(stronger, condition)
                && Forces(implication.Left, stronger, poset, atomic)
                && !Forces(implication.Right, stronger, poset, atomic))
            {
                return false;
            }
        }

        return true;
    }
}

/// <summary>Documented forcing theorems and independence limits.</summary>
public static class ForcingTheorems
{
    /// <summary>The forcing theorem relates generic extensions to Boolean-valued truth.</summary>
    public const string ForcingTheorem = "The forcing theorem connects generic filters with Boolean-valued truth.";

    /// <summary>CH and its negation are independent of ZFC.</summary>
    public const string ContinuumIndependence = "CH and ¬CH are independent of ZFC by forcing.";
}
