namespace DSAExperimentation.Domain.Mathematics.Relation.Provability;

// GL, the logic of provability, decided two ways that check each other. Its theorems are the formulas true at
// every world of every finite transitive irreflexive frame (Segerberg), so a search through small frames
// refutes a formula by finding a countermodel, and can only say that none is small. A search for a proof
// settles the question: a sequent of assumptions and goals is broken up until only atoms and boxes are left,
// and then one boxed goal □A is proved by proving A from the boxed assumptions, from what they box, and from
// □A itself, which is Löb's rule. Each such step adds a box the assumptions did not have, and the boxes are
// subformulas of the question, so the search ends.
/// <summary>Decides provability logic GL by proof search, and looks for countermodels on small frames.</summary>
public static class GlDecision
{
    /// <summary>Decides whether a formula is a theorem of GL.</summary>
    /// <param name="formula">The modal formula.</param>
    /// <returns>True when GL proves it, which is when every finite transitive irreflexive frame makes it true.</returns>
    public static bool IsTheorem(ModalFormula formula)
    {
        ArgumentNullException.ThrowIfNull(formula);
        return Proves(new Stack<(ModalFormula, bool)>([(formula, false)]), [], []);
    }

    /// <summary>Decides validity on all finite irreflexive transitive Kripke frames up to a state bound.</summary>
    /// <param name="formula">The modal formula.</param>
    /// <param name="maxStates">The finite frame size bound.</param>
    /// <returns>True when no countermodel of size at most maxStates exists.</returns>
    /// <exception cref="ArgumentException">There are too many atoms or states to try every frame and valuation.</exception>
    public static bool IsValid(ModalFormula formula, int maxStates = 3)
    {
        ArgumentNullException.ThrowIfNull(formula);
        var atoms = new List<string>();
        CollectAtoms(formula, atoms);
        atoms.Sort(StringComparer.Ordinal);

        if ((long)maxStates * atoms.Count > 62 || (long)maxStates * (maxStates - 1) / 2 > 62)
        {
            throw new ArgumentException("There are too many atoms or states to try every frame and valuation.");
        }

        for (var states = 1; states <= maxStates; states++)
        {
            var relationCount = 1L << (states * (states - 1) / 2);

            for (var relationMask = 0L; relationMask < relationCount; relationMask++)
            {
                var relation = BuildRelation(states, relationMask);

                if (!IsTransitive(relation, states))
                {
                    continue;
                }

                var valuationCount = 1L << (states * atoms.Count);

                for (var valuationMask = 0L; valuationMask < valuationCount; valuationMask++)
                {
                    for (var world = 0; world < states; world++)
                    {
                        if (!Evaluate(formula, relation, valuationMask, atoms, world))
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    private static bool Proves(
        Stack<(ModalFormula Formula, bool IsAssumed)> pending,
        HashSet<ModalFormula> assumed,
        HashSet<ModalFormula> goals)
    {
        while (pending.TryPop(out var next))
        {
            switch (next.Formula)
            {
                case TrueModal when next.IsAssumed:
                    break;
                case TrueModal:
                    return true;
                case NotModal negation:
                    pending.Push((negation.Inner, !next.IsAssumed));
                    break;
                case AndModal conjunction when next.IsAssumed:
                    pending.Push((conjunction.Left, true));
                    pending.Push((conjunction.Right, true));
                    break;
                case AndModal conjunction:
                    return ProvesWith(conjunction.Left) && ProvesWith(conjunction.Right);
                default:
                    if ((next.IsAssumed ? goals : assumed).Contains(next.Formula))
                    {
                        return true;
                    }

                    (next.IsAssumed ? assumed : goals).Add(next.Formula);
                    break;
            }
        }

        return goals.OfType<BoxModal>().Any(goal => ProvesUnderTheBox(goal, assumed));

        bool ProvesWith(ModalFormula goal) =>
            Proves(new Stack<(ModalFormula, bool)>(pending.Reverse().Append((goal, false))), [.. assumed], [.. goals]);
    }

    private static bool ProvesUnderTheBox(BoxModal goal, HashSet<ModalFormula> assumed)
    {
        var pending = new Stack<(ModalFormula, bool)>([(goal, true), (goal.Inner, false)]);

        foreach (var box in assumed.OfType<BoxModal>())
        {
            pending.Push((box, true));
            pending.Push((box.Inner, true));
        }

        return Proves(pending, [], []);
    }

    private static bool Evaluate(
        ModalFormula formula,
        bool[,] relation,
        long valuationMask,
        List<string> atoms,
        int world)
    {
        switch (formula)
        {
            case TrueModal:
                return true;
            case AtomModal atom:
                return (valuationMask & (1L << ((world * atoms.Count) + atoms.IndexOf(atom.Name)))) != 0;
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

    // A finite transitive irreflexive relation can have its worlds numbered so that it only leads upwards, and
    // every valuation is tried, so the numbering loses nothing: one bit for each pair of a lower and a higher world.
    private static bool[,] BuildRelation(int states, long mask)
    {
        var relation = new bool[states, states];
        var bit = 0;

        for (var row = 0; row < states; row++)
        {
            for (var column = row + 1; column < states; column++)
            {
                relation[row, column] = (mask & (1L << bit)) != 0;
                bit++;
            }
        }

        return relation;
    }

    private static bool IsTransitive(bool[,] relation, int states)
    {
        for (var first = 0; first < states; first++)
        {
            for (var middle = first + 1; middle < states; middle++)
            {
                if (!relation[first, middle])
                {
                    continue;
                }

                for (var last = middle + 1; last < states; last++)
                {
                    if (relation[middle, last] && !relation[first, last])
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
}
