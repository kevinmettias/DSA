using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Domain.Mathematics.Relation.Provability;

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
