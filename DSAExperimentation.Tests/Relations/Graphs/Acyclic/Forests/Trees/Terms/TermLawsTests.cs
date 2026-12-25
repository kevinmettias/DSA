using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;
using DSAExperimentation.Relations.Graphs.Frames;
using DSAExperimentation.Relations.Structures;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using Xunit.Sdk;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// The laws on every generated family, on terms that between them have a node of every case.
public sealed class TermLawsTests
{
    [Fact]
    public void Lambda_KeepsTheLaws() => TermLaws.AssertAll(AllTerms.Lambda(3));

    [Fact]
    public void PolyType_KeepsTheLaws() => TermLaws.AssertAll(AllTerms.Poly(3));

    [Fact]
    public void Dependent_KeepsTheLaws() => TermLaws.AssertAll(AllTerms.Dependent(3));

    [Fact]
    public void PolyTerm_KeepsTheLaws()
    {
        PolyTerm variable = new PolyVar("x");
        PolyTerm identity = new PolyTypeAbs("X", new PolyAbs("x", new PolyVariable("X"), variable));
        TermLaws.AssertAll<PolyTerm>([variable, identity, new PolyTypeApp(identity, new PolyConstant("Int")), new PolyApp(identity, variable)]);
    }

    [Fact]
    public void HindleyMilner_KeepsTheLaws()
    {
        HmTerm variable = new HmVar("x");
        HmTerm lambda = new HmLambda("x", variable);
        TermLaws.AssertAll<HmTerm>([variable, lambda, new HmApply(lambda, variable), new HmLet("x", lambda, variable)]);
        HmType number = new HmVariable(0);
        HmType constant = new HmConstant("Int");
        TermLaws.AssertAll<HmType>([number, constant, new HmFunction(number, constant)]);
    }

    [Fact]
    public void Formulas_KeepTheLaws()
    {
        var (a, b) = (BooleanFormula.Atom("a"), BooleanFormula.Atom("b"));
        TermLaws.AssertAll<BooleanFormula>([a, b, BooleanFormula.Not(a), BooleanFormula.And(a, b), BooleanFormula.Or(a, b), BooleanFormula.Imply(a, b)]);
        var (p, q) = (ModalFormula.Atom("p"), ModalFormula.True);
        TermLaws.AssertAll<ModalFormula>([p, q, ModalFormula.Not(p), ModalFormula.And(p, q), ModalFormula.Box(p)]);
        DynamicFormula atom = new DynamicAtom("p");
        DynamicFormula negation = new DynamicNot(atom);
        TermLaws.AssertAll<DynamicFormula>([atom, negation, new DynamicAnd(atom, negation), new DynamicBox(new StepProgram("s"), atom)]);
        Concept concept = new AtomicConcept("C");
        Concept top = new TopConcept();
        TermLaws.AssertAll<Concept>(
        [
            concept, top, new BottomConcept(), new NotConcept(top), new AndConcept(concept, top), new OrConcept(top, concept),
            new ExistsConcept("r", concept), new ForallConcept("r", top),
        ]);
    }

    [Fact]
    public void Arithmetic_KeepsTheLaws() => TermLaws.AssertAll<ArithmeticExpression>(
        [ArithmeticFormulas.X, ArithmeticFormulas.Number(2), .. ArithmeticFormulas.WithOperations(1, ArithmeticFormulas.X, ArithmeticFormulas.Number(2))]);

    // A description that hands out the parts the wrong way round, and puts them back the wrong way round, so that it agrees
    // with itself.
    [Fact]
    public void Laws_AFamilyWithItsPartsInTheWrongOrder_Fails()
    {
        Crossed left = new CrossedLeaf();
        Crossed right = new CrossedLeaf();

        TermLaws.AssertAll([left, right]);
        Assert.ThrowsAny<XunitException>(() => TermLaws.AssertAll([left, right, new CrossedPair(left, right)]));
    }

    private abstract record Crossed : ITerm<Crossed>
    {
        int ITerm<Crossed>.PartCount => this is CrossedPair ? 2 : 0;

        Crossed ITerm<Crossed>.Part(int index) => this is CrossedPair pair
            ? index == 0 ? pair.Right : pair.Left
            : throw new ArgumentOutOfRangeException(nameof(index));

        Crossed ITerm<Crossed>.WithParts(ReadOnlySpan<Crossed> parts) => this is CrossedPair ? new CrossedPair(parts[1], parts[0]) : this;

        bool ITerm<Crossed>.HasSameLabel(Crossed other) => GetType() == other.GetType();
    }

    private sealed record CrossedLeaf : Crossed;

    private sealed record CrossedPair(Crossed Left, Crossed Right) : Crossed;
}
