namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

// The rules for ⊗ on the left and ⊸ on the right lose nothing, so a sequent is first brought to the form they leave:
// atoms and implications proving an atom or a tensor. Two rules remain to choose between, and weakening and contraction
// are not among them. Weakening waits for the axiom, which ignores what is left over. Contraction happens where a rule
// deals the context out to its two premises, by dealing a formula to both. Dealing one copy to each is enough, because a
// premise that needs two copies of a formula has a proof no longer from the contracted one (Curry's lemma).
//
// That lemma also ends the search. A premise that contracts to a sequent already on its branch can be proved no sooner
// than that one, so it is not tried, and Kripke's lemma says such a branch is finite ("The problem of entailment",
// 1959; Dunn and Restall, "Relevance logic", 2002, section 4).
/// <summary>Sequent proof search for linear, affine, relevant, Cartesian and ordered logic over ⊗ and ⊸.</summary>
public static partial class LinearSequentCalculus
{
    /// <summary>
    /// Decides derivability of a sequent under the given structural rules. The time is exponential in the size of the
    /// sequent, and with contraction but no weakening it has no elementary bound.
    /// </summary>
    /// <param name="rules">The structural rules. Contraction needs exchange; without it derivability is undecidable.</param>
    /// <param name="context">The hypotheses as an ordered resource list.</param>
    /// <param name="conclusion">The goal formula.</param>
    /// <returns>True when a derivation exists.</returns>
    /// <exception cref="ArgumentException">The rules have contraction and not exchange.</exception>
    public static bool Derivable(
        StructuralRules rules, IReadOnlyList<LinearFormula> context, LinearFormula conclusion)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(conclusion);
        if (rules is { Contraction: true, Exchange: false })
        {
            throw new ArgumentException("Contraction is decided only together with exchange.", nameof(rules));
        }

        return new ProofSearch(rules).Proves(context, conclusion, leansOn: []);
    }

    private readonly record struct Sequent(LinearFormula[] Context, LinearFormula Goal, string Key)
    {
        // Whether contracting this sequent's context gives the other's: the same formulas, each at least as often.
        public bool ContractsTo(Sequent other)
        {
            var context = Context;
            return Goal.Equals(other.Goal)
                && context.All(other.Context.Contains)
                && other.Context.All(formula => context.Count(formula.Equals) >= other.Context.Count(formula.Equals));
        }
    }

    private sealed class ProofSearch(StructuralRules rules)
    {
        private readonly Dictionary<LinearFormula, int> _numbers = [];
        private readonly Dictionary<string, bool> _settled = new(StringComparer.Ordinal);
        private readonly Dictionary<string, HashSet<int>> _leaning = new(StringComparer.Ordinal);
        private readonly List<Sequent> _branch = [];
        private readonly List<Sequent> _refuted = [];

        // Under weakening and contraction together only the presence of a formula matters.
        private bool IsSetLike => rules is { Weakening: true, Contraction: true };

        // A premise may fail only because it repeats a sequent further down the branch. Such a failure holds for as long
        // as the sequents it leans on stay on the branch, so it is kept until one of them leaves; leaning on none,
        // it is settled. Every branch position a failure leans on goes into leansOn.
        public bool Proves(IReadOnlyList<LinearFormula> context, LinearFormula goal, HashSet<int> leansOn)
        {
            var sequent = Normalize(context, goal);
            if (IsAxiom(sequent))
            {
                return true;
            }

            if (_settled.TryGetValue(sequent.Key, out var known))
            {
                return known;
            }

            if (rules.Contraction && _refuted.Any(sequent.ContractsTo))
            {
                return false;
            }

            if (_leaning.TryGetValue(sequent.Key, out var positions))
            {
                leansOn.UnionWith(positions);
                return false;
            }

            var repeated = rules.Contraction ? _branch.FindLastIndex(sequent.ContractsTo) : -1;
            if (repeated >= 0)
            {
                leansOn.Add(repeated);
                return false;
            }

            return Expand(sequent, leansOn);
        }

        private Sequent Normalize(IReadOnlyList<LinearFormula> context, LinearFormula goal)
        {
            var hypotheses = new List<LinearFormula>();
            foreach (var formula in context)
            {
                AddParts(formula, hypotheses);
            }

            while (goal is LollipopFormula implication)
            {
                AddParts(implication.Antecedent, hypotheses);
                goal = implication.Consequent;
            }

            if (rules.Exchange)
            {
                hypotheses.Sort((left, right) => Number(left).CompareTo(Number(right)));
            }

            LinearFormula[] normal = IsSetLike ? [.. hypotheses.Distinct()] : [.. hypotheses];
            return new Sequent(normal, goal, $"{string.Join(',', normal.Select(Number))}|{Number(goal)}");
        }

        private static void AddParts(LinearFormula formula, List<LinearFormula> parts)
        {
            if (formula is TensorFormula tensor)
            {
                AddParts(tensor.Left, parts);
                AddParts(tensor.Right, parts);
            }
            else
            {
                parts.Add(formula);
            }
        }

        private int Number(LinearFormula formula)
        {
            _numbers.TryAdd(formula, _numbers.Count);
            return _numbers[formula];
        }

        private bool IsAxiom(Sequent sequent) => sequent.Goal is LinearAtom
            && (rules.Weakening ? sequent.Context.Contains(sequent.Goal) : sequent.Context is [var only] && only.Equals(sequent.Goal));

        private bool Expand(Sequent sequent, HashSet<int> leansOn)
        {
            var depth = _branch.Count;
            var own = new HashSet<int>();
            _branch.Add(sequent);
            var proved = !IsRefutedByAModel(sequent) && (ProvesTensor(sequent, own) || AppliesImplication(sequent, own));
            _branch.RemoveAt(depth);
            foreach (var (key, _) in _leaning.Where(failure => failure.Value.Contains(depth)).ToArray())
            {
                _leaning.Remove(key);
            }

            own.Remove(depth);
            if (proved || own.Count == 0)
            {
                _settled[sequent.Key] = proved;
                if (!proved)
                {
                    _refuted.Add(sequent);
                }
            }
            else
            {
                _leaning[sequent.Key] = own;
                leansOn.UnionWith(own);
            }

            return proved;
        }

        // The other logics search fast without a model. In relevant logic the branches are finite but can be very long.
        private bool IsRefutedByAModel(Sequent sequent) =>
            rules is { Contraction: true, Weakening: false } && SemilatticeModel.Refutes(sequent.Context, sequent.Goal);

        private bool ProvesTensor(Sequent sequent, HashSet<int> leansOn)
        {
            if (sequent.Goal is not TensorFormula tensor)
            {
                return false;
            }

            var deals = rules.Exchange ? Deals(sequent.Context, principal: null) : Cuts(sequent.Context);
            foreach (var (left, right) in deals)
            {
                if (Proves(left, tensor.Left, leansOn) && Proves(right, tensor.Right, leansOn))
                {
                    return true;
                }
            }

            return false;
        }

        private bool AppliesImplication(Sequent sequent, HashSet<int> leansOn)
        {
            for (var index = 0; index < sequent.Context.Length; index++)
            {
                if (sequent.Context[index] is not LollipopFormula implication)
                {
                    continue;
                }

                foreach (var (argument, remaining) in Applications(sequent.Context, index, implication))
                {
                    if (Proves(argument, implication.Antecedent, leansOn) && Proves(remaining, sequent.Goal, leansOn))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // What proves the antecedent, and what is left with the consequent in the implication's place. Without exchange
        // the argument stands directly to the right of the implication, where the right rule would have put it.
        private IEnumerable<(LinearFormula[] Argument, LinearFormula[] Remaining)> Applications(
            LinearFormula[] context, int index, LollipopFormula implication)
        {
            if (rules.Exchange)
            {
                return Deals(context, implication).Select(deal => (deal.Left, (LinearFormula[])[.. deal.Right, implication.Consequent]));
            }

            return Cuts(context[(index + 1)..])
                .Select(cut => (cut.Left, (LinearFormula[])[.. context[..index], implication.Consequent, .. cut.Right]));
        }

        private static IEnumerable<(LinearFormula[] Left, LinearFormula[] Right)> Cuts(LinearFormula[] context) =>
            Enumerable.Range(0, context.Length + 1).Select(length => (context[..length], context[length..]));

        // Every way to hand the context to two premises, one copy of the principal formula having been used up.
        private IEnumerable<(LinearFormula[] Left, LinearFormula[] Right)> Deals(LinearFormula[] context, LinearFormula? principal)
        {
            if (IsSetLike)
            {
                return [(context, context)];
            }

            IEnumerable<(LinearFormula[] Left, LinearFormula[] Right)> deals = [([], [])];
            foreach (var copies in context.GroupBy(formula => formula))
            {
                var shares = Shares(copies.Count() - (copies.Key.Equals(principal) ? 1 : 0)).ToArray();
                deals = deals.SelectMany(deal => shares.Select(share => (
                    (LinearFormula[])[.. deal.Left, .. Enumerable.Repeat(copies.Key, share.Left)],
                    (LinearFormula[])[.. deal.Right, .. Enumerable.Repeat(copies.Key, share.Right)])));
            }

            return deals;
        }

        private IEnumerable<(int Left, int Right)> Shares(int copies)
        {
            for (var left = 0; left <= copies; left++)
            {
                yield return (left, copies - left);
            }

            if (!rules.Contraction)
            {
                yield break;
            }

            if (copies == 0)
            {
                yield return (0, 1);
                yield return (1, 0);
            }

            if (copies <= 1)
            {
                yield return (1, 1);
            }
        }
    }
}
