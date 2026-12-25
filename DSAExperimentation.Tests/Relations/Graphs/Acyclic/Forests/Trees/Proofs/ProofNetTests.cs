using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

public sealed class ProofNetTests
{
    private static readonly MultiplicativeFormula A = new MultiplicativeLiteral("A");
    private static readonly MultiplicativeFormula NotA = new MultiplicativeLiteral("A", IsNegated: true);

    // A ⅋ ¬A is provable and A ⊗ ¬A is not, though both have the one possible link.
    [Fact]
    public void IsProof_ExcludedMiddle_OnlyWithPar()
    {
        Assert.True(ProofNet.IsProof([new MultiplicativePar(A, NotA)], [1, 0]));
        Assert.False(ProofNet.IsProof([new MultiplicativeTensor(A, NotA)], [1, 0]));
        Assert.True(ProofNet.IsProof([A, NotA], [1, 0]));
        Assert.False(ProofNet.IsProof([A, A], [1, 0]));
        Assert.False(ProofNet.IsProof([A, NotA], [0, 1]));
        Assert.False(ProofNet.IsProof([], []));
        Assert.Null(ProofNet.Find([A]));
    }

    // The criterion as Danos and Regnier state it: each way to keep one edge of every ⅋ leaves a tree.
    [Fact]
    public void IsProof_RandomLinks_IsWhetherEverySwitchingIsATree()
    {
        var random = new Random(89);
        var (right, wrong) = (0, 0);

        for (var round = 0; round < 6000; round++)
        {
            var pairs = random.Next(1, 5);
            var order = Enumerable.Range(0, 2 * pairs).ToArray();
            random.Shuffle(order);
            var partners = new int[order.Length];
            var literals = new MultiplicativeFormula[order.Length];

            for (var pair = 0; pair < pairs; pair++)
            {
                var (first, second) = (order[2 * pair], order[(2 * pair) + 1]);
                (partners[first], partners[second]) = (second, first);
                (literals[first], literals[second]) = (new MultiplicativeLiteral($"{pair % 2}"), new MultiplicativeLiteral($"{pair % 2}", true));
            }

            // Neighbours are joined until one or two formulas are left.
            var conclusions = literals.ToList();
            for (var left = random.Next(1, 3); conclusions.Count > left;)
            {
                var place = random.Next(conclusions.Count - 1);
                conclusions[place] = random.Next(5) < 3 ? new MultiplicativePar(conclusions[place], conclusions[place + 1]) : new MultiplicativeTensor(conclusions[place], conclusions[place + 1]);
                conclusions.RemoveAt(place + 1);
            }

            var expected = EverySwitchingIsATree(conclusions, partners);
            Assert.Equal(expected, ProofNet.IsProof(conclusions, partners));
            (right, wrong) = expected ? (right + 1, wrong) : (right, wrong + 1);
        }

        Assert.True(right > 300 && wrong > 300, $"{right} and {wrong}");
    }

    // A linear sequent has a proof exactly when the negated hypotheses and the goal have a net.
    [Fact]
    public void Find_RandomSequents_ExistsExactlyWhenTheSequentIsDerivable()
    {
        var random = new Random(90);
        var derivable = 0;

        for (var round = 0; round < 4000; round++)
        {
            LinearFormula[] context = [.. Enumerable.Range(0, random.Next(0, 3)).Select(_ => RandomFormula(random, 2))];
            var goal = RandomFormula(random, 3);
            MultiplicativeFormula[] conclusions = [.. context.Select(hypothesis => ProofNet.Of(hypothesis, isNegated: true)), ProofNet.Of(goal)];
            var expected = LinearSequentCalculus.Derivable(StructuralRules.Linear, context, goal);
            var net = ProofNet.Find(conclusions);

            Assert.Equal(expected, net is not null);
            Assert.True(net is null || ProofNet.IsProof(conclusions, net));
            derivable += expected ? 1 : 0;
        }

        Assert.True(derivable > 100, $"{derivable}");
    }

    private static LinearFormula RandomFormula(Random random, int depth) => (depth == 0 ? 0 : random.Next(4)) switch
    {
        0 => new LinearAtom(random.Next(3) == 0 ? "B" : "A"),
        1 => new TensorFormula(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
        _ => new LollipopFormula(RandomFormula(random, depth - 1), RandomFormula(random, depth - 1)),
    };

    private static bool EverySwitchingIsATree(List<MultiplicativeFormula> conclusions, int[] partners)
    {
        var (nodes, literals) = (0, new List<int>());
        var (edges, choices) = (new List<(int, int)>(), new List<((int, int) Left, (int, int) Right)>());

        int Add(MultiplicativeFormula formula)
        {
            var node = nodes++;
            switch (formula)
            {
                case MultiplicativeTensor tensor:
                    edges.AddRange([(node, Add(tensor.Left)), (node, Add(tensor.Right))]);
                    break;
                case MultiplicativePar par:
                    choices.Add(((node, Add(par.Left)), (node, Add(par.Right))));
                    break;
                default:
                    literals.Add(node);
                    break;
            }

            return node;
        }

        conclusions.ForEach(conclusion => Add(conclusion));
        edges.AddRange(Enumerable.Range(0, partners.Length).Where(literal => literal < partners[literal]).Select(literal => (literals[literal], literals[partners[literal]])));

        return Enumerable.Range(0, 1 << choices.Count).All(switching =>
        {
            (int From, int To)[] kept = [.. edges, .. choices.Select((choice, index) => ((switching >> index) & 1) == 0 ? choice.Left : choice.Right)];
            var reached = new HashSet<int> { 0 };
            while (kept.FirstOrDefault(edge => reached.Contains(edge.From) != reached.Contains(edge.To), (From: -1, To: -1)) is { From: >= 0 } next)
            {
                reached.UnionWith([next.From, next.To]);
            }

            return kept.Length == nodes - 1 && reached.Count == nodes;
        });
    }
}
