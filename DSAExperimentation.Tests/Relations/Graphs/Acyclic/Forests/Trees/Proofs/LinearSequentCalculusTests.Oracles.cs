using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

// The two oracles. Intuitionistic derivability is truth in every Kripke model, and formulas this small are refuted, when
// they are, on a tree of at most four worlds. Without contraction the premises of every rule are smaller than its
// conclusion, so the textbook rules written down directly decide derivability; with a limited number of contractions they
// find some of the relevant proofs.
public sealed partial class LinearSequentCalculusTests
{
    private const int WorldLimit = 4;

    [Fact]
    public void Derivable_RandomCartesianSequents_AreThoseNoKripkeModelRefutes()
    {
        var random = new Random(Seed);
        for (var round = 0; round < 600; round++)
        {
            var (context, goal) = RandomSequent(random);

            Assert.Equal(
                !HasCountermodel(context, goal),
                LinearSequentCalculus.Derivable(StructuralRules.Cartesian, context, goal));
        }
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(true, false)]
    public void Derivable_RandomSequentsWithoutContraction_AreThoseTheTextbookRulesProve(bool weakening, bool exchange)
    {
        var rules = new StructuralRules(weakening, Contraction: false, exchange);
        var random = new Random(Seed);
        var proved = 0;
        for (var round = 0; round < 600; round++)
        {
            var (context, goal) = RandomSequent(random);
            var expected = new TextbookRules(rules).Prove(context, goal, contractions: 0);
            proved += expected ? 1 : 0;

            Assert.Equal(expected, LinearSequentCalculus.Derivable(rules, context, goal));
        }

        Assert.True(proved > 10);
    }

    // Nothing beyond intuitionistic logic is proved, and no short sequent the textbook rules prove with one contraction is
    // missed. The textbook search is too slow for the longer ones.
    [Fact]
    public void Derivable_RandomRelevantSequents_LieBetweenTextbookProofsAndCartesian()
    {
        var random = new Random(Seed);
        for (var round = 0; round < 200; round++)
        {
            var (context, goal) = RandomSequent(random);
            if (LinearSequentCalculus.Derivable(StructuralRules.Relevant, context, goal))
            {
                Assert.False(HasCountermodel(context, goal));
            }
            else if (context.Length < 3 && !HasCountermodel(context, goal))
            {
                Assert.False(new TextbookRules(StructuralRules.Relevant).Prove(context, goal, contractions: 1));
            }
        }
    }

    private static (LinearFormula[] Context, LinearFormula Goal) RandomSequent(Random random) =>
        ([.. Enumerable.Range(0, random.Next(0, 4)).Select(_ => RandomFormula(random, 2))], RandomFormula(random, 2));

    private static LinearFormula RandomFormula(Random random, int depth) => (depth == 0 ? 0 : random.Next(4)) switch
    {
        0 => random.Next(2) == 0 ? A : B,
        1 => new TensorFormula(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
        _ => new LollipopFormula(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
    };

    private static bool HasCountermodel(LinearFormula[] context, LinearFormula goal) =>
        Enumerable.Range(1, WorldLimit).SelectMany(Trees).Any(parents =>
        {
            int[] persistent = [.. Enumerable.Range(0, 1 << parents.Length).Where(worlds => IsPersistent(worlds, parents))];
            return persistent.Any(forcingA => persistent.Any(forcingB =>
                context.All(formula => (Forced(formula, forcingA, forcingB, parents) & 1) == 1) && (Forced(goal, forcingA, forcingB, parents) & 1) == 0));
        });

    // Trees rooted at world 0, each other world naming an earlier parent.
    private static IEnumerable<int[]> Trees(int worldCount) => worldCount == 1
        ? [[-1]]
        : Trees(worldCount - 1).SelectMany(tree => Enumerable.Range(0, worldCount - 1).Select(parent => (int[])[.. tree, parent]));

    private static bool IsPersistent(int worlds, int[] parents) => Enumerable.Range(1, parents.Length - 1)
        .All(world => ((worlds >> parents[world]) & 1) == 0 || ((worlds >> world) & 1) == 1);

    // The worlds that force a formula, as a bit set. An implication is forced where no world from there on forces the
    // antecedent without the consequent.
    private static int Forced(LinearFormula formula, int forcingA, int forcingB, int[] parents)
    {
        switch (formula)
        {
            case LinearAtom atom:
                return atom.Equals(A) ? forcingA : forcingB;
            case TensorFormula tensor:
                return Forced(tensor.Left, forcingA, forcingB, parents) & Forced(tensor.Right, forcingA, forcingB, parents);
            default:
                var implication = (LollipopFormula)formula;
                var failing = Forced(implication.Antecedent, forcingA, forcingB, parents) & ~Forced(implication.Consequent, forcingA, forcingB, parents);
                for (var world = parents.Length - 1; world > 0; world--)
                {
                    failing |= ((failing >> world) & 1) << parents[world];
                }

                return ~failing & ((1 << parents.Length) - 1);
        }
    }

    private sealed class TextbookRules(StructuralRules rules)
    {
        private readonly Dictionary<string, bool> _answers = [];

        public bool Prove(LinearFormula[] context, LinearFormula goal, int contractions)
        {
            var names = context.Select(formula => formula.ToString());
            var key = $"{contractions}: {string.Join(" , ", rules.Exchange ? names.Order(StringComparer.Ordinal) : names)} |- {goal}";
            if (!_answers.TryGetValue(key, out var proved))
            {
                proved = (context.Contains(goal) && (rules.Weakening || context.Length == 1))
                    || ProveByRightRule(context, goal, contractions)
                    || Enumerable.Range(0, context.Length).Any(index => ProveByLeftRule(context, index, goal, contractions))
                    || (contractions > 0 && context.Any(formula => Prove([.. context, formula], goal, contractions - 1)));
                _answers[key] = proved;
            }

            return proved;
        }

        private bool ProveByRightRule(LinearFormula[] context, LinearFormula goal, int contractions) => goal switch
        {
            LollipopFormula implication => Prove([.. context, implication.Antecedent], implication.Consequent, contractions),
            TensorFormula tensor => Splits(context).Any(split =>
                Prove(split.Left, tensor.Left, contractions) && Prove(split.Right, tensor.Right, contractions)),
            _ => false,
        };

        // Without exchange an argument is a stretch of the context directly to the right of its implication.
        private bool ProveByLeftRule(LinearFormula[] context, int index, LinearFormula goal, int contractions)
        {
            var before = context[..index];
            var after = context[(index + 1)..];
            return context[index] switch
            {
                TensorFormula tensor => Prove([.. before, tensor.Left, tensor.Right, .. after], goal, contractions),
                LollipopFormula implication when rules.Exchange => Splits([.. before, .. after]).Any(split =>
                    Prove(split.Left, implication.Antecedent, contractions)
                    && Prove([.. split.Right, implication.Consequent], goal, contractions)),
                LollipopFormula implication => Splits(after).Any(split =>
                    Prove(split.Left, implication.Antecedent, contractions)
                    && Prove([.. before, implication.Consequent, .. split.Right], goal, contractions)),
                _ => false,
            };
        }

        private IEnumerable<(LinearFormula[] Left, LinearFormula[] Right)> Splits(LinearFormula[] context) => rules.Exchange
            ? Enumerable.Range(0, 1 << context.Length).Select(mask => (
                context.Where((_, index) => ((mask >> index) & 1) == 1).ToArray(),
                context.Where((_, index) => ((mask >> index) & 1) == 0).ToArray()))
            : Enumerable.Range(0, context.Length + 1).Select(length => (context[..length], context[length..]));
    }
}
