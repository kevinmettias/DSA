namespace DSAExperimentation.Domain.Mathematics.Relation.Provability;

// GL, the logic of provability, decided two ways that check each other. Its theorems are the formulas true at every world of
// every finite transitive irreflexive frame (Segerberg), so trying all small frames can refute a formula, and otherwise only says
// that no small one does. The search of ModalDecision settles the question, with Löb's rule for the frames where paths end.
/// <summary>Decides provability logic GL by proof search, and looks for countermodels on small frames.</summary>
public static class GlDecision
{
    /// <summary>Decides whether a formula is a theorem of GL.</summary>
    /// <param name="formula">The modal formula.</param>
    /// <returns>True when GL proves it, which is when every finite transitive irreflexive frame makes it true.</returns>
    public static bool IsTheorem(ModalFormula formula)
    {
        return ModalDecision.IsTheorem(formula, FrameProperties.Transitive | FrameProperties.WellFounded);
    }

    /// <summary>Decides validity on all finite irreflexive transitive Kripke frames up to a state bound.</summary>
    /// <param name="formula">The modal formula.</param>
    /// <param name="maxStates">The finite frame size bound.</param>
    /// <returns>True when no countermodel of size at most maxStates exists.</returns>
    /// <exception cref="ArgumentException">There are too many atoms or states to try every frame and valuation.</exception>
    public static bool IsValid(ModalFormula formula, int maxStates = 3)
    {
        ArgumentNullException.ThrowIfNull(formula);
        var atoms = formula.Atoms();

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

                int[][] accessibility = [.. Enumerable.Range(0, states).Select(world =>
                    Enumerable.Range(0, states).Where(target => relation[world, target]).ToArray())];
                var valuationCount = 1L << (states * atoms.Count);

                for (var valuation = 0L; valuation < valuationCount; valuation++)
                {
                    if (!KripkeValidity.ModelOf(accessibility, atoms, valuation).IsValid(formula))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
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
