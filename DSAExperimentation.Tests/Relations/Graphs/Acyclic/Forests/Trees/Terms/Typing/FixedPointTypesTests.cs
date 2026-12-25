using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

public sealed class FixedPointTypesTests
{
    private static readonly InductiveType Naturals = new("N", [Name("N"), Arrow(Name("N"), Name("N"))]);
    private static readonly DependentTerm Zero = Naturals.Constructor(0);
    private static readonly DependentTerm Successor = Naturals.Constructor(1);

    // λ(n m : N). m with n successors, by recursion on n.
    private static readonly DependentTerm Plus = Function("n", Naturals, Function("m", Naturals, Apply(
        Naturals.Induction(0),
        Function("_", Naturals, Naturals), Name("m"), Function("k", Naturals, Function("r", Naturals, Apply(Successor, Name("r")))), Name("n"))));

    private static readonly InductiveType Nothing = new("E", []);
    private static readonly InductiveType Unit = new("O", [Name("O")]);
    private static readonly InductiveType Truth = new("B", [Name("B"), Name("B")]);

    [Fact]
    public void TheRulesOfTheNaturals_HaveTheTypesOfPeano()
    {
        Assert.True(HasType(Naturals, new Universe(0)));
        Assert.True(HasType(Zero, Naturals));
        Assert.True(HasType(Successor, Arrow(Naturals, Naturals)));
        Assert.True(HasType(Naturals.Induction(0), Product("P", Arrow(Naturals, new Universe(0)), Arrow(
            Apply(Name("P"), Zero),
            Arrow(
                Product("k", Naturals, Arrow(Apply(Name("P"), Name("k")), Apply(Name("P"), Apply(Successor, Name("k"))))),
                Product("n", Naturals, Apply(Name("P"), Name("n"))))))));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 0)]
    [InlineData(2, 5)]
    public void Recursion_Computes(int first, int second)
    {
        Assert.True(HasType(Plus, Arrow(Naturals, Arrow(Naturals, Naturals))));
        Assert.True(DependentTypeChecker.Convertible(Number(first + second), Apply(Plus, Number(first), Number(second))));
        Assert.False(DependentTypeChecker.Convertible(Number(first + second + 1), Apply(Plus, Number(first), Number(second))));
    }

    // n + 0 = n does not hold by computing alone, since the sum looks at n. It needs induction, and equality is here that
    // of Leibniz: whatever holds of the one holds of the other.
    [Fact]
    public void Induction_ProvesThatZeroIsNeutralOnTheRight()
    {
        var sum = Apply(Plus, Name("n"), Zero);
        var statement = Function("n", Naturals, Equal(sum, Name("n")));
        var start = Function("Q", Arrow(Naturals, new Universe(0)), Function("q", Apply(Name("Q"), Zero), Name("q")));
        var step = Function("k", Naturals, Function("ih", Apply(statement, Name("k")), Function("Q", Arrow(Naturals, new Universe(0)),
            Apply(Name("ih"), Function("m", Naturals, Apply(Name("Q"), Apply(Successor, Name("m"))))))));
        var lazyStep = Function("k", Naturals, Function("ih", Apply(statement, Name("k")), Name("ih")));
        var context = new Dictionary<string, DependentTerm> { ["n"] = Naturals };

        Assert.False(DependentTypeChecker.Convertible(sum, Name("n")));
        Assert.Equal(new Universe(1), DependentTypeChecker.TypeOf(context, Equal(sum, Name("n"))));
        Assert.True(HasType(Apply(Naturals.Induction(1), statement, start, step), Product("n", Naturals, Equal(sum, Name("n")))));
        Assert.Throws<InvalidOperationException>(() => TypeOf(Apply(Naturals.Induction(1), statement, start, lazyStep)));
    }

    // Trees with a branch for each natural number: a constructor that takes a function into the type.
    [Fact]
    public void AnArgumentMayBeAFunctionIntoTheType()
    {
        var trees = new InductiveType("T", [Name("T"), Arrow(Arrow(Naturals, Name("T")), Name("T"))]);
        var alongThree = Apply(
            trees.Induction(0), Function("_", trees, Naturals), Zero,
            Function("f", Arrow(Naturals, trees), Function("r", Arrow(Naturals, Naturals), Apply(Successor, Apply(Name("r"), Number(3))))));
        var tree = Apply(trees.Constructor(1), Function("n", Naturals, Apply(trees.Constructor(1), Function("m", Naturals, trees.Constructor(0)))));

        Assert.True(HasType(alongThree, Arrow(trees, Naturals)));
        Assert.True(DependentTypeChecker.Convertible(Number(2), Apply(alongThree, tree)));
    }

    // D with a constructor (D → D) → D would give a term without a normal form.
    [Fact]
    public void ATypeThatAsksForItself_IsRefused()
    {
        Assert.Throws<InvalidOperationException>(() => TypeOf(new InductiveType("D", [Arrow(Arrow(Name("D"), Name("D")), Name("D"))])));
        Assert.Throws<InvalidOperationException>(() => TypeOf(new InductiveType("D", [Arrow(Name("D"), Naturals)])));
        Assert.Throws<InvalidOperationException>(() => TypeOf(new CoinductiveType("D", [Name("D"), Name("D")])));

        // Another type of the same name outside does not make it right.
        var outside = new Dictionary<string, DependentTerm> { ["D"] = new Universe(0) };
        Assert.Throws<InvalidOperationException>(() => DependentTypeChecker.TypeOf(
            outside, new InductiveType("D", [Arrow(Arrow(Name("D"), Name("D")), Name("D"))])));
    }

    // A type whose values carry types is as large as the universe of those types, or Girard's paradox would come back.
    [Fact]
    public void AType_IsAsLargeAsWhatItsValuesCarry()
    {
        Assert.True(HasType(new InductiveType("X", [Arrow(new Universe(0), Name("X"))]), new Universe(1)));
        Assert.False(HasType(new InductiveType("X", [Arrow(new Universe(0), Name("X"))]), new Universe(0)));
        Assert.True(HasType(new CoinductiveType("X", [Arrow(new Universe(2), Arrow(Name("X"), Name("X")))]), new Universe(3)));
    }

    // The stream n, n + 1, n + 2, ....
    [Fact]
    public void AStream_ShowsEachOfItsElements()
    {
        var streams = Streams();
        var from = Apply(
            streams.Unfolding(0), Naturals, Function("s", Naturals, Name("s")), Function("s", Naturals, Apply(Successor, Name("s"))));
        var tail = Apply(from, Number(2));
        for (var steps = 0; steps < 4; steps++)
        {
            Assert.True(HasType(tail, streams));
            Assert.True(DependentTypeChecker.Convertible(Number(2 + steps), Apply(streams.Observation(0), tail)));
            tail = Apply(streams.Observation(1), tail);
        }

        Assert.True(HasType(streams.Observation(0), Arrow(streams, Naturals)));
        Assert.True(HasType(streams.Observation(1), Arrow(streams, streams)));
    }

    // One signature, two fixed points: no stream is built up from nothing, though there are many to take apart.
    [Fact]
    public void TheLeastTypeOfStreams_IsEmpty()
    {
        var least = new InductiveType("S", Streams().Constructors);
        var refute = Apply(
            least.Induction(0), Function("_", least, Nothing),
            Function("h", Naturals, Function("t", least, Function("r", Nothing, Name("r")))));

        Assert.True(HasType(refute, Arrow(least, Nothing)));
    }

    // A natural number that may be infinite: whether there is more, and if so what comes next.
    [Fact]
    public void AnArgumentMayDependOnAnEarlierOne()
    {
        var more = Apply(Truth.Induction(1), Function("_", Truth, new Universe(0)), Unit, Nothing, Name("more"));
        var numbers = new CoinductiveType("C", [Product("more", Truth, Arrow(Arrow(more, Name("C")), Name("C")))]);
        var infinity = Apply(
            numbers.Unfolding(0), Unit, Function("s", Unit, Truth.Constructor(0)), Function("s", Unit, Function("_", Unit, Name("s"))), Unit.Constructor(0));
        var counted = Apply(
            numbers.Unfolding(0), Naturals,
            Function("s", Naturals, Apply(Naturals.Induction(0), Function("_", Naturals, Truth), Truth.Constructor(1), Function("k", Naturals, Function("r", Truth, Truth.Constructor(0))), Name("s"))),
            Function("s", Naturals, Function("_", Arrow(Naturals, Naturals), Name("s"))), Number(2));

        Assert.True(HasType(infinity, numbers));
        Assert.True(HasType(numbers.Observation(1), Product("t", numbers, Arrow(
            Apply(Truth.Induction(1), Function("_", Truth, new Universe(0)), Unit, Nothing, Apply(numbers.Observation(0), Name("t"))), numbers))));
        Assert.Throws<InvalidOperationException>(() => TypeOf(counted));
        for (var step = 0; step < 5; step++)
        {
            Assert.True(DependentTypeChecker.Convertible(Truth.Constructor(0), Apply(numbers.Observation(0), infinity)));
            infinity = Apply(numbers.Observation(1), infinity, Unit.Constructor(0));
        }
    }

    // The type of lists over A mentions A, which is free in it and may be filled in later.
    [Fact]
    public void AParameter_IsFilledInWithoutCapture()
    {
        var lists = new InductiveType("L", [Name("L"), Arrow(Name("A"), Arrow(Name("L"), Name("L")))]);
        var ofType = Function("A", new Universe(0), lists);
        var overL = new InductiveType("M", [Name("M"), Arrow(Name("L"), Arrow(Name("M"), Name("M")))]);

        Assert.True(HasType(ofType, Arrow(new Universe(0), new Universe(0))));
        Assert.True(DependentTypeChecker.Convertible(overL, Apply(ofType, Name("L"))));
        Assert.False(DependentTypeChecker.Convertible(overL, Apply(ofType, Name("K"))));
        Assert.False(DependentTypeChecker.Convertible(Naturals.Constructor(0), Naturals.Constructor(1)));
    }

    private static CoinductiveType Streams() => new("S", [Arrow(Naturals, Arrow(Name("S"), Name("S")))]);

    private static bool HasType(DependentTerm term, DependentTerm type) => DependentTypeChecker.Convertible(type, TypeOf(term));

    private static DependentTerm TypeOf(DependentTerm term) => DependentTypeChecker.TypeOf(new Dictionary<string, DependentTerm>(), term);

    private static DependentTerm Number(int value) =>
        Enumerable.Range(0, value).Aggregate(Zero, (number, _) => Apply(Successor, number));

    private static DependentPi Equal(DependentTerm left, DependentTerm right) =>
        Product("Q", Arrow(Naturals, new Universe(0)), Arrow(Apply(Name("Q"), left), Apply(Name("Q"), right)));

    private static DependentVariable Name(string name) => new(name);

    private static DependentPi Product(string name, DependentTerm domain, DependentTerm codomain) => new(name, domain, codomain);

    private static DependentPi Arrow(DependentTerm domain, DependentTerm codomain) => new("_", domain, codomain);

    private static DependentLambda Function(string name, DependentTerm domain, DependentTerm body) => new(name, domain, body);

    private static DependentTerm Apply(DependentTerm function, params DependentTerm[] arguments) =>
        arguments.Aggregate(function, (applied, argument) => new DependentApply(applied, argument));
}
