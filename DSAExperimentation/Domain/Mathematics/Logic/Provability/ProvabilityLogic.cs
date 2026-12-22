using DSAExperimentation.Algorithms.FixedPoints;
using DSAExperimentation.Domain.Mathematics.Algebra.Lattices;

namespace DSAExperimentation.Domain.Mathematics.Logic.Provability;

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

/// <summary>Kripke decision procedure and fixed-point witness for GL provability logic.</summary>
public static class GlDecision
{
    /// <summary>Decides validity on all finite irreflexive transitive Kripke frames up to a state bound.</summary>
    /// <param name="formula">The modal formula.</param>
    /// <param name="maxStates">The finite frame size bound.</param>
    /// <returns>True when no countermodel of size at most maxStates exists.</returns>
    public static bool IsValid(ModalFormula formula, int maxStates = 3)
    {
        ArgumentNullException.ThrowIfNull(formula);
        var atoms = new List<string>();
        CollectAtoms(formula, atoms);
        atoms.Sort(StringComparer.Ordinal);

        for (var states = 1; states <= maxStates; states++)
        {
            var pairs = states * (states - 1);
            var relationCount = 1 << pairs;

            for (var relationMask = 0; relationMask < relationCount; relationMask++)
            {
                var relative = BuildRelation(states, relationMask);

                if (!IsTransitiveIrreflexive(relative, states))
                {
                    continue;
                }

                var valuationCount = 1 << (states * atoms.Count);

                for (var valuationMask = 0; valuationMask < valuationCount; valuationMask++)
                {
                    for (var world = 0; world < states; world++)
                    {
                        if (!Evaluate(formula, relative, valuationMask, atoms, world))
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    /// <summary>
    /// The diagonal/fixed-point lemma in the finite ascending-Kleene shadow of U9/U26, fixing a
    /// monotone diagonal operation on a two-point lattice.
    /// </summary>
    /// <returns>The least fixed point of the small diagonal functional.</returns>
    public static int DiagonalFixedPoint() =>
        AscendingFixedPoint<int, DiagonalMap, TwoPointLattice>.Fix(default);

    private static bool Evaluate(
        ModalFormula formula,
        bool[,] relation,
        int valuationMask,
        IReadOnlyList<string> atoms,
        int world)
    {
        switch (formula)
        {
            case AtomModal atom:
            {
                var atomIndex = 0;

                for (var index = 0; index < atoms.Count; index++)
                {
                    if (atoms[index] == atom.Name)
                    {
                        atomIndex = index;
                        break;
                    }
                }

                return (valuationMask & (1 << ((world * atoms.Count) + atomIndex))) != 0;
            }
            case NotModal negation:
                return !Evaluate(negation.Inner, relation, valuationMask, atoms, world);
            case AndModal conjunction:
                return Evaluate(conjunction.Left, relation, valuationMask, atoms, world)
                    && Evaluate(conjunction.Right, relation, valuationMask, atoms, world);
            case BoxModal box:
            {
                var states = relation.GetLength(0);

                for (var target = 0; target < states; target++)
                {
                    if (relation[world, target]
                        && !Evaluate(box.Inner, relation, valuationMask, atoms, target))
                    {
                        return false;
                    }
                }

                return true;
            }
            default:
                throw new InvalidOperationException("Unsupported modal formula.");
        }
    }

    private static void CollectAtoms(ModalFormula formula, List<string> atoms)
    {
        switch (formula)
        {
            case AtomModal atom:
                if (!atoms.Contains(atom.Name))
                {
                    atoms.Add(atom.Name);
                }

                break;
            case NotModal negation:
                CollectAtoms(negation.Inner, atoms);
                break;
            case AndModal conjunction:
                CollectAtoms(conjunction.Left, atoms);
                CollectAtoms(conjunction.Right, atoms);
                break;
            case BoxModal box:
                CollectAtoms(box.Inner, atoms);
                break;
        }
    }

    private static bool[,] BuildRelation(int states, int mask)
    {
        var relative = new bool[states, states];
        var bit = 0;

        for (var row = 0; row < states; row++)
        {
            for (var column = 0; column < states; column++)
            {
                if (row == column)
                {
                    continue;
                }

                if ((mask & (1 << bit)) != 0)
                {
                    relative[row, column] = true;
                }

                bit++;
            }
        }

        return relative;
    }

    private static bool IsTransitiveIrreflexive(bool[,] relative, int states)
    {
        for (var first = 0; first < states; first++)
        {
            for (var middle = 0; middle < states; middle++)
            {
                if (!relative[first, middle])
                {
                    continue;
                }

                for (var last = 0; last < states; last++)
                {
                    if (relative[middle, last] && !relative[first, last])
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private readonly struct TwoPointLattice : ICompleteLattice<int>
    {
        public static int Top => 1;

        public static int Bottom => 0;

        public static int Meet(int left, int right) => Math.Min(left, right);

        public static int Join(int left, int right) => Math.Max(left, right);
    }

    private readonly struct DiagonalMap : IMonotoneMap<int>
    {
        public static int Apply(int value) => Math.Min(1, value + 1);
    }
}

/// <summary>Documented GL completeness and incompleteness limits.</summary>
public static class ProvabilityTheorems
{
    /// <summary>Solovay's arithmetical completeness of GL is documented.</summary>
    public const string Solovay = "The modal logic GL is arithmetically complete for provability in arithmetic.";

    /// <summary>Gödel's incompleteness theorem is documented.</summary>
    public const string Godel = "Any consistent recursively axiomatized theory extending arithmetic has an unprovable true sentence.";
}
