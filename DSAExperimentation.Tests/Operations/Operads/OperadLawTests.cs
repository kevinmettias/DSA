using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Operads;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Transformations.Permutations;
using DSAExperimentation.Values.Numbers.Fractions;
using WordSums = DSAExperimentation.Operations.Operads.LinearOperad<DSAExperimentation.Transformations.Permutations.Permutation, long,
    DSAExperimentation.Operations.Operads.AssociativeOperad, DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<long>>;

namespace DSAExperimentation.Tests.Operations.Operads;

public sealed class OperadLawTests
{
    private static readonly OperadTree<char> Product = Node(Input(0), Input(1));

    [Fact]
    public void AssociativeOperad_SatisfiesUnitAndAssociativityLaws() =>
        AssertLaws<Permutation, AssociativeOperad>([.. Enumerable.Range(1, 3).SelectMany(Permutations)]);

    [Fact]
    public void CommutativeOperad_SatisfiesTheOperadLaws() => AssertLaws<int, CommutativeOperad>([1, 2, 3, 4]);

    [Fact]
    public void LieOperad_SatisfiesTheOperadLaws() => AssertLaws<OperationSum<Permutation, long>, LieOperad>(
        [LieOperad.Identity, LieOperad.Bracket, .. Permutations(3).Select(LieOperad.LeftNormed)]);

    // The operations of any operad with coefficients form an operad, and composing is linear in both operations.
    [Fact]
    public void LinearOperad_SatisfiesTheOperadLawsAndIsLinear()
    {
        AssertLaws<OperationSum<OperadTree<char>, long>, LinearOperad<OperadTree<char>, long, FreeOperad<char>, PrimeField<ModuloSeven>>>(
        [
            LinearOperad<OperadTree<char>, long, FreeOperad<char>, PrimeField<ModuloSeven>>.Of(Product),
            LinearOperad<OperadTree<char>, long, FreeOperad<char>, PrimeField<ModuloSeven>>.Sum(2, (3, Product), (6, Node(Input(1), Input(0)))),
            LinearOperad<OperadTree<char>, long, FreeOperad<char>, PrimeField<ModuloSeven>>.Sum(3, (2, Node(Input(0), Node(Input(2), Input(1))))),
            LinearOperad<OperadTree<char>, long, FreeOperad<char>, PrimeField<ModuloSeven>>.Sum(2),
        ]);

        Permutation[] words = [.. Permutations(3)];
        var (first, second) = (WordSums.Sum(3, (2, words[0]), (-1, words[4])), WordSums.Sum(3, (1, words[3]), (1, words[4])));
        var both = WordSums.Combine(3, (5, first), (-2, second));

        Assert.Equal(
            WordSums.Combine(4, (5, WordSums.Compose(first, 1, LieOperad.Bracket)), (-2, WordSums.Compose(second, 1, LieOperad.Bracket))),
            WordSums.Compose(both, 1, LieOperad.Bracket));
        Assert.Equal(
            WordSums.Combine(4, (5, WordSums.Compose(LieOperad.Bracket, 0, first)), (-2, WordSums.Compose(LieOperad.Bracket, 0, second))),
            WordSums.Compose(LieOperad.Bracket, 0, both));
        Assert.Equal(7L, WordSums.Combine(3, (3, first), (-1, second), (0, first)).Sum.Terms[words[0]] + 1);
        Assert.NotEqual(WordSums.Sum(2), WordSums.Sum(3));
        Assert.Throws<ArgumentException>(() => WordSums.Sum(2, (1, words[0])));
        Assert.Throws<ArgumentOutOfRangeException>(() => WordSums.Compose(first, 3, second));
    }

    [Fact]
    public void FreeOperad_SatisfiesTheOperadLaws() =>
        AssertLaws<OperadTree<char>, FreeOperad<char>>([.. Enumerable.Range(1, 3).SelectMany(Trees)]);

    // On one product of two inputs there are n!·C(n - 1) trees with n named leaves, for the Catalan numbers C. As products
    // they differ only in the order of the leaves, as commutative products not at all, and as brackets they span (n - 1)!
    // dimensions: these three numbers are what makes the three operads those of monoids, commutative monoids and Lie algebras.
    [Theory]
    [InlineData(1, 1, 1, 1)]
    [InlineData(2, 2, 2, 1)]
    [InlineData(3, 12, 6, 2)]
    [InlineData(4, 120, 24, 6)]
    public void Trees_GiveAsManyOperationsAsEachKindOfAlgebraCanTell(int inputs, int trees, int words, int brackets)
    {
        OperadTree<char>[] all = [.. Trees(inputs)];
        OperationSum<Permutation, long>[] lie = [.. all.Select(tree => FreeOperad<char>.Interpret<OperationSum<Permutation, long>, LieOperad>(tree, _ => LieOperad.Bracket))];
        Permutation[] order = [.. Permutations(inputs)];

        Assert.Equal(trees, all.Distinct().Count());
        Assert.Equal(words, all.Select(tree => FreeOperad<char>.Interpret<Permutation, AssociativeOperad>(tree, _ => Permutation.Identity(2))).Distinct().Count());
        Assert.Single(all.Select(tree => FreeOperad<char>.Interpret<int, CommutativeOperad>(tree, _ => 2)).Distinct());
        Assert.Equal(brackets, FieldElimination<Rational, Rational>.Rank(
            [.. lie.Select(operation => order.Select(word => (Rational)operation.Sum.Terms.GetValueOrDefault(word)).ToArray())]));
        Assert.All(lie, operation => Assert.True(LieOperad.Contains(operation)));
    }

    // Reading a tree in another operad agrees with composing and renaming there.
    [Fact]
    public void Interpretation_IsAMorphismOfOperads()
    {
        AssertMorphism<Permutation, AssociativeOperad>(Permutation.FromImages([1, 0]));
        AssertMorphism<int, CommutativeOperad>(2);
        AssertMorphism<OperationSum<Permutation, long>, LieOperad>(LieOperad.Bracket);
        Assert.Throws<ArgumentException>(() => FreeOperad<char>.Interpret<int, CommutativeOperad>(Product, _ => 3));
    }

    // Dynkin, Specht and Wever: a combination of words of n inputs is made of brackets exactly when bracketing each of its
    // words from the left gives n times the combination.
    [Fact]
    public void LieOperad_HoldsWhatTheCriterionOfDynkinSpechtAndWeverSays()
    {
        var random = new Random(23);
        var (inside, outside) = (0, 0);

        for (var trial = 0; trial < 300; trial++)
        {
            var arity = random.Next(2, 5);
            Permutation[] words = [.. Permutations(arity)];
            var operation = trial % 2 == 0
                ? WordSums.Sum(arity, words.Select(word => ((long)random.Next(-1, 2), word)))
                : WordSums.Combine(arity, words.Select(word => ((long)random.Next(-2, 3), LieOperad.LeftNormed(word))));
            var bracketed = WordSums.Combine(arity, operation.Sum.Terms.Select(term => (term.Value, LieOperad.LeftNormed(term.Key))));
            var isLie = bracketed.Equals(WordSums.Combine(arity, (arity, operation)));

            Assert.Equal(isLie, LieOperad.Contains(operation));
            (inside, outside) = isLie ? (inside + 1, outside) : (inside, outside + 1);
        }

        Assert.True(inside > 100 && outside > 100);
        Assert.False(LieOperad.Contains(WordSums.Combine(2, (1, LieOperad.Bracket), (2, WordSums.Of(Permutation.FromImages([1, 0]))))));
    }

    [Fact]
    public void LieOperad_BracketSatisfiesJacobi()
    {
        var nested = LieOperad.Compose(LieOperad.Bracket, 0, LieOperad.Bracket);
        var turn = Permutation.FromImages([1, 2, 0]);

        Assert.Equal(4, nested.Sum.Terms.Count);
        Assert.Empty(WordSums.Combine(
            3, (1, nested), (1, LieOperad.Permute(nested, turn)), (1, LieOperad.Permute(nested, turn.After(turn)))).Sum.Terms);
        Assert.Empty(WordSums.Combine(
            2, (1, LieOperad.Bracket), (1, LieOperad.Permute(LieOperad.Bracket, Permutation.FromImages([1, 0])))).Sum.Terms);
    }

    // An algebra over an operad does with a composite operation what its parts do one after the other.
    [Fact]
    public void AssociativeOperadAlgebra_IsMonoidProduct()
    {
        Assert.Equal("cab", OperadAlgebras.EvaluateAssociative<Joining, string>(Permutation.FromImages([2, 0, 1]), ["a", "b", "c"]));
        Assert.Equal(24L, OperadAlgebras.EvaluateAssociative<Multiplication<long>, long>(Permutation.Identity(4), [1, 2, 3, 4]));
        Assert.Throws<ArgumentException>(() => OperadAlgebras.EvaluateAssociative<Joining, string>(Permutation.Identity(2), ["a"]));
        AssertAlgebra<Permutation, AssociativeOperad, string>(
            [.. Permutations(3), .. Permutations(2)], ["a", "b", "c", "d", "e"],
            OperadAlgebras.EvaluateAssociative<Joining, string>, (left, right) => left == right);
    }

    [Fact]
    public void CommutativeOperadAlgebra_IsTheProductInAnyOrder() =>
        AssertAlgebra<int, CommutativeOperad, long>(
            [1, 2, 3], [2, 3, 5, 7, 11], OperadAlgebras.EvaluateCommutative<Multiplication<long>, long>, (left, right) => left == right);

    [Fact]
    public void LieOperadAlgebra_IsTheCommutatorOfMatrices()
    {
        long[][] matrices = [[1, 2, 3, 4], [0, 1, 5, 2], [6, 0, 1, 1], [2, 2, 0, 3], [4, 1, 1, 0]];

        Assert.Equal(
            MatrixLieAlgebra<long, PrimeField<ModuloSeven>>.Bracket(matrices[0], matrices[1], 2),
            OperadAlgebras.EvaluateLie<long, PrimeField<ModuloSeven>>(LieOperad.Bracket, matrices[..2], 2));
        AssertAlgebra<OperationSum<Permutation, long>, LieOperad, long[]>(
            [LieOperad.Identity, LieOperad.Bracket, .. Permutations(3).Select(LieOperad.LeftNormed)], matrices,
            (operation, inputs) => OperadAlgebras.EvaluateLie<long, PrimeField<ModuloSeven>>(operation, inputs, 2),
            (left, right) => left.SequenceEqual(right));
    }

    private static void AssertLaws<TOperation, TOperad>(TOperation[] operations)
        where TOperad : struct, IOperad<TOperation>
    {
        foreach (var f in operations)
        {
            var arity = TOperad.Arity(f);
            Assert.Equal(f, TOperad.Compose(TOperad.Identity, 0, f));
            Assert.Equal(f, TOperad.Permute(f, Permutation.Identity(arity)));

            foreach (var g in operations)
            {
                var inner = TOperad.Arity(g);

                for (var at = 0; at < arity; at++)
                {
                    Assert.Equal(f, TOperad.Compose(f, at, TOperad.Identity));
                    AssertAssociative<TOperation, TOperad>(f, at, g, operations);

                    foreach (var p in Permutations(arity))
                    {
                        var q = Permutation.FromImages([.. Enumerable.Range(0, inner).Reverse()]);
                        Assert.Equal(
                            TOperad.Compose(TOperad.Permute(f, p), p.Apply(at), TOperad.Permute(g, q)),
                            TOperad.Permute(TOperad.Compose(f, at, g), Blocks(p, at, q)));
                    }
                }
            }

            foreach (var p in Permutations(arity))
            {
                foreach (var q in Permutations(arity))
                {
                    Assert.Equal(TOperad.Permute(f, q.After(p)), TOperad.Permute(TOperad.Permute(f, p), q));
                }
            }
        }
    }

    // Into the operation that was put in, or into another input of the outer one.
    private static void AssertAssociative<TOperation, TOperad>(TOperation f, int at, TOperation g, TOperation[] operations)
        where TOperad : struct, IOperad<TOperation>
    {
        var (arity, inner) = (TOperad.Arity(f), TOperad.Arity(g));
        var composite = TOperad.Compose(f, at, g);
        Assert.Equal(arity + inner - 1, TOperad.Arity(composite));

        foreach (var h in operations)
        {
            for (var within = 0; within < inner; within++)
            {
                Assert.Equal(TOperad.Compose(f, at, TOperad.Compose(g, within, h)), TOperad.Compose(composite, at + within, h));
            }

            for (var other = at + 1; other < arity; other++)
            {
                Assert.Equal(TOperad.Compose(TOperad.Compose(f, other, h), at, g), TOperad.Compose(composite, other + inner - 1, h));
            }
        }
    }

    // How the inputs of a composite are renamed when those of its two parts are.
    private static Permutation Blocks(Permutation outer, int at, Permutation inner)
    {
        int Place(int image) => image > outer.Apply(at) ? image + inner.Degree - 1 : image;
        return Permutation.FromImages([.. Enumerable.Range(0, outer.Degree).SelectMany(input => input == at
            ? Enumerable.Range(0, inner.Degree).Select(own => outer.Apply(at) + inner.Apply(own))
            : [Place(outer.Apply(input))])]);
    }

    private static void AssertMorphism<TOperation, TOperad>(TOperation product)
        where TOperad : struct, IOperad<TOperation>
    {
        TOperation Read(OperadTree<char> tree) => FreeOperad<char>.Interpret<TOperation, TOperad>(tree, _ => product);
        OperadTree<char>[] trees = [.. Enumerable.Range(1, 3).SelectMany(Trees)];

        foreach (var outer in trees)
        {
            foreach (var inner in trees)
            {
                for (var at = 0; at < FreeOperad<char>.Arity(outer); at++)
                {
                    Assert.Equal(TOperad.Compose(Read(outer), at, Read(inner)), Read(FreeOperad<char>.Compose(outer, at, inner)));
                }
            }

            Assert.All(Permutations(FreeOperad<char>.Arity(outer)), p =>
                Assert.Equal(TOperad.Permute(Read(outer), p), Read(FreeOperad<char>.Permute(outer, p))));
        }
    }

    private static void AssertAlgebra<TOperation, TOperad, TElement>(
        TOperation[] operations, TElement[] elements, Func<TOperation, IReadOnlyList<TElement>, TElement> evaluate, Func<TElement, TElement, bool> same)
        where TOperad : struct, IOperad<TOperation>
    {
        foreach (var f in operations)
        {
            var arity = TOperad.Arity(f);

            foreach (var g in operations)
            {
                var inner = TOperad.Arity(g);
                TElement[] inputs = elements[..(arity + inner - 1)];

                for (var at = 0; at < arity; at++)
                {
                    Assert.True(same(
                        evaluate(f, [.. inputs[..at], evaluate(g, inputs[at..(at + inner)]), .. inputs[(at + inner)..]]),
                        evaluate(TOperad.Compose(f, at, g), inputs)));
                }
            }

            Assert.All(Permutations(arity), p => Assert.True(same(
                evaluate(f, [.. Enumerable.Range(0, arity).Select(input => elements[p.Apply(input)])]),
                evaluate(TOperad.Permute(f, p), elements[..arity]))));
        }
    }

    private static IEnumerable<Permutation> Permutations(int degree) => Orders([.. Enumerable.Range(0, degree)])
        .Select(order => Permutation.FromImages(order));

    private static IEnumerable<int[]> Orders(int[] items) => items.Length == 0
        ? [[]]
        : items.SelectMany(first => Orders([.. items.Where(item => item != first)]), (first, rest) => (int[])[first, .. rest]);

    private static IEnumerable<OperadTree<char>> Trees(int inputs) => Orders([.. Enumerable.Range(0, inputs)]).SelectMany(Over);

    private static IEnumerable<OperadTree<char>> Over(int[] leaves) => leaves.Length == 1
        ? [Input(leaves[0])]
        : Enumerable.Range(1, leaves.Length - 1).SelectMany(cut =>
            from left in Over(leaves[..cut]) from right in Over(leaves[cut..]) select Node(left, right));

    private static OperadTree<char> Input(int index) => new OperadInput<char>(index);

    private static OperadTree<char> Node(params OperadTree<char>[] children) => new OperadNode<char>('m', [.. children]);

    private readonly struct Joining : IMonoid<string>
    {
        public static string Identity => "";

        public static string Combine(string left, string right) => left + right;
    }
}
