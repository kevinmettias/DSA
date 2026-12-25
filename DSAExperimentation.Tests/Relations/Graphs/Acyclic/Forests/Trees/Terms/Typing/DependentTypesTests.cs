using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

// The compact dependent-type checker and greatest-fixed-point coinductive dual.
public sealed class DependentTypesTests
{
    [Fact]
    public void DependentTypesCheckPolymorphicIdentity()
    {
        var identity = new DependentLambda(
            "A",
            new Universe(0),
            new DependentLambda("x", new DependentVariable("A"), new DependentVariable("x")));
        var type = DependentTypeChecker.TypeOf(new Dictionary<string, DependentTerm>(), identity);

        Assert.Equal(
            new DependentPi(
                "A",
                new Universe(0),
                new DependentPi("x", new DependentVariable("A"), new DependentVariable("A"))),
            type);
    }

    [Fact]
    public void DependentTypesNormalizeApplicationAndRejectBadApplication()
    {
        var identity = new DependentLambda(
            "A",
            new Universe(0),
            new DependentLambda("x", new DependentVariable("A"), new DependentVariable("x")));
        var typeA = new DependentVariable("A");
        var applied = new DependentApply(
            new DependentApply(identity, typeA),
            new DependentVariable("x"));
        var context = new Dictionary<string, DependentTerm>
        {
            ["A"] = new Universe(0),
            ["x"] = typeA,
        };

        Assert.Equal(typeA, DependentTypeChecker.TypeOf(context, applied));
        Assert.Equal(new DependentVariable("x"), DependentTypeChecker.Normalize(applied));

        var bad = new DependentApply(identity, new DependentVariable("x"));
        Assert.Throws<InvalidOperationException>(() => DependentTypeChecker.TypeOf(context, bad));
    }

    // (λ(x : A). λ(y : A). x) y is a constant function whose value is the free y, not its own argument.
    [Fact]
    public void Normalize_KeepsAFreeVariableFree()
    {
        var typeA = new DependentVariable("A");
        var (x, y) = (new DependentVariable("x"), new DependentVariable("y"));
        var constant = new DependentLambda("x", typeA, new DependentLambda("y", typeA, x));

        var applied = new DependentApply(constant, y);

        Assert.True(DependentTypeChecker.Convertible(applied, new DependentLambda("z", typeA, y)));
        Assert.False(DependentTypeChecker.Convertible(applied, new DependentLambda("y", typeA, y)));
    }

    // In λ(T : T). T the first T of the binder is still the outer one.
    [Fact]
    public void Normalize_SubstitutesInTheDomainOfAShadowingBinder()
    {
        var t = new DependentVariable("T");
        var term = new DependentApply(
            new DependentLambda("T", new Universe(0), new DependentLambda("T", t, t)), new DependentVariable("B"));

        Assert.Equal(new DependentLambda("T", new DependentVariable("B"), t), DependentTypeChecker.Normalize(term));
    }

    // (λ(x : U0). y) Ω has the normal form y, although Ω has none.
    [Fact]
    public void Normalize_FindsANormalFormPastAnArgumentWithoutOne()
    {
        var x = new DependentVariable("x");
        var half = new DependentLambda("x", new Universe(0), new DependentApply(x, x));
        var y = new DependentVariable("y");

        Assert.Equal(y, DependentTypeChecker.Normalize(new DependentApply(
            new DependentLambda("x", new Universe(0), y), new DependentApply(half, half))));
    }

    [Fact]
    public void Convertible_IgnoresTheNamesOfBoundVariables()
    {
        var typeA = new DependentVariable("A");
        var identityOverX = new DependentLambda("x", typeA, new DependentVariable("x"));
        var identityOverY = new DependentLambda("y", typeA, new DependentVariable("y"));
        var arrowOverX = new DependentPi("x", typeA, typeA);
        var context = new Dictionary<string, DependentTerm> { ["A"] = new Universe(0), ["f"] = new DependentPi("g", arrowOverX, typeA) };

        Assert.True(DependentTypeChecker.Convertible(identityOverX, identityOverY));
        Assert.False(DependentTypeChecker.Convertible(
            identityOverX, new DependentLambda("y", typeA, new DependentVariable("x"))));
        Assert.Equal(
            typeA,
            DependentTypeChecker.TypeOf(context, new DependentApply(new DependentVariable("f"), identityOverY)));
    }

    [Fact]
    public void TypeOf_RequiresTheDomainOfALambdaToBeAType()
    {
        var context = new Dictionary<string, DependentTerm>
        {
            ["A"] = new Universe(0),
            ["a"] = new DependentVariable("A"),
        };

        Assert.Throws<InvalidOperationException>(() => DependentTypeChecker.TypeOf(
            context, new DependentLambda("x", new DependentVariable("a"), new DependentVariable("x"))));
    }

    // c has the type (λ(K : U1). K) U0, which computes to U0, so c is a type.
    [Fact]
    public void TypeOf_ComputesATypeBeforeAskingWhetherItIsAUniverse()
    {
        var context = new Dictionary<string, DependentTerm>
        {
            ["c"] = new DependentApply(
                new DependentLambda("K", new Universe(1), new DependentVariable("K")), new Universe(0)),
        };
        var c = new DependentVariable("c");

        Assert.Equal(new Universe(0), DependentTypeChecker.TypeOf(context, new DependentPi("x", c, c)));
    }

    // In the context A : U0, x : A, the function λ(A : U0). x returns an element of the outer A.
    [Fact]
    public void TypeOf_KeepsAnOuterVariableApartFromABinderOfTheSameName()
    {
        var context = new Dictionary<string, DependentTerm>
        {
            ["A"] = new Universe(0),
            ["x"] = new DependentVariable("A"),
        };

        var type = DependentTypeChecker.TypeOf(
            context, new DependentLambda("A", new Universe(0), new DependentVariable("x")));

        Assert.True(DependentTypeChecker.Convertible(
            new DependentPi("Z", new Universe(0), new DependentVariable("A")), type));
    }

    // Random terms over three names, against an evaluator that turns each binder into a function and so never
    // substitutes. Terms it cannot finish quickly are left out.
    [Fact]
    public void Normalize_MatchesEvaluationOnRandomTerms()
    {
        var random = new Random(20261223);
        var (compared, reduced, alike) = (0, 0, 0);
        var previous = (Term: (DependentTerm)new Universe(0), Meaning: "U0");

        for (var sample = 0; sample < 20000; sample++)
        {
            var term = RandomTerm(random, 4);
            if (MeaningOf(term) is not { } meaning)
            {
                continue;
            }

            var normal = DependentTypeChecker.Normalize(term);
            compared++;
            reduced += IsNormal(term) ? 0 : 1;
            alike += meaning == previous.Meaning && term != previous.Term ? 1 : 0;

            Assert.True(IsNormal(normal));
            Assert.Equal(meaning, MeaningOf(normal));
            Assert.Equal(meaning == previous.Meaning, DependentTypeChecker.Convertible(term, previous.Term));
            previous = (term, meaning);
        }

        Assert.True(compared > 10000 && reduced > 1000 && alike > 50, $"{compared} {reduced} {alike}");
    }

    // Subject reduction: computing a term does not change its type.
    [Fact]
    public void TypeOf_IsKeptByNormalizingRandomTerms()
    {
        var random = new Random(20261223);
        var a = new DependentVariable("A");
        var context = new Dictionary<string, DependentTerm>
        {
            ["A"] = new Universe(0),
            ["x"] = a,
            ["y"] = new DependentPi("x", a, a),
        };
        var reduced = 0;

        for (var sample = 0; sample < 200000; sample++)
        {
            var term = RandomTerm(random, 4);
            DependentTerm type;
            try
            {
                type = DependentTypeChecker.TypeOf(context, term);
            }
            catch (InvalidOperationException)
            {
                continue;
            }

            reduced += IsNormal(term) ? 0 : 1;
            Assert.True(DependentTypeChecker.Convertible(
                type, DependentTypeChecker.TypeOf(context, DependentTypeChecker.Normalize(term))));
        }

        Assert.True(reduced > 50, $"{reduced}");
    }

    private static DependentTerm RandomTerm(Random random, int depth)
    {
        string[] names = ["A", "x", "y"];
        var name = names[random.Next(names.Length)];
        return (depth == 0 ? 0 : random.Next(7)) switch
        {
            0 or 1 => new DependentVariable(name),
            2 => new Universe(0),
            3 => new DependentPi(name, RandomTerm(random, depth - 1), RandomTerm(random, depth - 1)),
            4 => new DependentLambda(name, RandomTerm(random, depth - 1), RandomTerm(random, depth - 1)),
            _ => new DependentApply(RandomTerm(random, depth - 1), RandomTerm(random, depth - 1)),
        };
    }

    private static bool IsNormal(DependentTerm term) => term switch
    {
        DependentApply(var function, var argument) =>
            function is not DependentLambda && IsNormal(function) && IsNormal(argument),
        DependentPi(_, var domain, var codomain) => IsNormal(domain) && IsNormal(codomain),
        DependentLambda(_, var domain, var body) => IsNormal(domain) && IsNormal(body),
        _ => true,
    };

    // The normal form in writing, with each bound variable named after its depth; null when it takes too long.
    private static string? MeaningOf(DependentTerm term)
    {
        var steps = 300;
        try
        {
            return Evaluate(term, new Dictionary<string, Meaning>()).Write(0);
        }
        catch (TimeoutException)
        {
            return null;
        }

        Meaning Evaluate(DependentTerm part, IReadOnlyDictionary<string, Meaning> scope)
        {
            if (steps-- == 0)
            {
                throw new TimeoutException();
            }

            switch (part)
            {
                case DependentVariable(var name):
                    return scope.TryGetValue(name, out var bound) ? bound : new Meaning(_ => name);
                case Universe(var level):
                    return new Meaning(_ => $"U{level}");
                case DependentPi(var name, var domain, var codomain):
                    return new Meaning(depth => Binder("Π", name, domain, codomain, depth));
                case DependentLambda(var name, var domain, var body):
                    return new Meaning(
                        depth => Binder("λ", name, domain, body, depth), value => Evaluate(body, With(name, value)));
                case DependentApply(var left, var right):
                    var (function, argument) = (Evaluate(left, scope), Evaluate(right, scope));
                    return function.Call is { } call
                        ? call(argument)
                        : new Meaning(depth => $"({function.Write(depth)} {argument.Write(depth)})");
                default:
                    throw new ArgumentOutOfRangeException(nameof(part));
            }

            string Binder(string kind, string name, DependentTerm domain, DependentTerm body, int depth) =>
                $"({kind}{Evaluate(domain, scope).Write(depth)}."
                + $"{Evaluate(body, With(name, new Meaning(_ => $"#{depth}"))).Write(depth + 1)})";

            Dictionary<string, Meaning> With(string name, Meaning value) => new(scope) { [name] = value };
        }
    }

    private sealed record Meaning(Func<int, string> Write, Func<Meaning, Meaning>? Call = null);
}
