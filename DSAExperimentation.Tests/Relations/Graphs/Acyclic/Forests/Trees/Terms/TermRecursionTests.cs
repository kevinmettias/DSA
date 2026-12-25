using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// Folding, growing and mapping, on short terms for the answers and on very deep ones for the call stack.
public sealed class TermRecursionTests
{
    private const int DeepTerm = 100_000;

    [Fact]
    public void Fold_WithTheRebuildingReading_GivesAnEqualTerm()
    {
        Assert.All(AllTerms.Lambda(4), term => Assert.Equal(term, term.Fold(LambdaTerm.Rebuilding)));
        Assert.All(AllTerms.Poly(4), type => Assert.Equal(type, type.Fold(PolyType.Rebuilding)));
    }

    // A map alone, then a fold, against the fold that maps on the way.
    [Fact]
    public void Fold_WithAMappingInFront_IsTheFoldOfTheMappedTerm()
    {
        foreach (var term in AllTerms.Lambda(4))
        {
            var mapped = term.Fold(new Doubled<LambdaTerm>(LambdaTerm.Rebuilding));

            Assert.Equal(mapped.Fold(new Text()), term.Fold(new Doubled<string>(new Text())));
        }
    }

    [Fact]
    public void Fold_WithAMappingInFront_ReadsEveryNodeOnce()
    {
        var term = new Application(new Abstraction("x", new BaseType("A"), new Variable("x")), new Variable("y"));
        var reading = new Text();

        Assert.Equal("((λxx.xx) yy)", term.Fold(new Doubled<string>(reading)));
        Assert.Equal(4, reading.Nodes);
    }

    // 3 grows into 2 and 1, 2 into 1 and 0, and a seed below 2 into a leaf: the calls of the Fibonacci numbers.
    [Fact]
    public void Unfold_GrowsEachSeedOnceAndPutsThePartsInOrder()
    {
        var grown = new List<int>();
        var type = TermRecursion.Unfold<PolyType, int>(3, seed =>
        {
            grown.Add(seed);
            return seed < 2
                ? new(new PolyConstant($"{seed}"), [])
                : new(new PolyArrow(new PolyConstant("?"), new PolyConstant("?")), [seed - 1, seed - 2]);
        });

        Assert.Equal(
            new PolyArrow(new PolyArrow(new PolyConstant("1"), new PolyConstant("0")), new PolyConstant("1")),
            type);
        Assert.Equal([3, 2, 1, 0, 1], grown);
    }

    [Fact]
    public void Unfold_AFinishedLayer_IsNotTakenApart()
    {
        PolyType type = new PolyArrow(new PolyArrow(new PolyConstant("A"), new PolyConstant("B")), new PolyConstant("C"));

        var same = TermRecursion.Unfold<PolyType, PolyType>(type, part => part is PolyArrow { Domain: PolyConstant } ? TermRecursion.Finished(part) : TermRecursion.Open(part));

        Assert.Same(((PolyArrow)type).Domain, ((PolyArrow)same).Domain);
    }

    [Fact]
    public void Recursion_OverATermNestedAHundredThousandDeep_NeedsNoCallStack()
    {
        var deep = TermRecursion.Unfold<LambdaTerm, int>(DeepTerm, level => level == 0
            ? new(new Variable("x"), [])
            : new(new Abstraction("x", new BaseType("A"), new Variable("x")), [level - 1]));

        Assert.Equal(DeepTerm + 1, TermRecursion.Fold<LambdaTerm, NodeCount, int>(deep, default));
        Assert.Equal(DeepTerm + 1, TermRecursion.Fold<LambdaTerm, NodeCount, int>(deep.Fold(new Doubled<LambdaTerm>(LambdaTerm.Rebuilding)), default));
    }

    private readonly struct NodeCount : IFoldAlgebra<LambdaTerm, int>
    {
        public int Empty => 0;

        public int Combine(LambdaTerm node, ReadOnlySpan<int> children)
        {
            var count = 1;
            foreach (var part in children)
            {
                count += part;
            }

            return count;
        }
    }

    // Writes every name twice.
    private sealed class Doubled<TResult>(LambdaTerm.IReading<TResult> next) : LambdaTerm.Mapping<TResult>(next)
    {
        public override TResult Variable(string name) => Next.Variable(name + name);

        public override TResult Abstraction(string parameter, SimpleType parameterType, TResult body) =>
            Next.Abstraction(parameter + parameter, parameterType, body);
    }

    private sealed class Text : LambdaTerm.IReading<string>
    {
        public int Nodes { get; private set; }

        public string Variable(string name) => Read(name);

        public string Abstraction(string parameter, SimpleType parameterType, string body) => Read($"(λ{parameter}.{body})");

        public string Application(string function, string argument) => Read($"({function} {argument})");

        private string Read(string text)
        {
            Nodes++;
            return text;
        }
    }
}
