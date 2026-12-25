using System.Collections.Immutable;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// The one version of free names, substitution and equality up to bound names, held against the three versions it replaced
// on every term up to a stated number of nodes. The replacements have names that the terms bind, so most of the
// substitutions that go below a binder would capture one if they were careless.
public sealed class TermNamesTests
{
    private const int DeepTerm = 100_000;

    [Fact]
    public void Lambda_EveryTermOfFiveNodes_AgreesWithTheHandWrittenVersion() => AssertAgrees<LambdaTerm>(
        AllTerms.Lambda(5), AllTerms.Lambda(2), HandWrittenLambdaNames.FreeVariables, HandWrittenLambdaNames.Substitute,
        term => HandWrittenLambdaNames.Nameless(term));

    [Fact]
    public void PolyType_EveryTypeOfFiveNodes_AgreesWithTheHandWrittenVersion() => AssertAgrees<PolyType>(
        AllTerms.Poly(5), AllTerms.Poly(2), HandWrittenPolyTypeNames.FreeVariables, HandWrittenPolyTypeNames.Substitute,
        type => HandWrittenPolyTypeNames.Nameless(type));

    [Fact]
    public void Dependent_EveryTermOfFourNodes_AgreesWithTheHandWrittenVersion() => AssertAgrees<DependentTerm>(
        AllTerms.Dependent(4), AllTerms.Dependent(1), HandWrittenDependentNames.FreeVariables, HandWrittenDependentNames.Substitute,
        term => HandWrittenDependentNames.Nameless(term));

    [Fact]
    public void AreEqualUpToBoundNames_EveryPairOfThreeNodes_IsEqualityWithoutNames()
    {
        AssertSameText(AllTerms.Lambda(3), term => HandWrittenLambdaNames.Nameless(term));
        AssertSameText(AllTerms.Poly(3), type => HandWrittenPolyTypeNames.Nameless(type));
        AssertSameText(AllTerms.Dependent(3), term => HandWrittenDependentNames.Nameless(term));
    }

    // (λy. x) with y for x: the bound y makes way, and the y that is put in stays free.
    [Fact]
    public void Substitute_ABinderWithTheNameThatIsPutIn_IsRenamed()
    {
        var type = new BaseType("A");
        var term = new Abstraction("y", type, new Application(new Variable("x"), new Variable("y")));

        Assert.Equal(
            new Abstraction("y'", type, new Application(new Variable("y"), new Variable("y'"))),
            term.Substitute("x", new Variable("y")));
    }

    [Fact]
    public void Substitute_ANameThatIsNotFree_GivesTheSameObject()
    {
        var term = new Abstraction("x", new BaseType("A"), new Variable("x"));

        Assert.Same(term, term.Substitute("x", new Variable("y")));
        Assert.Same(term, term.Substitute("z", new Variable("y")));
    }

    // One after the other, x would become y and then x again.
    [Fact]
    public void Substitute_TwoNamesAtOnce_CanTradePlaces()
    {
        var term = new Application(new Variable("x"), new Variable("y"));
        var traded = term.Substitute(new Dictionary<string, LambdaTerm> { ["x"] = new Variable("y"), ["y"] = new Variable("x") });

        Assert.Equal(new Application(new Variable("y"), new Variable("x")), traded);
    }

    [Fact]
    public void Names_ThatAreNumbers_AreFoundAndReplaced()
    {
        HmType type = new HmFunction(new HmVariable(1), new HmFunction(new HmConstant("Int"), new HmVariable(2)));

        Assert.Equal([1, 2], type.FreeNames().Order());
        Assert.Equal(
            new HmFunction(new HmVariable(1), new HmFunction(new HmConstant("Int"), new HmConstant("Bool"))),
            type.Substitute(2, new HmConstant("Bool")));
    }

    [Fact]
    public void Names_OfATermThatIsNoFamily_AreItsVariables()
    {
        var term = Term.Function("f", Term.Variable("x"), Term.Constant("c"), Term.Function("g", Term.Variable("y")));

        Assert.Equal(["?x", "?y"], TermNames.Free<Term, string>(term).Order(StringComparer.Ordinal));
        Assert.Equal(
            Term.Function("f", Term.Constant("c"), Term.Constant("c"), Term.Function("g", Term.Variable("y"))),
            TermNames.Substitute(term, "?x", Term.Constant("c")));
    }

    // Every binder on the way down has the name that is put in, so every one is renamed.
    [Fact]
    public void Names_OfATermNestedAHundredThousandDeep_NeedNoCallStack()
    {
        LambdaTerm deep = new Variable("x");
        for (var level = 0; level < DeepTerm; level++)
        {
            deep = new Abstraction("y", new BaseType("A"), deep);
        }

        var changed = deep.Substitute("x", new Variable("y"));

        Assert.Equal(["x"], deep.FreeNames());
        Assert.Equal(["y"], changed.FreeNames());
        Assert.Equal("y'", Assert.IsType<Abstraction>(changed).Parameter);
        Assert.True(TermNames.AreEqualUpToBoundNames<LambdaTerm, string>(deep, changed.Substitute("y", new Variable("x"))));
        Assert.False(TermNames.AreEqualUpToBoundNames<LambdaTerm, string>(deep, changed));
    }

    private static void AssertAgrees<TTerm>(
        IReadOnlyList<TTerm> terms,
        IReadOnlyList<TTerm> replacements,
        Func<TTerm, HashSet<string>> free,
        Func<TTerm, string, TTerm, TTerm> substitute,
        Func<TTerm, string> nameless)
        where TTerm : class, INamedTerm<TTerm, string>
    {
        foreach (var term in terms)
        {
            Assert.True(free(term).SetEquals(TermNames.Free<TTerm, string>(term)), $"The free names of {nameless(term)}");
            foreach (var name in AllTerms.Names)
            {
                foreach (var replacement in replacements)
                {
                    var expected = nameless(substitute(term, name, replacement));
                    var found = nameless(TermNames.Substitute(term, name, replacement));
                    Assert.True(expected == found, $"{term} with {replacement} for {name}: {found} and not {expected}");
                }
            }
        }
    }

    private static void AssertSameText<TTerm>(IReadOnlyList<TTerm> terms, Func<TTerm, string> nameless)
        where TTerm : class, INamedTerm<TTerm, string>
    {
        foreach (var left in terms)
        {
            foreach (var right in terms)
            {
                Assert.Equal(nameless(left) == nameless(right), TermNames.AreEqualUpToBoundNames<TTerm, string>(left, right));
            }
        }
    }
}
