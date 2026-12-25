using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Proofs;

// The substructural rule spectrum: the resource cases, the combinator axioms each logic is known by, and random sequents
// against oracles that are not proof searches in the library (LinearSequentCalculusTests.Oracles.cs).
public sealed partial class LinearSequentCalculusTests
{
    private const int Seed = 20261223;
    private static readonly LinearFormula A = new LinearAtom("A");
    private static readonly LinearFormula B = new LinearAtom("B");
    private static readonly LinearFormula C = new LinearAtom("C");

    [Fact]
    public void SequentCalculus_SeparatesStructuralRulesByResourceUse()
    {
        var a = new LinearAtom("A");
        var b = new LinearAtom("B");
        var tensorAA = new TensorFormula(a, a);
        var tensorAB = new TensorFormula(a, b);
        var tensorBA = new TensorFormula(b, a);
        var implication = new LollipopFormula(a, tensorAA);

        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Linear, [a], a));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Linear, [a, a], a));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Affine, [a, a], a));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Linear, [a], tensorAA));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Affine, [a], tensorAA));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Relevant, [a], tensorAA));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Cartesian, [], implication));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Linear, [tensorAB], tensorBA));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Ordered, [tensorAB], tensorBA));
    }

    // Relevant logic uses a hypothesis as often as it likes, but every hypothesis at least once, repeated ones included.
    [Fact]
    public void Derivable_RelevantHypotheses_MustAllBeUsed()
    {
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Relevant, [A, B], A));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Relevant, [A, A], A));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Relevant, [A, Implies(A, Implies(A, B))], B));
    }

    [Fact]
    public void Derivable_ModusPonens_NeedsItsArgument()
    {
        StructuralRules[] logics =
        [
            StructuralRules.Cartesian, StructuralRules.Affine, StructuralRules.Relevant, StructuralRules.Linear, StructuralRules.Ordered,
        ];

        Assert.All(logics, rules => Assert.False(LinearSequentCalculus.Derivable(rules, [Implies(A, B)], B)));
        Assert.All(logics, rules => Assert.True(LinearSequentCalculus.Derivable(rules, [Implies(A, B), A], B)));
        Assert.All(
            logics.Where(rules => rules.Exchange),
            rules => Assert.True(LinearSequentCalculus.Derivable(rules, [A, Implies(A, B)], B)));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Ordered, [A, Implies(A, B)], B));
    }

    // Linear implication is BCI, affine BCK, relevant BCIW, and intuitionistic all of them (Restall, "An Introduction to
    // Substructural Logics", 2000, chapter 2); without exchange B and I stay and C goes.
    [Fact]
    public void Derivable_CombinatorAxioms_AreTheOnesEachLogicIsKnownBy()
    {
        var identity = Implies(A, A);
        var composition = Implies(Implies(B, C), Implies(Implies(A, B), Implies(A, C)));
        var exchange = Implies(Implies(A, Implies(B, C)), Implies(B, Implies(A, C)));
        var weakening = Implies(A, Implies(B, A));
        var contraction = Implies(Implies(A, Implies(A, B)), Implies(A, B));

        AssertTheorems(StructuralRules.Ordered, [identity, composition], [exchange, weakening, contraction]);
        AssertTheorems(StructuralRules.Linear, [identity, composition, exchange], [weakening, contraction]);
        AssertTheorems(StructuralRules.Affine, [identity, composition, exchange, weakening], [contraction]);
        AssertTheorems(StructuralRules.Relevant, [identity, composition, exchange, contraction], [weakening]);
        AssertTheorems(StructuralRules.Cartesian, [identity, composition, exchange, weakening, contraction], [B]);
    }

    // Peirce's law is classically valid and not intuitionistically.
    [Fact]
    public void Derivable_PeircesLaw_IsNoTheoremOfAnyOfThem()
    {
        AssertTheorems(StructuralRules.Cartesian, [], [Implies(Implies(Implies(A, B), A), A)]);
    }

    [Fact]
    public void Derivable_ContractionWithoutExchange_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => LinearSequentCalculus.Derivable(new StructuralRules(false, true, false), [A], A));
    }

    private static LollipopFormula Implies(LinearFormula antecedent, LinearFormula consequent) => new(antecedent, consequent);

    private static void AssertTheorems(StructuralRules rules, LinearFormula[] theorems, LinearFormula[] others)
    {
        Assert.All(theorems, theorem => Assert.True(LinearSequentCalculus.Derivable(rules, [], theorem)));
        Assert.All(others, formula => Assert.False(LinearSequentCalculus.Derivable(rules, [], formula)));
    }
}
