using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Structures;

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

        return formula.Fold(new Masks(model));
    }

    private sealed class Masks(BooleanValuedModel model) : BooleanFormula.IReading<int>
    {
        public int BooleanAtom(string name) => model.ValueOf(name);

        public int BooleanNot(int inner) => ~inner & model.UniverseMask;

        public int BooleanAnd(int left, int right) => left & right;

        public int BooleanOr(int left, int right) => left | right;

        public int BooleanImply(int left, int right) => (~left | right) & model.UniverseMask;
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

        return formula.Fold(new Conditions(poset, atomic))[condition];
    }

    // The answer for all conditions at once, since every clause asks about the conditions below the one in question.
    private sealed class Conditions(ForcingPoset poset, IReadOnlyDictionary<string, Func<int, bool>> atomic)
        : BooleanFormula.IReading<bool[]>
    {
        private readonly int[] _all = [.. Enumerable.Range(0, poset.Count)];

        public bool[] BooleanAtom(string name)
        {
            var isIn = At(condition => _all.Any(weaker => poset.StrongerOrEqual(condition, weaker) && atomic[name](weaker)));
            return DenseBelow(stronger => isIn[stronger]);
        }

        public bool[] BooleanNot(bool[] inner) => NowhereBelow(stronger => inner[stronger]);

        public bool[] BooleanAnd(bool[] left, bool[] right) => At(condition => left[condition] && right[condition]);

        public bool[] BooleanOr(bool[] left, bool[] right) => DenseBelow(stronger => left[stronger] || right[stronger]);

        public bool[] BooleanImply(bool[] left, bool[] right) => NowhereBelow(stronger => left[stronger] && !right[stronger]);

        // Something holds on a set dense below a condition when nothing below it is without a condition below that has it.
        private bool[] DenseBelow(Func<int, bool> holds)
        {
            var none = NowhereBelow(holds);
            return NowhereBelow(stronger => none[stronger]);
        }

        private bool[] NowhereBelow(Func<int, bool> holds) =>
            At(condition => !_all.Any(stronger => poset.StrongerOrEqual(stronger, condition) && holds(stronger)));

        private bool[] At(Func<int, bool> holds) => [.. _all.Select(holds)];
    }
}
