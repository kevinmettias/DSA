using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

// Cutting on A proves a sequent from a proof of A and a proof that uses A: it is how a lemma is used. Gentzen (1935) showed
// that every cut can be taken out, so that a sequent has a proof made of nothing but parts of its own formulas, and that no
// proof ends in the empty sequent. A cut of two proofs without cuts is moved up, into the premises of the proof whose last
// rule is not about A. When both last rules are about A, one proves it from parts that the other uses, and cuts on those parts
// take its place. Moving up makes the proofs shorter and the last step makes the formula smaller, so this comes to an end; the
// proof can grow more than exponentially on the way.
//
// Meanwhile a proof keeps in its conclusion only the formulas that it uses. A cut on a formula that one side does not use is
// then done at once, by the other side being superfluous.
/// <summary>Turns proofs with cuts into proofs without.</summary>
public static class CutElimination
{
    /// <summary>Takes all cuts out of a proof.</summary>
    /// <param name="proof">A proof.</param>
    /// <returns>A proof of the same sequent without cuts.</returns>
    /// <exception cref="ArgumentException">The tree is not a proof.</exception>
    public static SequentProof Of(SequentProof proof) => ProofChecker.Check(proof)
        ? Eliminate(proof) with { Conclusion = proof.Conclusion }
        : throw new ArgumentException("The tree does not prove its conclusion.", nameof(proof));

    private static SequentProof Eliminate(SequentProof proof)
    {
        SequentProof[] premises = [.. proof.Premises.Select(Eliminate)];
        return proof.Rule == SequentRule.Cut ? Join(premises[0], premises[1], proof.Formula) : Conclude(proof.Rule, proof.Formula, premises);
    }

    // The proof whose last step is a rule, without the formulas that no premise uses. When some premise uses none of what
    // the rule adds, the step is not needed.
    private static SequentProof Conclude(SequentRule rule, BooleanFormula formula, SequentProof[] premises)
    {
        if (rule == SequentRule.Identity)
        {
            return new(rule, formula, new([formula], [formula]));
        }

        var isOnTheLeft = SequentRules.RuleFor(formula, true) == rule;
        var conclusion = new Sequent(isOnTheLeft ? [formula] : [], isOnTheLeft ? [] : [formula]);

        foreach (var ((left, right), premise) in SequentRules.Additions(rule, formula)!.Zip(premises))
        {
            if (!left.Any(premise.Conclusion.Antecedents.Contains) && !right.Any(premise.Conclusion.Succedents.Contains))
            {
                return premise;
            }

            conclusion = conclusion.With(premise.Conclusion.Antecedents.Except(left), premise.Conclusion.Succedents.Except(right));
        }

        return new(rule, formula, conclusion, premises);
    }

    // Everything on either side of the two conclusions may stay, but for the cut formula where the first proof has it on the
    // right and the second on the left.
    private static SequentProof Join(SequentProof proving, SequentProof spending, BooleanFormula cut)
    {
        if (!proving.Conclusion.Succedents.Contains(cut))
        {
            return proving;
        }

        if (!spending.Conclusion.Antecedents.Contains(cut) || proving.Rule == SequentRule.Identity)
        {
            return spending;
        }

        if (spending.Rule == SequentRule.Identity)
        {
            return proving;
        }

        if (proving.Formula != cut || proving.Rule != SequentRules.RuleFor(cut, false))
        {
            return Conclude(proving.Rule, proving.Formula, Proving());
        }

        if (spending.Formula != cut || spending.Rule != SequentRules.RuleFor(cut, true))
        {
            return Conclude(spending.Rule, spending.Formula, Spending());
        }

        // The premises may still have the formula from before it was proved or used, so it is cut from them first.
        var (made, spent) = (Proving(), Spending());
        return cut switch
        {
            BooleanNot(var inner) => Join(spent[0], made[0], inner),
            BooleanAnd(var left, var right) => Join(made[1], Join(made[0], spent[0], left), right),
            BooleanOr(var left, var right) => Join(Join(made[0], spent[0], left), spent[1], right),
            BooleanImply(var left, var right) => Join(Join(spent[0], made[0], left), spent[1], right),
            _ => throw new InvalidOperationException("No rule is about an atom."),
        };

        // A premise that has the formula because its rule adds it keeps it, as the rule also takes it away.
        SequentProof[] Proving() =>
        [
            .. SequentRules.Additions(proving.Rule, proving.Formula)!.Zip(proving.Premises, (added, premise) =>
                added.Right.Contains(cut) ? premise : Join(premise, spending, cut)),
        ];

        SequentProof[] Spending() =>
        [
            .. SequentRules.Additions(spending.Rule, spending.Formula)!.Zip(spending.Premises, (added, premise) =>
                added.Left.Contains(cut) ? premise : Join(proving, premise, cut)),
        ];
    }
}
