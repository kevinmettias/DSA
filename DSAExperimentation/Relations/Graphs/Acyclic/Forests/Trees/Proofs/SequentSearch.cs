namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

// Every rule for a connective can be read backwards: its conclusion holds exactly when all its premises do. So any compound
// formula may be taken apart first, and when only atoms are left the sequent holds exactly when one is on both sides; if none
// is, making the atoms on the left true and the others false is a counterexample. No cut is ever needed.
/// <summary>Finds proofs in the classical sequent calculus.</summary>
public static class SequentSearch
{
    /// <summary>Proves a sequent or finds that it does not hold.</summary>
    /// <param name="sequent">The sequent.</param>
    /// <returns>A proof without cuts, or null when some choice of truth values refutes the sequent.</returns>
    public static SequentProof? Prove(Sequent sequent)
    {
        ArgumentNullException.ThrowIfNull(sequent);

        if (sequent.Antecedents.FirstOrDefault(sequent.Succedents.Contains) is { } shared)
        {
            return new(SequentRule.Identity, shared, sequent);
        }

        foreach (var (formula, isOnTheLeft) in sequent.Antecedents.Select(formula => (formula, true)).Concat(sequent.Succedents.Select(formula => (formula, false))))
        {
            if (SequentRules.RuleFor(formula, isOnTheLeft) is not { } rule)
            {
                continue;
            }

            var rest = new Sequent(
                isOnTheLeft ? sequent.Antecedents.Remove(formula) : sequent.Antecedents,
                isOnTheLeft ? sequent.Succedents : sequent.Succedents.Remove(formula));
            var premises = new List<SequentProof>();

            foreach (var (left, right) in SequentRules.Additions(rule, formula)!)
            {
                if (Prove(rest.With(left, right)) is not { } premise)
                {
                    return null;
                }

                premises.Add(premise);
            }

            return new(rule, formula, sequent, premises);
        }

        return null;
    }
}
