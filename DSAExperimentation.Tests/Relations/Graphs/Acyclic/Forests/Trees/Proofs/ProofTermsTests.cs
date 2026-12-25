using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

public sealed class ProofTermsTests
{
    private static readonly SimpleType A = new BaseType("A");
    private static readonly SimpleType B = new BaseType("B");
    private static readonly SimpleType C = new BaseType("C");
    private static readonly Dictionary<string, SimpleType> Nothing = [];

    // λx.λy.λz. x z (y z) is the proof of (A → B → C) → (A → B) → A → C.
    [Fact]
    public void DerivationOf_TheCombinatorS_ProvesItsAxiom()
    {
        var (x, y, z) = (new Variable("x"), new Variable("y"), new Variable("z"));
        var term = new Abstraction("x", To(A, To(B, C)), new Abstraction("y", To(A, B), new Abstraction("z", A, new Application(new Application(x, z), new Application(y, z)))));
        var proof = ProofTerms.DerivationOf(Nothing, term);

        Assert.True(NaturalDeduction.Verify(proof));
        Assert.Equal(ProofTerms.FormulaOf(To(To(A, To(B, C)), To(To(A, B), To(A, C)))), proof[^1].Formula);
        Assert.Equal(["assume", "assume", "assume", "impElim", "impElim", "impElim", "impIntro", "impIntro", "impIntro"], proof.Select(line => line.Rule));
    }

    // Terms with types, among them ones that use a variable twice, not at all, or hide one name by another.
    [Fact]
    public void DerivationOf_RandomTerms_ProvesTheTypeAndReadsBack()
    {
        var random = new Random(77);
        var context = new Dictionary<string, SimpleType> { ["f"] = To(A, To(A, B)), ["g"] = To(B, A), ["a"] = A };
        var (typed, detours) = (0, 0);

        for (var round = 0; round < 20_000; round++)
        {
            var term = RandomTerm(random, 5);

            if (SimplyTypedLambda.Infer(context, term) is not { } type)
            {
                Assert.Throws<ArgumentException>(() => ProofTerms.DerivationOf(context, term));
                continue;
            }

            typed++;
            var derivation = ProofTerms.DerivationOf(context, term);
            var open = NaturalDeduction.OpenAssumptions(derivation);
            var back = ProofTerms.TermOf(derivation);

            Assert.NotNull(open);
            Assert.Equal(type, ProofTerms.TypeOf(derivation[^1].Formula));
            Assert.Equal(Shape(term, []).Replace("f", "?").Replace("g", "?").Replace("a", "?"), Shape(back, []));

            // Reducing the term takes the detours out of the proof and leaves what it proves.
            var direct = ProofTerms.DerivationOf(context, SimplyTypedLambda.Normalize(term));
            Assert.Equal(derivation[^1].Formula, direct[^1].Formula);
            Assert.False(HasDetour(direct));
            detours += HasDetour(derivation) ? 1 : 0;
        }

        Assert.True(typed > 1000 && detours > 50, $"{typed} and {detours}");
    }

    [Fact]
    public void TermOf_LinesThatDoNotFollow_AreRefused() =>
        Assert.Throws<ArgumentException>(() => ProofTerms.TermOf([new("impElim", new PropositionalAtom("A"), [0, 1])]));

    private static bool HasDetour(IReadOnlyList<NaturalDeductionLine> lines) =>
        lines.Any(line => line.Rule == "impElim" && lines[line.Premises[0]].Rule == "impIntro");

    private static FunctionType To(SimpleType from, SimpleType to) => new(from, to);

    // A term without the names of its bound variables: each occurrence says how many abstractions up its own is.
    private static string Shape(LambdaTerm term, List<string> bound) => term switch
    {
        Variable variable => bound.LastIndexOf(variable.Name) is >= 0 and var place ? $"{bound.Count - place}" : variable.Name.StartsWith('x') ? "?" : variable.Name,
        Application application => $"({Shape(application.Function, bound)} {Shape(application.Argument, bound)})",
        Abstraction abstraction => $"[{ProofTerms.FormulaOf(abstraction.ParameterType).GetHashCode()}|{Shape(abstraction.Body, [.. bound, abstraction.Parameter])}]",
        _ => throw new ArgumentException("Unknown term.", nameof(term)),
    };

    private static LambdaTerm RandomTerm(Random random, int depth) => (depth == 0 ? 0 : random.Next(6)) switch
    {
        0 or 1 => new Variable(new[] { "f", "g", "a", "u", "v" }[random.Next(5)]),
        2 or 3 => new Application(RandomTerm(random, depth - 1), RandomTerm(random, depth - 1)),
        _ => new Abstraction(random.Next(2) == 0 ? "u" : "v", random.Next(2) == 0 ? A : B, RandomTerm(random, depth - 1)),
    };
}
